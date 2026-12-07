using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Component;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Windows.Foundation;
using FlowElement = FlowUI.WinUI.Core.UIElement;
using Path = Microsoft.UI.Xaml.Shapes.Path;

namespace FlowUI.WinUI.Tests;

public static class UIGridAppearanceTest
{
    private static TestResult _result = null!;
    private static TestSection _section = null!;
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    public static TestResult Run()
    {
        var watch = Stopwatch.StartNew();
        _result = new("UIGrid Appearance");
        var previous = WinUIRenderer.ErrorMode;
        try
        {
            WinUIRenderer.ErrorMode = RenderErrorMode.Show;
            Group("I - Defaults and validation", Defaults);
            Group("II - Clone independence", Clone);
            Group("III - Grid bounds", Bounds);
            Group("IV - Effective cell borders", Cells);
            Group("V - Irregular perimeter", Perimeter);
            Group("VI - Internal subdivisions", Internal);
            Group("VII - Occupancy and deduplication", Occupancy);
            Group("VIII - Native stroke and layering", Native);
            Group("IX - Reactive invalidation", Reactive);
            Group("X - Resizing", Resize);
            Group("XI - Cleanup and remount", Cleanup);
            Group("XII - Layout isolation and identity", Isolation);
            Group("XIII - Numerical and stress cases", Stress);
        }
        finally { WinUIRenderer.ErrorMode = previous; }
        _result.Duration = watch.Elapsed;
        return _result;
    }

    private static void Check(bool ok, string name)
    {
        _section.Assertions.Add(new(name, ok));
        Debug.WriteLine($"[{(ok ? "PASS" : "FAIL")}] {name}");
    }
    private static void Group(string name, Action action)
    {
        _section = new(name);
        _result.Sections.Add(_section);
        try { action(); }
        catch (Exception ex) { Check(false, $"Unexpected exception: {ex}"); }
    }
    private static bool Near(double a, double b) => double.IsFinite(a) && Math.Abs(a-b)<.01;
    private static bool Same(object? a, object? b) => ReferenceEquals(a,b);
    private static void Reject(Action action, string name)
    {
        try { action(); Check(false,name); }
        catch (ArgumentException) { Check(true,name); }
    }
    private static UIProperty<bool>[] Flags(UIFlexGrid g) => new[] { g.ShowInternalGrid,g.ShowOccupancyGrid,g.ShowCellBorders,g.ShowGridPerimeter,g.ShowGridBounds };
    private static UIGridBoundaryStyle[] Styles(UIFlexGrid g) => new[] { g.InternalGridStyle,g.OccupancyGridStyle,g.CellBorderStyle,g.GridPerimeterStyle,g.GridBoundsStyle };
    private static void Enable(UIFlexGrid g) { foreach(var flag in Flags(g)) flag.Value=true; }
    private static UIFlexGrid Row(params FlowElement[] members) => new(new[] { members });
    private static Panel Surface(FrameworkElement root) => (Panel)((Border)((Border)root).Child).Child;
    private static Canvas Overlay(Panel s) => (Canvas)s.Children[1];
    private static Panel Content(Panel s) => (Panel)((Border)s.Children[0]).Child;
    private static Path Layer(Panel s,int index) => (Path)Overlay(s).Children[index];
    private static PathFigure[] Figures(Panel s,int index) => (Layer(s,index).Data as PathGeometry)?.Figures.ToArray() ?? Array.Empty<PathFigure>();
    private static void Layout(Panel s, double w = 400, double h = 200)
    {
        s.Measure(new Size(w, h));
        s.Arrange(new Rect(0, 0, w, h));
        s.UpdateLayout();
    }
    private static void Mounted(UIFlexGrid g,Action<Panel> action)
    {
        var root=WinUIRenderer.Mount(g);
        try { var s=Surface(root); Layout(s); action(s); }
        finally { WinUIRenderer.Unmount(root); }
    }
    private static Point[] Points(PathFigure f) => new[] { f.StartPoint }.Concat(f.Segments.OfType<LineSegment>().Select(x=>x.Point)).ToArray();
    private static bool HasPoint(Point[] points,double x,double y) => points.Any(p=>Near(p.X,x)&&Near(p.Y,y));
    private static void Rectangle(PathFigure f,double l,double t,double r,double b,string name)
    {
        var p=Points(f);
        Check(f.IsClosed&&!f.IsFilled&&p.Length==4&&HasPoint(p,l,t)&&HasPoint(p,r,t)&&HasPoint(p,r,b)&&HasPoint(p,l,b),name);
    }
    private static bool Line(Panel s,int layer,double x1,double y1,double x2,double y2) => Figures(s,layer).Any(f=>
    {
        var p=Points(f); return !f.IsClosed&&p.Length==2&&HasPoint(p,x1,y1)&&HasPoint(p,x2,y2);
    });
    private static object? Cache(UIFlexGrid g,string name) => typeof(UIFlexGrid).GetField(name,Hidden)!.GetValue(g);

    private static void Defaults()
    {
        var g=new UIFlexGrid();
        Check(Flags(g).All(f=>!f.Value),"All modes disabled by default");
        Check(Styles(g).Distinct().Count()==5,"Five distinct style objects");
        foreach(var style in Styles(g))
        {
            Check(style.Brush.Value==null&&style.Thickness.Value==1&&style.CornerRadius.Value==0&&style.StrokePattern.Value==UIGridStrokePattern.Solid,"Style defaults");
            foreach(double invalid in new[]{-1,double.NaN,double.PositiveInfinity,double.NegativeInfinity})
            {
                Reject(()=>style.Thickness.Value=invalid,"Invalid thickness rejected");
                Reject(()=>style.CornerRadius.Value=invalid,"Invalid radius rejected");
            }
            Reject(()=>style.StrokePattern.Value=(UIGridStrokePattern)99,"Invalid pattern rejected");
            Check(style.Thickness.Value==1&&style.CornerRadius.Value==0&&style.StrokePattern.Value==UIGridStrokePattern.Solid,"Rejected writes preserve values");
            style.Thickness.Value=0; style.CornerRadius.Value=0;
            Check(style.Thickness.Value==0,"Zero thickness accepted");
        }
        Mounted(g,s=>Check(Overlay(s).Children.Cast<Path>().All(p=>p.Visibility==Visibility.Collapsed&&p.Data==null),"Default overlay empty"));
    }
    private static void Clone()
    {
        var g=Row(new UIText("Christmas")); Enable(g);
        var brush=new SolidColorBrush(Microsoft.UI.Colors.Red);
        for(int i=0;i<5;i++) { var st=Styles(g)[i]; st.Brush.Value=brush; st.Thickness.Value=i+1; st.CornerRadius.Value=i+2; st.StrokePattern.Value=UIGridStrokePattern.Dashed; }
        var c=(UIFlexGrid)typeof(FlowElement).GetMethod("CloneCore",Hidden)!.Invoke(g,null)!;
        Check(Flags(c).All(f=>f.Value),"Clone copies flags");
        for(int i=0;i<5;i++)
        {
            var a=Styles(g)[i];var b=Styles(c)[i];
            Check(!Same(a,b)&&!Same(a.Thickness,b.Thickness)&&Same(a.Brush.Value,b.Brush.Value)&&b.Thickness.Value==i+1&&b.CornerRadius.Value==i+2&&b.StrokePattern.Value==UIGridStrokePattern.Dashed,"Independent style with copied values");
            b.Thickness.Value=20; Flags(c)[i].Value=false;
            Check(a.Thickness.Value==i+1&&Flags(g)[i].Value,"Clone edits isolated");
        }
        Check(!Same(g[0,0],c[0,0])&&((UIText)c[0,0]).Text.Value=="Christmas","Ordinary member cloned");
    }
    private static void Bounds()
    {
        var g=new UIFlexGrid();g.ShowGridBounds.Value=true;
        Mounted(g,s=>{
            Check(Figures(s,4).Length==1,"Empty grid still has full bounds");
            Rectangle(Figures(s,4).Single(),.5,.5,s.ActualWidth-.5,s.ActualHeight-.5,"Bounds inset half stroke");
            Check(Enumerable.Range(0,4).All(i=>Layer(s,i).Visibility==Visibility.Collapsed),"Bounds independent");
            g.Add(new UIText("A"));g.DefaultGeometry.ExtentX=.25;Layout(s);
            Rectangle(Figures(s,4).Single(),.5,.5,s.ActualWidth-.5,s.ActualHeight-.5,"Bounds independent of occupied extent");
        });
    }
    private static void Cells()
    {
        var a=new UIText("A");var b=new UIText("B");var g=Row(a,b);g.ShowCellBorders.Value=true;
        g.GetGeometry(a).ExtentX=.5;g.GetGeometry(a).OffsetX=.25;
        Mounted(g,s=>{
            double w=s.ActualWidth,h=s.ActualHeight;
            Check(Figures(s,2).Length==2,"Two effective rectangles");
            Rectangle(Figures(s,2)[0],w*.125,0,w*.375,h,"Offset and extent applied");
            Rectangle(Figures(s,2)[1],w*.5,0,w,h,"Second member full extent");
            g.GetGeometry(b).ExtentY=0;
            Check(Figures(s,2).Length==1,"Zero-area member omitted");
        });
    }
    private static void Perimeter()
    {
        var a=new UIText("A");var b=new UIText("B");var c=new UIText("C");var d=new UIText("D");
        var g=new UIFlexGrid(new FlowElement[,]{{a,b},{c,d}});g.ShowGridPerimeter.Value=true;g.GetGeometry(d).ExtentX=0;
        Mounted(g,s=>{
            double w=s.ActualWidth,h=s.ActualHeight;
            var f=Figures(s,3).Single();var p=Points(f);
            Check(f.IsClosed&&p.Length==6&&HasPoint(p,0,0)&&HasPoint(p,w,0)&&HasPoint(p,w,h/2)&&HasPoint(p,w/2,h/2)&&HasPoint(p,w/2,h)&&HasPoint(p,0,h),"L-shaped exterior preserves concavity");
            g.GetGeometry(d).ExtentX=1;
            Rectangle(Figures(s,3).Single(),0,0,w,h,"Full occupied perimeter");
            g.Clear();Check(Figures(s,3).Length==0,"Empty perimeter");
        });
        a=new UIText("A");b=new UIText("B");g=Row(a,b);g.ShowGridPerimeter.Value=true;g.GetGeometry(a).ExtentX=.5;g.GetGeometry(b).OffsetX=.5;
        Mounted(g,s=>Rectangle(Figures(s,3).Single(),0,0,s.ActualWidth,s.ActualHeight,"Horizontal gap bridged"));
        a=new UIText("A");b=new UIText("B");g=new UIFlexGrid(new FlowElement[,]{{a},{b}});g.ShowGridPerimeter.Value=true;g.GetGeometry(a).ExtentY=.5;g.GetGeometry(b).OffsetY=.5;
        Mounted(g,s=>Rectangle(Figures(s,3).Single(),0,0,s.ActualWidth,s.ActualHeight,"Vertical gap bridged"));
        var cells=new FlowElement[3,3];for(int y=0;y<3;y++)for(int x=0;x<3;x++)cells[y,x]=new UIText("");
        g=new UIFlexGrid(cells);g.ShowGridPerimeter.Value=true;g.GetGeometry(cells[1,1]).ExtentX=0;
        Mounted(g,s=>Rectangle(Figures(s,3).Single(),0,0,s.ActualWidth,s.ActualHeight,"Enclosed hole excluded"));
    }
    private static void Internal()
    {
        var a=new UIText("Merged");var g=new UIFlexGrid(new FlowElement[,]{{a,a},{a,a}});g.ShowInternalGrid.Value=true;
        Mounted(g,s=>{
            double w=s.ActualWidth,h=s.ActualHeight;
            Check(Figures(s,0).Length==6,"Merged 2x2 has six structural lines");
            Check(Line(s,0,w/2,0,w/2,h)&&Line(s,0,0,h/2,w,h/2),"Local merged subdivisions");
            g.GetGeometry(a).ExtentX=.2;
            Check(Line(s,0,w/2,0,w/2,h),"Internal lines use allocation, not effective extent");
        });
    }
    private static void Occupancy()
    {
        var a=new UIText("A");var b=new UIText("B");var g=Row(a,b);g.ShowOccupancyGrid.Value=true;
        Mounted(g,s=>{
            double w=s.ActualWidth,h=s.ActualHeight;
            Check(Figures(s,1).Length==5,"Adjacent boundaries deduplicated and collinear edges merged");
            Check(Line(s,1,0,0,w,0)&&Line(s,1,0,h,w,h)&&Line(s,1,w/2,0,w/2,h)&&Line(s,1,0,0,0,h)&&Line(s,1,w,0,w,h),"Exact occupancy lines");
            g.SetOccupancy(new FlowElement[,]{{a,a}});
            Check(Figures(s,1).Length==4&&!Line(s,1,w/2,0,w/2,h),"Merged occupancy excludes subdivisions");
        });
    }
    private static void Native()
    {
        var g=Row(new UIText("A"));Enable(g);
        Mounted(g,s=>{
            Check(s.Children.Count==2&&Overlay(s).Children.Count==5,"Overlay follows content with five paths");
            Check(!Overlay(s).IsHitTestVisible&&Overlay(s).Children.Cast<Path>().All(p=>!p.IsHitTestVisible),"Decoration cannot intercept input");
            for(int i=0;i<5;i++)
            {
                var st=Styles(g)[i];var p=Layer(s,i);var brush=new SolidColorBrush(Microsoft.UI.Colors.Red);
                Check(p.Stroke!=null&&p.Visibility==Visibility.Visible,"Default stroke resolved");
                st.Brush.Value=brush;st.Thickness.Value=i+2;st.StrokePattern.Value=UIGridStrokePattern.Dashed;st.CornerRadius.Value=5;
                Check(Same(p.Stroke,brush)&&p.StrokeThickness==i+2&&p.StrokeDashArray.SequenceEqual(new double[]{4,2}),"Independent layer stroke mapping");
                Check(Figures(s,i).SelectMany(f=>f.Segments).OfType<QuadraticBezierSegment>().Any()==(i>=2),"Rounding restricted to closed outlines");
                st.StrokePattern.Value=UIGridStrokePattern.Solid;Check(p.StrokeDashArray.Count==0,"Solid restores empty dash array");
                st.Thickness.Value=0;Check(p.Visibility==Visibility.Collapsed&&p.Data==null,"Zero thickness suppresses layer");
                st.Thickness.Value=1;Check(p.Visibility==Visibility.Visible,"Positive thickness restores layer");
            }
        });
    }
    private static void Reactive()
    {
        var a=new UIText("A");var b=new UIText("B");var g=Row(a,b);Enable(g);
        Mounted(g,s=>{
            var p=Layer(s,2);var old=p.Data;var allocation=Cache(g,"_allocationCache");var effective=Cache(g,"_effectiveGeometryCache");
            g.CellBorderStyle.Thickness.Value=3;
            Check(!Same(old,p.Data)&&Same(allocation,Cache(g,"_allocationCache"))&&Same(effective,Cache(g,"_effectiveGeometryCache")),"Style refresh preserves logical caches");
            g.GetGeometry(a).ExtentX=.5;Check(Same(allocation,Cache(g,"_allocationCache"))&&!Same(effective,Cache(g,"_effectiveGeometryCache")),"Effective change refreshes geometry only");
            g.GetGeometry(a).WeightX=3;Check(!Same(allocation,Cache(g,"_allocationCache")),"Weight change refreshes allocation");
            Rectangle(Figures(s,2)[0],0,0,s.ActualWidth*.375,s.ActualHeight,"Updated weight and extent reflected");
            foreach(var flag in Flags(g))flag.Value=false;
            Check(Overlay(s).Clip==null&&Overlay(s).Children.Cast<Path>().All(x=>x.Data==null&&x.Stroke==null),"All disabled clears overlay");
            g.ShowCellBorders.Value=true;Check(Same(p,Layer(s,2))&&Figures(s,2).Length==2,"Reenable reuses native path");
            bool show=true;b.Predicate=()=>show;show=false;b.InvalidateConditions();Layout(s);
            Check(!b.IsEligible&&Figures(s,2).Length==1,"Eligibility refreshes effective borders");
            show=true;b.InvalidateConditions();Layout(s);Check(Figures(s,2).Length==2,"Eligibility restoration refreshes borders");
        });
    }
    private static void Resize()
    {
        var g=Row(new UIText("A"),new UIText("B"));Enable(g);
        Mounted(g,s=>{
            foreach(var size in new[]{new Size(800,300),new Size(250,100),new Size(500,250)})
            {
                Layout(s,size.Width,size.Height);double w=s.ActualWidth,h=s.ActualHeight;
                Rectangle(Figures(s,4).Single(),.5,.5,w-.5,h-.5,"Bounds follow actual surface");
                Check(Line(s,1,w/2,0,w/2,h),"Occupancy scales with actual surface");
                var clip=(RectangleGeometry)Overlay(s).Clip;
                Check(Near(clip.Rect.Width,w)&&Near(clip.Rect.Height,h),"Clip follows actual surface");
            }
        });
    }
    private static void Cleanup()
    {
        var g=Row(new UIText("A"));Enable(g);Panel old=null!;
        Mounted(g,s=>old=s);
        Check(Overlay(old).Children.Cast<Path>().All(p=>p.Data==null&&p.Stroke==null&&p.Visibility==Visibility.Collapsed)&&Overlay(old).Clip==null,"Unmount clears retained overlay resources");
        g.GridBoundsStyle.Thickness.Value=4;g.DefaultGeometry.ExtentX=.5;
        Check(Overlay(old).Children.Cast<Path>().All(p=>p.Data==null&&p.Stroke==null),"Detached overlay remains cleared after edits");
        Mounted(g,s=>Check(!Same(s,old)&&Layer(s,4).StrokeThickness==4&&Figures(s,4).Length==1,"Remount builds fresh overlay with current style"));
    }
    private static void Isolation()
    {
        var g=Row(new UIText("A"),new UIText("B"));
        Mounted(g,s=>{
            var content=Content(s);var hosts=content.Children.Cast<Panel>().ToArray();var native=hosts.Select(h=>h.Children[0]).ToArray();var desired=s.DesiredSize;
            var slots=hosts.Select(h=>Microsoft.UI.Xaml.Controls.Primitives.LayoutInformation.GetLayoutSlot(h)).ToArray();
            Enable(g);foreach(var st in Styles(g))st.Thickness.Value=30;Layout(s);
            Check(Near(s.DesiredSize.Width,desired.Width)&&Near(s.DesiredSize.Height,desired.Height),"Decorations do not change desired size");
            Check(Same(content,Content(s))&&hosts.SequenceEqual(content.Children.Cast<Panel>())&&hosts.Select(h=>h.Children[0]).SequenceEqual(native),"Member and host identity preserved");
            Check(hosts.Select(h=>Microsoft.UI.Xaml.Controls.Primitives.LayoutInformation.GetLayoutSlot(h)).SequenceEqual(slots),"Member slots unchanged");
            Check(Near(Overlay(s).DesiredSize.Width,0)&&Near(Overlay(s).DesiredSize.Height,0),"Overlay requests no layout space");
        });
    }
    private static void Stress()
    {
        var cells=new FlowElement[6,6];for(int y=0;y<6;y++)for(int x=0;x<6;x++)cells[y,x]=new UIText("");
        var g=new UIFlexGrid(cells);Enable(g);
        Mounted(g,s=>{
            Check(Figures(s,2).Length==36,"36 individual cell outlines");
            for(int i=0;i<20;i++)
            {
                g.DefaultGeometry.ExtentX=i%2==0?.5:1;g.DefaultGeometry.ExtentY=i%3==0?0:1;
                g.GridBoundsStyle.CornerRadius.Value=i*10;Layout(s,300+i*7,180+i*3);
                Check(Figures(s,2).Length==(i%3==0?0:36),$"Stress iteration {i}: effective area count");
                Check(Enumerable.Range(0,5).SelectMany(j=>Figures(s,j)).All(f=>Finite(f.StartPoint)&&f.Segments.All(seg=>seg switch {LineSegment l=>Finite(l.Point),QuadraticBezierSegment q=>Finite(q.Point1)&&Finite(q.Point2),_=>false})),$"Stress iteration {i}: finite geometry");
            }
            g.Clear();Check(Enumerable.Range(0,4).All(i=>Figures(s,i).Length==0)&&Figures(s,4).Length==1,"Clear retains only full bounds geometry");
        });
    }
    private static bool Finite(Point p)=>double.IsFinite(p.X)&&double.IsFinite(p.Y);
}
