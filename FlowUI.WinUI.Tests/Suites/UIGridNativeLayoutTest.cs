using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Windows.Foundation;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Tests;

public static class UIGridNativeLayoutTest
{
    private static TestResult _result = null!;
    private static TestSection _section = null!;
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    public static TestResult Run()
    {
        var watch = Stopwatch.StartNew();
        _result = new TestResult("UIGrid Native Layout");
        var previous = WinUIRenderer.ErrorMode;
        try
        {
            WinUIRenderer.ErrorMode = RenderErrorMode.Show;
            Group("I - Mounting and cleanup", Mounting);
            Group("II - Finite layout", Finite);
            Group("III - Intrinsic measurement", Intrinsic);
            Group("IV - Spatial presentation", Spatial);
            Group("V - Cache invalidation", Caches);
            Group("VI - Structural identity", Structure);
            Group("VII - Conditional lifecycle", Conditions);
            Group("VIII - Rollback and layout mutation", Recovery);
            Group("IX - Child host movement failure", Movement);
            Group("X - Member representation layout", RepresentationLayout);
        }
        finally { WinUIRenderer.ErrorMode = previous; }
        _result.Duration = watch.Elapsed;
        return _result;
    }

    private static void Check(bool ok, string name)
    {
        _section.Assertions.Add(new TestAssertion(name, ok));
        Debug.WriteLine($"[{(ok ? "PASS" : "FAIL")}] {name}");
    }
    private static void Group(string name, Action action)
    {
        _section = new TestSection(name);
        _result.Sections.Add(_section);
        try { action(); }
        catch (Exception ex) { Check(false, $"Unexpected exception: {ex}"); }
    }
    private static bool Near(double a, double b) => double.IsFinite(a) && Math.Abs(a-b) < .01;
    private static bool Same(object? a, object? b) => ReferenceEquals(a,b);
    private static object? Cache(UIFlexGrid g, string name) => typeof(UIFlexGrid).GetField(name, Hidden)!.GetValue(g);
    private static object? Allocation(UIFlexGrid g) => Cache(g,"_allocationCache");
    private static object? Effective(UIFlexGrid g) => Cache(g,"_effectiveGeometryCache");
    private static object? Presentation(UIFlexGrid g) => Cache(g,"_presentationGeometry");
    private static Panel Surface(FrameworkElement root)
    {
        var outer = (Border)((Border)root).Child;
        var presentation = (Panel)outer.Child;
        var subroot = (Border)presentation.Children[0];

        return (Panel)subroot.Child;
    }
    private static Panel Host(Panel surface, Probe p) => surface.Children.Cast<Panel>().Single(h => h.Children.Count == 1 && Same(h.Children[0],p.NativeControl));
    private static void Layout(Panel surface, double w, double h)
    {
        surface.Measure(new Size(w, h));
        surface.Arrange(new Rect(0, 0, w, h));
        surface.UpdateLayout();
    }
    private static void Slot(Panel host, double x, double y, double w, double h, string name)
    {
        var r = LayoutInformation.GetLayoutSlot(host);
        Check(Near(r.X,x)&&Near(r.Y,y)&&Near(r.Width,w)&&Near(r.Height,h), $"{name}: expected ({x},{y},{w},{h}), actual {r}");
    }
    private static void Visible(Panel host, bool visible, string name)
    {
        Check(host.Visibility == (visible ? Visibility.Visible : Visibility.Collapsed), name+" visibility");
        Check(host.IsHitTestVisible == visible, name+" hit testing");
    }
    private static void Mounted(UIFlexGrid g, Action<Panel> action)
    {
        var root = WinUIRenderer.Mount(g);
        try { action(Surface(root)); }
        finally { WinUIRenderer.Unmount(root); }
    }

    private sealed class MeasureProbe : Panel
    {
        public Size Demand { get; set; } = new(20,10);
        public List<Size> Constraints { get; } = new();
        public Action? DuringMeasure { get; set; }
        protected override Size MeasureOverride(Size availableSize)
        {
            Constraints.Add(availableSize);
            DuringMeasure?.Invoke();
            return Demand;
        }
    }
    private sealed class Probe : Component<Probe, MeasureProbe>
    {
        public MeasureProbe NativeControl { get; private set; } = null!;
        public int Creates { get; private set; }
        public int Cleanups { get; private set; }
        public Size Demand { get; set; } = new(20,10);
        public Action<MeasureProbe>? Setup { get; set; }
        protected override MeasureProbe Create()
        {
            Creates++;
            return new MeasureProbe { Demand = Demand };
        }
        protected override void Configure(ComponentContext<MeasureProbe> context)
        {
            NativeControl = context.Native;
            context.OnCleanup(() => Cleanups++);
            Setup?.Invoke(context.Native);
        }
    }
    private static UIFlexGrid Row(params Probe[] members)
    {
        var cells = new FlowElement[1,members.Length];
        for(int i=0;i<members.Length;i++) cells[0,i]=members[i];
        return new UIFlexGrid(cells);
    }
    private static void Mounting()
    {
        var a=new Probe(); var b=new Probe(); var g=Row(a,b);
        Panel old=null!, ha=null!, hb=null!;
        Mounted(g,p=>{
            old=p; ha=Host(p,a); hb=Host(p,b);
            Check(p.GetType().Name=="GridLayoutPanel","Dedicated spatial panel");
            Check(p.Children.Count==2 && !Same(ha,hb),"Distinct member hosts");
            Check(a.Creates==1&&b.Creates==1,"One creation per member");
            Check(a.Parent==null&&b.Parent==null,"Private composition preserves parent isolation");
            Layout(p,400,200);
            Check(Presentation(g)!=null,"Presentation lookup populated");
        });
        Check(old.Children.Count==0&&ha.Children.Count==0&&hb.Children.Count==0,"Unmount releases all hosts and children");
        Check(a.Cleanups==1&&b.Cleanups==1,"Exactly one cleanup per member");
        Check(Presentation(g)==null,"Unmount clears presentation lookup");
        Check(g.GetOccupancy()[0,0]==a,"Unmount retains occupancy");
        Mounted(g,p=>{Check(!Same(old,p)&&!Same(ha,Host(p,a)),"Remount creates fresh presentation");Check(a.Creates==2&&b.Creates==2,"Remount creates each member once");});
        Check(a.Cleanups==2&&b.Cleanups==2,"Remount cleanup balanced");
        Mounted(new UIFlexGrid(),p=>{Layout(p,100,80);Check(p.Children.Count==0,"Empty grid mounts and lays out");});
    }
    private static void Finite()
    {
        var a=new Probe();var b=new Probe();var g=Row(a,b);
        g.GetGeometry(b).WeightX=3;
        Mounted(g,p=>{
            Layout(p,400,200);
            Slot(Host(p,a),0,0,100,200,"Weighted left");
            Slot(Host(p,b),100,0,300,200,"Weighted right");
            Check(Near(p.DesiredSize.Width,400)&&Near(p.DesiredSize.Height,200),"Finite surface requests available space");
            var c=a.NativeControl.Constraints.Last();
            Check(Near(c.Width,100)&&Near(c.Height,200),"Child receives allocated measurement constraint");
            Layout(p,800,100);
            Slot(Host(p,a),0,0,200,100,"Resized left");
            Slot(Host(p,b),200,0,600,100,"Resized right");
            p.Arrange(new Rect(0, 0, 600, 120));
            p.UpdateLayout();

            Slot(Host(p, b),
                p.ActualWidth * .25, 0,
                p.ActualWidth * .75, p.ActualHeight,
                "Final arrangement authoritative");
        });
        var top=new Probe();var left=new Probe();var right=new Probe();
        var t=new UIFlexGrid(new FlowElement[,]{{top,top},{left,right}});
        Mounted(t,p=>{Layout(p,400,200);Slot(Host(p,top),0,0,400,100,"Spanning top");Slot(Host(p,left),0,100,200,100,"Bottom left");Slot(Host(p,right),200,100,200,100,"Bottom right");});
    }
    private static void Intrinsic()
    {
        var a=new Probe{Demand=new Size(100,30)};var b=new Probe{Demand=new Size(300,40)};var c=new Probe{Demand=new Size(80,20)};
        var g=Row(a,b,c);g.GetGeometry(b).WeightX=2;
        Mounted(g,p=>{
            p.Measure(new Size(double.PositiveInfinity,100));
            Check(Near(p.DesiredSize.Width,600)&&Near(p.DesiredSize.Height,100),"Intrinsic width uses maximum desired/span");
            Check(a.NativeControl.Constraints.Any(s=>double.IsPositiveInfinity(s.Width)),"Intrinsic probe is unbounded");
            Check(Near(b.NativeControl.Constraints.Last().Width,300),"Second pass uses finite allocation");
            p.Arrange(new Rect(0,0,600,100));Slot(Host(p,b),150,0,300,100,"Intrinsic arrangement");
            p.Measure(new Size(600,double.PositiveInfinity));
            Check(Near(p.DesiredSize.Width,600)&&Near(p.DesiredSize.Height,40),"Intrinsic height independent of width");
            p.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
            Check(Near(p.DesiredSize.Width,600)&&Near(p.DesiredSize.Height,40),"Both intrinsic axes");
            g.GetGeometry(b).ExtentX=0;
            p.Measure(new Size(double.PositiveInfinity,100));
            Check(Near(p.DesiredSize.Width,400),"Zero-area member contributes no intrinsic demand");
        });
        var tiny=new Probe{Demand=new Size(100,20)};var single=Row(tiny);single.GetGeometry(tiny).ExtentX=.000001;
        Mounted(single,p=>{p.Measure(new Size(double.PositiveInfinity,100));Check(Near(p.DesiredSize.Width,1_000_000),"Intrinsic width is capped");});
    }
    private static void Spatial()
    {
        var a=new Probe();var g=Row(a);var m=g.GetGeometry(a);
        m.ExtentX=.5;m.ExtentY=.5;m.OffsetX=.25;m.OffsetY=.25;
        var clip=new RectangleGeometry{Rect=new Rect(0,0,900,900)};
        a.Setup=n=>{n.MinWidth=900;n.MinHeight=900;n.Clip=clip;n.Opacity=.7;};
        Mounted(g,p=>{
            Layout(p,400,200);var h=Host(p,a);var n=a.NativeControl;
            Slot(h,100,50,200,100,"Effective region");
            var r=((RectangleGeometry)h.Clip).Rect;
            Check(Near(r.Width,200)&&Near(r.Height,100),$"Host clips oversized child to allocated area: {r}");
            Check(Same(n.Clip,clip)&&n.MinWidth==900&&n.MinHeight==900&&Near(n.Opacity,.7),"Consumer native declarations preserved");
            Visible(h,true,"Positive area");
            m.ExtentX=0;Layout(p,400,200);Visible(h,false,"Zero extent");
            Check(a.IsEligible&&Same(h,Host(p,a))&&Same(n,a.NativeControl)&&a.Cleanups==0,"Zero extent retains identities and eligibility");
            m.ExtentX=.5;Layout(p,400,200);Visible(h,true,"Extent recovery");
            Layout(p,0,200);Visible(h,false,"Zero physical width");
            Layout(p,400,0);Visible(h,false,"Zero physical height");
            Layout(p,400,200);Visible(h,true,"Physical recovery");
            Check(Same(h,Host(p,a))&&Same(n,a.NativeControl)&&a.Creates==1,"Recovery retains native identity");
            n.Visibility=Visibility.Collapsed;Layout(p,400,200);
            Check(n.Visibility==Visibility.Collapsed,"Spatial presentation preserves consumer visibility");
        });
    }
    private static void Caches()
    {
        var a=new Probe();var b=new Probe();var g=Row(a,b);var m=g.GetGeometry(a);
        Mounted(g,p=>{
            Layout(p,400,200);var al=Allocation(g);var ef=Effective(g);var pr=Presentation(g);
            Check(al!=null&&ef!=null&&pr!=null,"All cache stages populated");
            Layout(p,800,300);Check(Same(al,Allocation(g))&&Same(ef,Effective(g))&&Same(pr,Presentation(g)),"Physical resize retains normalized caches");
            foreach(var change in new Action[]{()=>m.ExtentX=.5,()=>m.OffsetX=.2,()=>m.GreedyX=true,()=>g.DefaultGeometry.ExtentY=.5})
            {
                ef=Effective(g);change();
                Check(Same(al,Allocation(g))&&Effective(g)==null&&Presentation(g)==null,"Effective change invalidates downstream only");
                Layout(p,800,300);Check(Effective(g)!=null&&!Same(ef,Effective(g))&&Same(al,Allocation(g)),"Effective stage recomputed independently");
            }
            m.WeightX=2;Check(Allocation(g)==null&&Effective(g)==null&&Presentation(g)==null,"Weight invalidates all geometry stages");
            Layout(p,800,300);Check(Allocation(g)!=null&&!Same(al,Allocation(g)),"Weight recomputes allocation");
            al=Allocation(g);ef=Effective(g);m.WeightX=2;Check(Same(al,Allocation(g))&&Same(ef,Effective(g)),"Equal declaration is a no-op");
            g.DefaultGeometry.WeightY=2;Check(Allocation(g)==null,"Default weight invalidates allocation");
            Layout(p,800,300);
            al=Allocation(g);a.NativeControl.Demand=new Size(70,80);a.NativeControl.InvalidateMeasure();Layout(p,800,300);
            Check(Same(al,Allocation(g)),"Native desired size does not invalidate allocation");
        });
        m.ExtentX=.8;Check(Effective(g)==null,"Unmounted geometry remains reactive");
        Mounted(g,p=>{Layout(p,400,200);Check(Effective(g)!=null,"Remount resolves latest geometry");});
    }
    private static void Structure()
    {
        var a=new Probe();var b=new Probe();var c=new Probe();var g=Row(a,b);
        Mounted(g,p=>{
            Layout(p,400,200);var ha=Host(p,a);var hb=Host(p,b);var na=a.NativeControl;var nb=b.NativeControl;var ma=g.GetGeometry(a);
            g.SetOccupancy(new FlowElement[,]{{b,a}});Layout(p,400,200);
            Check(Same(p.Children[0],hb)&&Same(p.Children[1],ha),"Reordering retains hosts in canonical order");
            Check(Same(na,a.NativeControl)&&Same(nb,b.NativeControl)&&a.Cleanups==0&&b.Cleanups==0,"Movement retains representations without cleanup");
            Slot(ha,200,0,200,200,"Moved member");
            g.SetOccupancy(new FlowElement[,]{{b,a,a}});Layout(p,600,200);
            Check(Same(ha,Host(p,a))&&Same(ma,g.GetGeometry(a)),"Span change retains host and metadata");
            Slot(ha,200,0,400,200,"Changed span");
            g.SetOccupancy(new FlowElement[,]{{c,a,a}});Layout(p,600,200);
            Check(b.Cleanups==1&&hb.Children.Count==0&&c.Creates==1,"Replacement cleans old and creates new");
            Check(Same(ha,Host(p,a)),"Replacement preserves unrelated member");
            g.SetOccupancy(new FlowElement[,]{{a,b}});Layout(p,400,200);
            Check(b.Creates==2&&!Same(hb,Host(p,b))&&!Same(nb,b.NativeControl),"Reinserted member receives fresh presentation");
            Check(c.Cleanups==1,"Removed replacement cleaned");
        });
        Check(a.Cleanups==1&&b.Cleanups==2&&c.Cleanups==1,"Structural lifetime balanced");
    }
    private static void Conditions()
    {
        var a=new Probe();var b=new Probe();var c=new Probe();var g=Row(a,b,c);bool show=true;int evaluations=0;
        b.Predicate=()=>{evaluations++;return show;};
        g.GetGeometry(b).WeightX=2;g.GetGeometry(a).GreedyX=true;g.GetGeometry(c).GreedyX=true;
        Mounted(g,p=>{
            Layout(p,400,200);var ha=Host(p,a);var hb=Host(p,b);var hc=Host(p,c);var nb=b.NativeControl;var al=Allocation(g);var meta=g.GetGeometry(b);int before=evaluations;
            Layout(p,800,200);Check(evaluations==before,"Layout does not independently evaluate predicates");
            show=false;b.InvalidateConditions();Layout(p,400,200);
            Check(!b.IsEligible&&b.Cleanups==1&&hb.Children.Count==0&&p.Children.Count==2,"Ineligibility removes native presentation");
            Check(Same(al,Allocation(g))&&Same(meta,g.GetGeometry(b)),"Eligibility retains allocation and metadata");
            Slot(ha,0,0,200,200,"Left greedy reclamation");Slot(hc,200,0,200,200,"Right greedy reclamation");
            show=true;b.InvalidateConditions();Layout(p,400,200);
            Check(b.IsEligible&&b.Creates==2&&!Same(nb,b.NativeControl)&&!Same(hb,Host(p,b)),"Eligibility restores fresh presentation");
            Check(Same(ha,Host(p,a))&&Same(hc,Host(p,c)),"Conditional changes retain neighbors");
            Slot(Host(p,b),100,0,200,200,"Restored ordinary allocation");
            meta.ExtentX=0;Layout(p,400,200);Visible(Host(p,b),false,"Eligible zero extent");Check(b.IsEligible&&b.Cleanups==1,"Zero extent is not conditional unmount");
        });
        Check(b.Cleanups==2,"Conditional lifetime balanced");
    }
    private static void Recovery()
    {
        var a=new Probe();var b=new Probe();var g=Row(a,b);
        Mounted(g,p=>{
            Layout(p,400,200);var ha=Host(p,a);var hb=Host(p,b);var rejected=new Probe();
            rejected.Predicate=()=>throw new InvalidOperationException("Injected predicate failure");
            bool threw=false;try{g.SetOccupancy(new FlowElement[,]{{b,rejected}});}catch(InvalidOperationException){threw=true;}
            Check(threw,"Predicate failure propagated");
            Check(Same(g.GetOccupancy()[0,0],a)&&Same(g.GetOccupancy()[0,1],b),"Rollback restores occupancy");
            Layout(p,400,200);Check(Same(ha,Host(p,a))&&Same(hb,Host(p,b))&&rejected.Creates==0,"Rollback preserves native identities");
            Slot(ha,0,0,200,200,"Rollback geometry");
            var n=a.NativeControl;bool mutated=false;
            n.DuringMeasure=()=>{if(mutated)return;mutated=true;g.GetGeometry(a).ExtentX=.5;};
            n.InvalidateMeasure();Layout(p,600,200);
            n.DuringMeasure=null;
            // Explicitly request a subsequent pass to test recovery, not dispatcher scheduling.
            p.InvalidateMeasure();Layout(p,600,200);
            Check(mutated,"Geometry mutation occurred during native measurement");
            Slot(ha,0,0,150,200,"Subsequent layout reflects latest geometry");
            Check(Same(ha,Host(p,a))&&Same(n,a.NativeControl),"Layout mutation retains identity");
        });
    }
    private static void Movement()
    {
        var a=new FlowElement();var b=new FlowElement();var na=new Border();var nb=new Border();
        var host=new FaultHost();IChildHost route=host;route.Insert(0,a,na);route.Insert(1,b,nb);
        host.FailInsert=1;
        try{route.Move(0,1,a,na);Check(false,"Restored move reports failure");}
        catch(ChildHostMoveException ex){Check(ex.IsRestored,"Failed insertion restores previous placement");}
        Check(host.Entries.SequenceEqual(new FrameworkElement[]{na,nb}),"Restored native order and identities");
        route.Move(0,1,a,na);Check(host.Entries.SequenceEqual(new FrameworkElement[]{nb,na}),"Movement recovers");
        host.FailInsert=2;
        try{route.Move(1,0,a,na);Check(false,"Unrestored move reports failure");}
        catch(ChildHostMoveException ex){Check(!ex.IsRestored&&ex.InnerException is AggregateException,"Failed restoration reports both errors");}
        Check(!host.Entries.Contains(na),"Failed restoration does not claim placement");
    }
    private sealed class FaultHost : IChildHost
    {
        public List<FrameworkElement> Entries { get; }=new();
        public int FailInsert { get; set; }
        public void Insert(int index,FrameworkElement child)
        {if(FailInsert>0){FailInsert--;throw new InvalidOperationException("Injected insertion failure");}Entries.Insert(index,child);}
        public void Remove(FrameworkElement child)=>Entries.Remove(child);
    }

    private static void RepresentationLayout()
    {
        void Verify(string name, FlowElement[,] cells)
        {
            var grid = new UIFlexGrid(cells);

            Mounted(grid, surface =>
            {
                Layout(surface, 300, 200);

                Check(
                    surface.Children.Count == 6,
                    $"{name}: six member hosts");

                Check(
                    Near(surface.ActualWidth, 300) &&
                    Near(surface.ActualHeight, 200),
                    $"{name}: surface arranged " +
                    $"({surface.ActualWidth}, {surface.ActualHeight})");

                for (int i = 0; i < surface.Children.Count; i++)
                {
                    var host = (Panel)surface.Children[i];

                    int row = i / 3;
                    int column = i % 3;

                    Slot(
                        host,
                        column * 100,
                        row * 100,
                        100,
                        100,
                        $"{name}: member [{row},{column}]");

                    Debug.WriteLine(
                        $"{name}: member [{row},{column}]" +
                        $" | Native: {host.Children[0].GetType().Name}" +
                        $" | Desired: {host.DesiredSize}" +
                        $" | Actual: {host.ActualWidth} x {host.ActualHeight}" +
                        $" | Visibility: {host.Visibility}");
                }
            });
        }


        // A — Probe-only baseline

        Verify("Probe-only", new FlowElement[,]
        {
        { new Probe(), new Probe(), new Probe() },
        { new Probe(), new Probe(), new Probe() }
        });


        // B — Text-only reproduction

        Verify("Text-only", new FlowElement[,]
        {
        { new UIText("11"), new UIText("12"), new UIText("13") },
        { new UIText("21"), new UIText("22"), new UIText("23") }
        });


        // C — Mixed native representations

        Verify("Mixed", new FlowElement[,]
        {
        { new Probe(), new UIText("12"), new Probe() },
        { new UIText("21"), new Probe(), new UIText("23") }
        });
    }
}
