using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Core.Components;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Hosting;
using System.Text;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Windows.Foundation;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Tests;

// Test-only: no replacement of production layout, no private ABI hooks.
public static class SpatialLayoutTest
{
    public static Task<TestResult> RunAsync(ContentControl host)
        => new Suite(host, "Spatial Layout").RunAsync(false);

    public static Task<TestResult> RunCompatibilityAsync(ContentControl host)
        => new Suite(host, "Spatial Component Compatibility").RunAsync(true);

    private sealed class Suite
    {
        private readonly ContentControl _host;
        private readonly TestResult _result;
        private TestSection _section = null!;
        private static BoundsConfiguration Auto => BoundsConfiguration.Auto;
        private static BoundsConfiguration Fill => BoundsConfiguration.Fill;
        private static BoundsExtent Px(double value) => BoundsExtent.Pixels(value);
        private static BoundsConfiguration SizeOf(double width, double height)
            => Auto.WithSize(Px(width), Px(height));
        private static BoundsConfiguration Move(double x, double y)
            => Fill.Move(new Anchor(x, y), Px(1));
        private const double Tolerance = 1.1;

        public Suite(ContentControl host, string name)
        { _host = host; _result = new(name); }

        private void Check(bool ok, string name) => _section.Assertions.Add(new(name, ok));
        private void Expect(double actual, double expected, string name, double tolerance = Tolerance)
            => Check(Math.Abs(actual - expected) <= tolerance,
                $"{name}: expected {expected:F2}, actual {actual:F2}");
        private void Expect(Size actual, Size expected, string name)
            => Check(Near(actual.Width, expected.Width) && Near(actual.Height, expected.Height),
                $"{name}: expected {expected}, actual {actual}");
        private void Expect(Rect actual, Rect expected, string name)
            => Check(Near(actual, expected), $"{name}: expected {expected}, actual {actual}");
        private static bool Near(double a, double b) => Math.Abs(a - b) <= Tolerance;
        private static bool Near(Rect a, Rect b) =>
            Near(a.X, b.X) && Near(a.Y, b.Y) && Near(a.Width, b.Width) && Near(a.Height, b.Height);
        private static Rect Shift(Rect r, double x, double y) => new(r.X + x, r.Y + y, r.Width, r.Height);
        private static bool Throws<T>(Action action) where T : Exception
        { try { action(); return false; } catch (T) { return true; } }

        private async Task Group(string name, Func<Task> action)
        {
            _section = new(name);
            _result.Sections.Add(_section);
            try { await action(); }
            catch (Exception ex) { Check(false, "Unexpected exception: " + ex); }
        }

        private Task Group(string name, Action action)
            => Group(name, () => { action(); return Task.CompletedTask; });

        public async Task<TestResult> RunAsync(bool compatibility)
        {
            var watch = Stopwatch.StartNew();
            if (compatibility) await Compatibility();
            else
            {
                await Group("Anchors and resolution", Geometry);
                await Group("Relinquishment and measurement", Measurement);
                await Group("Interpolation", Interpolate);
                await Group("Natural bounds and ownership", Natural);
                await Group("Native displacement and independent transforms", Displacement);
                await DisplacementDiagnostics();
                await Group("Cards and reactive parent participation", Cards);
                await Group("Constrained parent and natural member aggregation", ParentConstraints);
                await Group("Native width/height interoperability", NativeDimensions);
                await Group("Mount, detach and remount", Lifecycle);
                await Group("Independent simultaneous presentations", MultiplePresentations);
                await Group("Stylesheet spatial integration", StylesheetSpatial);
                await Group("Owning bounds overflow", Overflow);
            }
            _result.Duration = watch.Elapsed;
            return _result;
        }

        private static SpatialMeasurement Measure(BoundsDeclaration declaration,
            Size? available = null, Size? natural = null)
            => SpatialLayout.Measure(declaration, available ?? new Size(300, 200),
                _ => natural ?? new Size(120, 80));

        private void Geometry()
        {
            var reference = new Rect(10, 20, 120, 80);
            var anchors = new[] { Anchor.TopLeft, Anchor.Top, Anchor.TopRight,
                Anchor.Left, Anchor.Center, Anchor.Right, Anchor.BottomLeft,
                Anchor.Bottom, Anchor.BottomRight };
            for (int i = 0; i < anchors.Length; i++)
            {
                var p = anchors[i].Resolve(reference);
                Expect(p.X, 10 + i % 3 * 60, $"Anchor {i} X", 0.0001);
                Expect(p.Y, 20 + i / 3 * 40, $"Anchor {i} Y", 0.0001);
            }
            Rect Resolve(BoundsConfiguration b) => BoundsResolver.Resolve(b, reference, _ => new Size(120, 80));
            Expect(Resolve(Fill), reference, "Fill preserves reference");
            Expect(Resolve(BoundsConfiguration.FromAnchors(Anchor.BottomRight, Anchor.TopLeft)), reference,
                "Reversed anchors normalize");
            Expect(Resolve(BoundsConfiguration.TopEdge), new Rect(10,20,120,0), "Top edge");
            Expect(Resolve(BoundsConfiguration.BottomEdge), new Rect(10,100,120,0), "Bottom edge");
            Expect(Resolve(BoundsConfiguration.LeftEdge), new Rect(10,20,0,80), "Left edge");
            Expect(Resolve(BoundsConfiguration.RightEdge), new Rect(130,20,0,80), "Right edge");
            Expect(Resolve(Fill.Move(Anchor.TopRight, 0.5)), new Rect(70,-20,120,80), "Relative directional move");
            Expect(Resolve(Fill.Extend(BoundsDirection.TopLeft, Px(20))), new Rect(-10,0,140,100),
                "Corner extends both axes");
            Expect(Resolve(Fill.Extend(BoundsDirection.All, Px(10))), new Rect(0,10,140,100), "All edges extend");
            Expect(Resolve(BoundsConfiguration.BottomEdge.Extend(BoundsDirection.Bottom, BoundsExtent.Auto)),
                new Rect(10,100,120,80), "Automatic extension uses content measurement");
            Check(Throws<InvalidOperationException>(() => Auto.Move(Anchor.Top, Px(1))), "Unanchored move rejected");
            Check(Throws<ArgumentOutOfRangeException>(() => Auto.WithWidth(Px(-1))), "Negative explicit width rejected");
            Check(Throws<ArgumentOutOfRangeException>(() => Px(double.NaN)), "Nonfinite extent rejected");
            Check(Throws<InvalidOperationException>(() => Fill.Extend(BoundsDirection.Horizontal, BoundsExtent.Auto)),
                "Conflicting automatic edges rejected");
        }

        private void Measurement()
        {
            var a = Measure(Auto);
            Expect(a.NativeDesiredSize, new Size(120,80), "Auto natural size");
            Expect(a.Bounds, new Rect(0,0,120,80), "Auto bounds");
            Expect(a.Contribution, new Size(120,80), "Auto contribution");
            Check(Auto.IsFullAuto && ((BoundsDeclaration)Auto).IsFullAuto, "Auto fast-path state");
            var move = Measure(Move(50,-20));
            Expect(move.Bounds, new Rect(50,-20,120,80), "Move changes visual bounds");
            Expect(move.Contribution, a.Contribution, "Move cannot relinquish");
            Expect(Measure(SizeOf(420,240)).Contribution, new Size(420,240), "Explicit size can exceed available constraints");
            Expect(Measure(Auto.WithWidth(0.5)).Contribution, new Size(150,80), "Relative width uses finite available parent");
            Expect(Measure(Auto.WithWidth(0.5), new Size(double.PositiveInfinity,200)).Contribution,
                new Size(120,80), "Relative width falls back to natural size on auto parent axis");
            Expect(Measure(Auto.WithHeight(0.5), new Size(300,double.PositiveInfinity)).Contribution,
                new Size(120,80), "Relative height falls back on auto parent axis");

            var cases = new (BoundsDirection Direction, BoundsExtent Extent, Size Contribution)[]
            {
                (BoundsDirection.Right,Px(30),new Size(90,80)),
                (BoundsDirection.Bottom,Px(20),new Size(120,60)),
                (BoundsDirection.BottomLeft,Px(20),new Size(100,60)),
                (BoundsDirection.Horizontal,Px(20),new Size(80,80)),
                (BoundsDirection.Vertical,Px(20),new Size(120,40)),
                (BoundsDirection.All,Px(20),new Size(80,40)),
                (BoundsDirection.All,0.25,new Size(60,40)),
                (BoundsDirection.Horizontal,BoundsExtent.Auto,new Size(0,80)),
                (BoundsDirection.All,BoundsExtent.Auto,new Size(0,0)),
                (BoundsDirection.All,Px(1000),new Size(0,0)),
                (BoundsDirection.None,Px(20),new Size(120,80))
            };
            foreach (var c in cases)
            {
                var measured = Measure(Auto.Relinquish(c.Direction,c.Extent));
                Expect(measured.Contribution,c.Contribution,$"Relinquish {c.Direction} {c.Extent}");
                Expect(measured.Bounds,a.Bounds,$"Relinquish {c.Direction} preserves visual rectangle");
            }
            var combined = Measure(Fill.Extend(BoundsDirection.Right,Px(30))
                .Move(Anchor.Left,Px(20)).Relinquish(BoundsDirection.Right,0.2));
            Expect(combined.Bounds,new Rect(-20,0,150,80),"Extend/move compose");
            Expect(combined.Contribution,new Size(120,80),"Relinquish uses effective extended size");
            var accumulated = Measure(Auto.Relinquish(BoundsDirection.Right,Px(20))
                .Relinquish(BoundsDirection.Left,Px(40)));
            Expect(accumulated.Contribution,new Size(60,80),"Relinquishments accumulate");

            var calls = new List<Size>();
            SpatialLayout.Measure(SizeOf(150,90), new Size(300,200), s => { calls.Add(s); return new Size(120,80); });
            Check(calls.Count >= 1 && calls[0].Equals(new Size(300,200)), "Native baseline measured before explicit bounds");
            Check(calls.Last().Equals(new Size(150,90)), "Final measurement receives effective constraints");
            Expect(SpatialAggregation.Horizontal(new Size(10,20),new Size(30,15)),new Size(40,20),"Horizontal aggregation");
            Expect(SpatialAggregation.Vertical(new Size(10,20),new Size(30,15)),new Size(30,35),"Vertical aggregation");
            Expect(SpatialAggregation.Overlay(new Size(10,20),new Size(30,15)),new Size(30,20),"Overlay aggregation");
        }

        private void Interpolate()
        {
            var from = SizeOf(100,60);
            var to = SizeOf(200,100).Relinquish(BoundsDirection.Right,Px(80));
            var m = Measure(from.Lerp(to,0.5,Easing.EaseIn));
            Expect(m.Bounds,new Rect(0,0,125,70),"Eased visual interpolation");
            Expect(m.Contribution,new Size(105,70),"Eased contribution interpolation independent of visual");
            Expect(Measure(from.Lerp(to,0)).Bounds,Measure(from).Bounds,"Lerp start");
            Expect(Measure(from.Lerp(to,1)).Contribution,Measure(to).Contribution,"Lerp end contribution");
            int easing = 0, interpolation = 0;
            var custom = Measure(Fill.Lerp(Move(100,40),0.5,
                t => { easing++; return t * 0.4; },
                (a,b,t) => { interpolation++; return Interpolation.Lerp(a,b,t); }));
            Expect(custom.Bounds,new Rect(20,8,120,80),"User-defined easing and interpolator");
            Check(easing == 1 && interpolation == 1,"Delegates invoked once per resolution");
            Check(Throws<ArgumentException>(() => Measure(Fill.Lerp(Fill,0.5,_ => double.NaN))),
                "Nonfinite interpolation rejected");
        }

        private sealed class NaturalProbe : Component<NaturalProbe, Border>
        {
            public NaturalProbe() { }
            public int Calls;
            public bool WidthOnly;
            protected override void DefineBounds()
            {
                Calls++;
                if (WidthOnly) NaturalBounds.Width = 75;
                else NaturalBounds.SetSize(75,45);
            }
        }

        private void Natural()
        {
            var p = new NaturalProbe();
            int original = 0;
            Size Original(Size available) { original++; return new Size(120,80); }
            Expect(p.MeasureNaturalBounds(new Size(300,200),Original),new Size(75,45),"Component-defined natural size");
            p.WidthOnly = true;
            Expect(p.MeasureNaturalBounds(new Size(300,200),Original),new Size(75,80),"Unset natural axis uses native measurement");
            Check(p.Calls == 2 && original == 2,"Natural bounds callback and native forwarding lifecycle");
            var plain = new UIButton();
            Expect(plain.MeasureNaturalBounds(new Size(300,200),Original),new Size(120,80),"Default DefineBounds is transparent");
            var owner = new UIStack();
            var a = new UIButton().WithBounds(Move(-20,-10));
            var b = new UIButton().WithBounds(Move(40,30));
            owner.Add(a); owner.Add(b);
            var context = new NaturalBoundsContext(owner,new Size(120,80));
            Expect(context.MeasureExtent(new[] { a,b },new Rect(0,0,120,80),(_,_) => new Size(120,80)),
                new Rect(-20,-10,180,120),"Union includes displaced members on all sides");
            Check(Throws<InvalidOperationException>(() => context.MeasureSize(new UIButton())),
                "Cannot measure unrelated member");
        }

        // Unbounded native canvas makes the test independent of dashboard viewport
        // sizing. It is only a fixture; all tested elements retain their real hosts.
        private async Task WithMounted(FlowElement root, Func<FrameworkElement, Task> action)
        {
            var previous = _host.Content;
            var stage = new Canvas();
            FrameworkElement? mounted = null;
            try
            {
                mounted = WinUIRenderer.Mount(root);
                stage.Children.Add(mounted);
                _host.Content = stage;
                var watch = Stopwatch.StartNew();
                while (!mounted.IsLoaded)
                {
                    if (watch.ElapsedMilliseconds > 4000) throw new TimeoutException("Test host did not load.");
                    await Task.Delay(15);
                }
                await Settle();
                await action(mounted);
            }
            finally
            {
                try
                {
                    try { _host.Content = null; stage.Children.Clear(); }
                    finally { if (mounted != null) WinUIRenderer.Unmount(mounted); }
                }
                finally { _host.Content = previous; }
            }
        }

        private async Task Settle()
        {
            _host.UpdateLayout();
            await Task.Delay(45);
            _host.UpdateLayout();
            await Task.Delay(20);
        }

        // Native hosts can animate on load (for example an expanded template).
        // Measure the same stable geometric state before and after our change;
        // never increase displacement tolerance to hide independent host motion.
        private async Task<Rect> StablePose(FrameworkElement native, FrameworkElement relative)
        {
            var watch=Stopwatch.StartNew();
            var stableSince=watch.Elapsed;
            var baseline=Pose(native,relative);

            while (watch.ElapsedMilliseconds < 4000)
            {
                await Settle();
                var current=Pose(native,relative);
                bool stationary=Math.Abs(current.X-baseline.X)<=0.05 &&
                    Math.Abs(current.Y-baseline.Y)<=0.05 &&
                    Math.Abs(current.Width-baseline.Width)<=0.05 &&
                    Math.Abs(current.Height-baseline.Height)<=0.05;
                if (!stationary)
                {
                    baseline=current;
                    stableSince=watch.Elapsed;
                }
                else if (watch.Elapsed-stableSince>=TimeSpan.FromMilliseconds(300))
                    return current;
            }

            throw new TimeoutException("Native host geometry did not stabilize.");
        }

        private static FrameworkElement Native(FrameworkElement mounted)
            => (mounted as Border)?.Child as FrameworkElement
               ?? throw new InvalidOperationException("No root native representation.");
        private static Rect Pose(FrameworkElement native, FrameworkElement relative)
            => native.TransformToVisual(relative).TransformBounds(new Rect(0,0,native.RenderSize.Width,native.RenderSize.Height));
        private static bool Hit(FrameworkElement native, FrameworkElement subtree, Rect rootBounds)
        {
            var center = new Point(rootBounds.X + rootBounds.Width/2, rootBounds.Y + rootBounds.Height/2);
            foreach (var hit in VisualTreeHelper.FindElementsInHostCoordinates(center,subtree))
                for (DependencyObject? p = hit; p != null; p = VisualTreeHelper.GetParent(p))
                {
                    if (ReferenceEquals(p,native)) return true;
                    if (ReferenceEquals(p,subtree)) break;
                }
            return false;
        }

        private async Task Displacement()
        {
            Button? an = null, bn = null;
            var ar = new RotateTransform(); var br = new RotateTransform();
            UIButton ButtonFor(string text, RotateTransform rotation, Action<Button> capture)
                => new UIButton(text).Native(n =>
                {
                    capture(n); n.Width=100; n.Height=54;
                    n.HorizontalAlignment=HorizontalAlignment.Center;
                    n.RenderTransform=rotation; n.RenderTransformOrigin=new Point(0.5,0.5);
                });
            var a = ButtonFor("A",ar,n => an=n);
            var b = ButtonFor("B",br,n => bn=n);
            var root = new UIStack
            {
                new UIStack { a }.Native(n => { n.Width=480; n.Height=130; n.Padding=new Thickness(0,30,0,0); }),
                new UIStack { b }.Native(n => { n.Width=480; n.Height=130; n.Padding=new Thickness(0,30,0,0); })
            };
            await WithMounted(root,async mounted =>
            {
                var na=an!; var nb=bn!;
                var a0=Pose(na,mounted); var b0=Pose(nb,mounted);
                Check(a0.Width>0 && b0.Width>0,"Both native buttons arranged");
                var aslot=LayoutInformation.GetLayoutSlot(na);
                var bslot=LayoutInformation.GetLayoutSlot(nb);
                a.LayoutBounds=Move(130,12); b.LayoutBounds=Move(-130,-12);
                await Settle();
                Expect(Pose(na,mounted),Shift(a0,130,12),"A displaced exactly");
                Expect(Pose(nb,mounted),Shift(b0,-130,-12),"B displaced exactly");
                Expect(LayoutInformation.GetLayoutSlot(na),aslot,"A native layout slot unchanged");
                Expect(LayoutInformation.GetLayoutSlot(nb),bslot,"B native layout slot unchanged");
                if (a.Bounds is { } actual && b.Bounds is { } other)
                {
                    Check(Hit(na,mounted,actual) && Hit(nb,mounted,other),"Displaced centers hit the correct native buttons");
                    Check(!Hit(na,mounted,Shift(actual,-130,-12)) && !Hit(nb,mounted,Shift(other,130,12)),
                        "Vacated centers no longer hit their buttons");
                    Expect(actual,na.TransformToVisual(null).TransformBounds(new Rect(0,0,na.RenderSize.Width,na.RenderSize.Height)),
                        "Public Bounds reads actual absolute presentation");
                }
                else Check(false,"Mounted Bounds readable");
                a.LayoutBounds=Move(-110,16);
                await Settle();
                Expect(Pose(na,mounted),Shift(a0,-110,16),"A changes independently");
                Expect(Pose(nb,mounted),Shift(b0,-130,-12),"B remains unchanged");
                ar.Angle=37; br.Angle=-28; na.Width=140; nb.Width=125;
                na.Translation=new Vector3(18,0,0); nb.Translation=new Vector3(-12,0,0);
                await Settle();
                var at=Pose(na,mounted); var bt=Pose(nb,mounted);
                a.LayoutBounds=Auto; b.LayoutBounds=Auto;
                await Settle();
                var nativeA=Pose(na,mounted); var nativeB=Pose(nb,mounted);
                Expect(at,Shift(nativeA,-110,16),"A survives native rotation, width and translation");
                Expect(bt,Shift(nativeB,-130,-12),"B survives native rotation, width and translation");
                a.LayoutBounds=Fill.Lerp(Move(120,40),0.5,Easing.EaseIn);
                await Settle();
                Expect(Pose(na,mounted),Shift(nativeA,30,10),"Native eased displacement");
                var stable=Pose(na,mounted);
                await Settle();
                Expect(Pose(na,mounted),stable,"No delayed drift");
                for (int i=0;i<8;i++)
                {
                    a.LayoutBounds=Move(i*10-40, i-4);
                    b.LayoutBounds=Move(40-i*10,4-i);
                    await Settle();
                    Expect(Pose(na,mounted),Shift(nativeA,i*10-40,i-4),$"Interleaved sample {i} A");
                    Expect(Pose(nb,mounted),Shift(nativeB,40-i*10,4-i),$"Interleaved sample {i} B");
                }
                a.LayoutBounds=Auto; b.LayoutBounds=Auto;
                await Settle();
                Expect(Pose(na,mounted),nativeA,"A Auto restores transformed native pose");
                Expect(Pose(nb,mounted),nativeB,"B Auto restores transformed native pose");
            });
        }

        // Regression probes: compare the actual compositor channel with XAML
        // geometry, while preserving the real component pipeline. Each probe
        // also checks the underlying offset hook without depending on Measure.
        private async Task DisplacementDiagnostics()
        {
            await Group("Offset diagnostic — Button (positive control)",
                () => DiagnoseOffset(new UIButton("Probe")));
            await Group("Offset diagnostic — TextBox",
                () => DiagnoseOffset(new UITextBox("Probe")));
            await Group("Offset diagnostic — StackPanel",
                () => DiagnoseOffset(new UIStack { new UIText("Probe") }));
            await Group("Offset diagnostic — ContentControl",
                () => DiagnoseOffset(new UIField<int>(5)));
        }

        private async Task DiagnoseOffset(FlowElement element)
        {
            const double dx=37, dy=19;
            var delta=new Vector3((float)dx,(float)dy,0);
            var trace=new StringBuilder();
            var root=new UIStack(UIOrientation.Horizontal)
            {
                element,
                new UIButton("Next").WithBounds(SizeOf(80,100))
            }.Native(n=>n.Spacing=0);

            await WithMounted(root,async mounted=>
            {
                var panel=(StackPanel)Native(mounted);
                var n=(FrameworkElement)panel.Children[0];
                var controller=NativeCoreController.GetController(n);
                if(controller?.Measure is not { } measure || controller.Arrange is not { } arrange)
                {
                    Check(false,"No native interception controller for diagnostic");
                    return;
                }

                element.LayoutBounds=SizeOf(240,100);
                await Settle();
                var visual=ElementCompositionPreview.GetElementVisual(n);
                int measures=0, arranges=0;
                Vector3 lastMeasureOffset=visual.Offset, lastArrangeOffset=visual.Offset;
                var nativeTransform=n.RenderTransform;
                controller.Measure=(available,original)=>
                {
                    measures++;
                    var size=measure(available,original);
                    lastMeasureOffset=visual.Offset;
                    return size;
                };
                controller.Arrange=(final,original)=>
                {
                    arranges++;
                    var size=arrange(final,original);
                    lastArrangeOffset=visual.Offset;
                    return size;
                };

                void Record(string label)
                {
                    var current=ElementCompositionPreview.GetElementVisual(n);
                    trace.AppendLine($"{label}: relative={Pose(n,panel)} absolute={element.Bounds} " +
                        $"offset={current.Offset} originalVisual={visual.Offset} " +
                        $"measure={measures} arrange={arranges} " +
                        $"offsetAfterMeasure={lastMeasureOffset} offsetAfterArrange={lastArrangeOffset} " +
                        $"slot={LayoutInformation.GetLayoutSlot(n)} desired={n.DesiredSize}");
                }
                bool Moved(Rect prior,double x,double y)=>Near(Pose(n,panel),Shift(prior,x,y));
                bool OffsetMoved(Vector3 prior,Vector3 requested)
                    => Vector3.Distance(visual.Offset,prior+requested)<=0.1f;

                bool standard=false;
                try
                {
                    var baseline=Pose(n,panel);
                    var raw=visual.Offset;
                    Record("BASELINE explicit size");
                    element.LayoutBounds=Fill.WithSize(Px(240),Px(100)).Move(new Anchor(dx,dy),Px(1));
                    Record("AFTER DECLARATION");
                    await Settle();
                    Record("NORMAL same-size move");
                    standard=Moved(baseline,dx,dy);
                    trace.AppendLine($"NORMAL results: XAML={standard}, compositor={OffsetMoved(raw,delta)}");
                    await Task.Delay(250);
                    Record("LATE after 250ms");

                    n.InvalidateArrange();
                    await Settle();
                    Record("FORCED ARRANGE");

                    // Reset removes the FlowUI offset hook synchronously.
                    element.LayoutBounds=Auto;
                    await Settle();
                    element.LayoutBounds=SizeOf(240,100);
                    await Settle();
                    baseline=Pose(n,panel); raw=visual.Offset;
                    Record("RESET explicit size");

                    // A size change gives WinUI an independent reason to arrange.
                    element.LayoutBounds=Fill.WithSize(Px(241),Px(101)).Move(new Anchor(dx,dy),Px(1));
                    await Settle();
                    Record("SIZE+MOVE");
                    trace.AppendLine($"SIZE+MOVE expected relative={new Rect(baseline.X+dx,baseline.Y+dy,241,101)}");

                    element.LayoutBounds=Auto;
                    await Settle();
                    element.LayoutBounds=SizeOf(240,100);
                    await Settle();
                    baseline=Pose(n,panel); raw=visual.Offset;

                    // Offset-only positive control, with the production hook but
                    // outside FlowUI's measurement callbacks. No double attachment.
                    using(var hook=NativeOffsetController.Attach(visual))
                    {
                        hook.SetDisplacement(delta);
                        Record("DIRECT OFFSET immediate");
                        await Settle();
                        Record("DIRECT OFFSET settled");
                        trace.AppendLine($"DIRECT results: XAML={Moved(baseline,dx,dy)}, compositor={OffsetMoved(raw,delta)}");
                    }
                    await Settle();
                    Record("DIRECT restored");

                    // Establish a non-identity native XAML transform independently,
                    // then check the exact same FlowUI move again.
                    n.RenderTransform=new TranslateTransform { X=1, Y=1 };
                    await Settle();
                    baseline=Pose(n,panel); raw=visual.Offset;
                    Record("NATIVE TRANSFORM baseline");
                    element.LayoutBounds=Fill.WithSize(Px(240),Px(100)).Move(new Anchor(dx,dy),Px(1));
                    await Settle();
                    Record("NATIVE TRANSFORM + FlowUI move");
                    trace.AppendLine($"WITH TRANSFORM results: XAML={Moved(baseline,dx,dy)}, compositor={OffsetMoved(raw,delta)}");
                }
                finally
                {
                    try
                    {
                        element.LayoutBounds=Auto;
                        n.RenderTransform=nativeTransform;
                        await Settle();
                    }
                    finally
                    {
                        controller.Measure=measure;
                        controller.Arrange=arrange;
                        if (!standard)
                            Debug.WriteLine($"\n=== OFFSET DIAGNOSTIC {n.GetType().Name} ===\n{trace}");
                    }
                }
                Check(standard, "Same-size displacement diagnostic: " + n.GetType().Name + "\n" + trace);
            });
        }

        private async Task Cards()
        {
            var cards = Enumerable.Range(0,4).Select(i=>new UIButton($"Card {i+1}")
                .WithBounds(SizeOf(120,56)).Native(n=>
                {
                    n.MinWidth=0; n.MinHeight=0; n.HorizontalAlignment=HorizontalAlignment.Left;
                })).ToArray();
            var root=new UIStack(UIOrientation.Horizontal).Native(n=>n.Spacing=0);
            foreach(var c in cards) root.Add(c);
            await WithMounted(root,async mounted=>
            {
                var panel=(StackPanel)Native(mounted);
                var first=(FrameworkElement)panel.Children[0];
                var last=(FrameworkElement)panel.Children[3];
                double Spread()=>Pose(last,panel).X-Pose(first,panel).X;
                Expect(Spread(),360,"Four cards normally occupy full widths");
                Expect(panel.DesiredSize.Width,480,"Auto parent consumes sum");
                foreach(var c in cards.Take(3)) c.LayoutBounds=SizeOf(120,56).Relinquish(BoundsDirection.Right,Px(88));
                await Settle();
                Expect(Spread(),96,"Three cards relinquish exactly 88 each");
                Expect(panel.DesiredSize.Width,216,"Parent desired width follows relinquishment");
                Check(panel.Children.OfType<FrameworkElement>().All(n=>Near(n.RenderSize.Width,120)),
                    "Every card retains visual width");
                foreach(var c in cards.Take(3)) c.LayoutBounds=SizeOf(120,56).Relinquish(BoundsDirection.Horizontal);
                await Settle();
                Expect(Spread(),0,"Complete horizontal relinquishment stacks at one origin");
                Expect(panel.DesiredSize.Width,120,"Only non-relinquished card consumes width");
                foreach(var c in cards) c.LayoutBounds=SizeOf(120,56);
                await Settle();
                Expect(Spread(),360,"Reactive restoration returns parent layout");
            });
        }

        private async Task ParentConstraints()
        {
            var a=new UIButton("A").WithBounds(SizeOf(160,50)).Native(n=>
            { n.MinWidth=0; n.MinHeight=0; n.HorizontalAlignment=HorizontalAlignment.Left; });
            var b=new UIButton("B").WithBounds(SizeOf(70,30)).Native(n=>
            { n.MinWidth=0; n.MinHeight=0; n.HorizontalAlignment=HorizontalAlignment.Left; });
            var root=new UIStack { a,b }.Native(n=>n.Spacing=5);
            await WithMounted(root,async mounted=>
            {
                var panel=(StackPanel)Native(mounted);
                var first=(FrameworkElement)panel.Children[0];
                Expect(panel.DesiredSize,new Size(160,85),"Fully auto vertical parent aggregates child contributions");
                var context=new NaturalBoundsContext(root,new Size(300,200));
                context.MeasureVertical(new FlowElement[]{a,b},5);
                Expect(new Size(context.Width,context.Height),new Size(160,85),"Component convenience measures owned children");
                context.MeasureHorizontal(new FlowElement[]{a,b},5);
                Expect(new Size(context.Width,context.Height),new Size(235,50),"Horizontal convenience sums contributions");
                context.MeasureOverlay(new FlowElement[]{a,b});
                Expect(new Size(context.Width,context.Height),new Size(160,50),"Overlay convenience takes maximum per axis");

                root.LayoutBounds=SizeOf(100,70);
                await Settle();
                Expect(panel.RenderSize.Width,100,"Parent has explicit width independent of child");
                Expect(panel.RenderSize.Height,70,"Parent has explicit height independent of child");
                Expect(first.RenderSize.Width,160,"Explicit child may exceed constrained parent width");
                root.LayoutBounds=Auto;
                await Settle();
                Expect(panel.DesiredSize,new Size(160,85),"Auto parent restored after explicit constraint");

                // A real change in member contribution, not only a position change.
                a.LayoutBounds=SizeOf(160,50).Relinquish(BoundsDirection.Bottom,Px(20));
                await Settle();
                Expect(panel.DesiredSize,new Size(160,65),"Vertical relinquishment propagates to auto parent");
                Expect(first.RenderSize.Height,50,"Vertical relinquishment preserves visual height");
            });
        }

        private async Task NativeDimensions()
        {
            // Native Width/Height must survive independent FlowUI presentation
            // declarations; Auto restores the original native sizing behavior.
            var a=new UIButton("Native size").Native(n=>
            {
                n.Width=120; n.Height=56; n.MinWidth=0; n.MinHeight=0;
                n.HorizontalAlignment=HorizontalAlignment.Left;
            });
            var b=new UIButton("Next").WithBounds(SizeOf(100,56));
            var root=new UIStack(UIOrientation.Horizontal) { a,b }.Native(n=>n.Spacing=0);
            await WithMounted(root,async mounted=>
            {
                var panel=(StackPanel)Native(mounted);
                var first=(FrameworkElement)panel.Children[0]; var next=(FrameworkElement)panel.Children[1];
                double Spread()=>Pose(next,panel).X-Pose(first,panel).X;
                Expect(Spread(),120,"Baseline native width");
                a.LayoutBounds=Auto.Relinquish(BoundsDirection.Right,Px(40));
                await Settle();
                Expect(Spread(),80,"Native Width relinquishment");
                Expect(first.RenderSize.Width,120,"Native Width retained visually");
                a.LayoutBounds=SizeOf(180,80);
                await Settle();
                Expect(first.RenderSize.Width,180,"Explicit FlowUI width overrides initial native width");
                Expect(first.RenderSize.Height,80,"Explicit FlowUI height overrides initial native height");
                Expect(first.Width,120,"Native Width property is not overwritten");
                Expect(first.Height,56,"Native Height property is not overwritten");
                a.LayoutBounds=Auto;
                await Settle();
                Expect(first.RenderSize.Width,120,"Auto restores native width");
                Expect(first.RenderSize.Height,56,"Auto restores native height");
            });
        }

        private async Task Lifecycle()
        {
            var tree = new UITreeView();
            tree.AddFile("One.zip");
            tree.LayoutBounds=SizeOf(240,100);
            NativeCoreController? retired=null;
            FrameworkElement? oldNative=null;
            for (int i=0;i<2;i++)
            {
                await WithMounted(tree,async mounted=>
                {
                    var n=Native(mounted);
                    var c=NativeCoreController.GetController(n);
                    Check(c?.Measure != null && c.Arrange != null,$"Cycle {i+1}: controller callbacks installed");
                    if (i==1) Check(ReferenceEquals(oldNative,n), "Cached TreeView native instance reused");
                    oldNative=n; retired=c;
                    if (i==0)
                    {
                        var previousMode=WinUIRenderer.ErrorMode;
                        FrameworkElement? duplicate=null;
                        try
                        {
                            WinUIRenderer.ErrorMode=RenderErrorMode.Show;
                            duplicate=WinUIRenderer.Mount(tree);
                            Check(duplicate is Border { Child: InfoBar } &&
                                ReferenceEquals(NativeCoreController.GetController(n),c) &&
                                c?.IsAttached==true,
                                "Cached native instance rejects duplicate mounting without disturbing the original");
                        }
                        finally
                        {
                            try { if (duplicate!=null) WinUIRenderer.Unmount(duplicate); }
                            finally { WinUIRenderer.ErrorMode=previousMode; }
                        }
                    }
                    var initial=Pose(n,mounted);
                    tree.LayoutBounds=Fill.WithSize(Px(240),Px(100)).Move(Anchor.Right,Px(35));
                    await Settle();
                    Expect(Pose(n,mounted),Shift(initial,35,0),$"Cycle {i+1}: displacement active");
                });
                Check(retired != null && !retired.IsAttached && retired.Measure==null && retired.Arrange==null && NativeCoreController.Find(retired.Core)==null,$"Cycle {i+1}: callbacks disconnected");
                Check(!tree.IsMounted && tree.Bounds==null,$"Cycle {i+1}: public bounds cleared");
                tree.LayoutBounds=SizeOf(240,100);
            }
        }

        private sealed class NaturalContainerProbe : ContainerComponent<NaturalContainerProbe, StackPanel>
        {
            public NaturalContainerProbe() { }

            protected override IChildHost CreateChildHost(StackPanel native)
                => ChildHost.Panel(native);

            protected override void DefineBounds()
                => NaturalBounds.Measure(Children[0]);
        }

        private async Task MultiplePresentations()
        {
            var count=NativeCoreController.ActiveCount;
            var state=new UIState<BoundsDeclaration>(Auto);
            int creations=0;
            var child=new UIButton("Shared").Native(n=>
            {
                n.Width=++creations==1 ? 70 : 130;
                n.Height=40;
                n.MinWidth=0;
                n.MinHeight=0;
                n.HorizontalAlignment=HorizontalAlignment.Left;
            });
            child.Native(_=>child.LayoutBounds=state.Value);
            var root=new NaturalContainerProbe { child };
            var previous=_host.Content;
            var stage=new Canvas();
            FrameworkElement? first=null, second=null;
            try
            {
                first=WinUIRenderer.Mount(root);
                second=WinUIRenderer.Mount(root);
                stage.Children.Add(first);
                stage.Children.Add(second);
                Canvas.SetTop(second,200);
                _host.Content=stage;

                var watch=Stopwatch.StartNew();
                while (!first.IsLoaded || !second.IsLoaded)
                {
                    if (watch.ElapsedMilliseconds>4000)
                        throw new TimeoutException("Both presentation hosts must load.");
                    await Task.Delay(15);
                }
                await Settle();

                var a=(StackPanel)Native(first);
                var b=(StackPanel)Native(second);
                var na=(FrameworkElement)a.Children[0];
                var nb=(FrameworkElement)b.Children[0];
                Check(!ReferenceEquals(na,nb),"Independent native child instances");
                Expect(a.DesiredSize.Width,70,"First natural measurement uses its own child");
                Expect(b.DesiredSize.Width,130,"Second natural measurement uses its own child");

                state.Value=SizeOf(180,64);
                await Settle();
                Expect(na.RenderSize,new Size(180,64),"Reactive bounds update first presentation");
                Expect(nb.RenderSize,new Size(180,64),"Reactive bounds update second presentation");
                Expect(a.DesiredSize.Width,180,"First parent sees updated contribution");
                Expect(b.DesiredSize.Width,180,"Second parent sees updated contribution");

                var pa=Pose(na,a);
                var pb=Pose(nb,b);
                state.Value=Fill.WithSize(Px(180),Px(64)).Move(new Anchor(21,13),Px(1));
                await Settle();
                Expect(Pose(na,a),Shift(pa,21,13),"First representation displaced");
                Expect(Pose(nb,b),Shift(pb,21,13),"Second representation displaced");
                Check(child.Bounds is { } latest &&
                    Near(latest,nb.TransformToVisual(null).TransformBounds(new Rect(0,0,nb.RenderSize.Width,nb.RenderSize.Height))),
                    "Bounds selects most recently attached loaded representation");

                stage.Children.Remove(second);
                WinUIRenderer.Unmount(second);
                second=null;
                await Settle();
                Check(child.Bounds is { } remaining &&
                    Near(remaining,na.TransformToVisual(null).TransformBounds(new Rect(0,0,na.RenderSize.Width,na.RenderSize.Height))),
                    "Unmounting latest presentation preserves remaining Bounds");

                state.Value=SizeOf(100,48);
                await Settle();
                Expect(na.RenderSize,new Size(100,48),"Remaining presentation still reacts");
                Expect(a.DesiredSize.Width,100,"Remaining parent still measures its own child");
                state.Value=Auto;
                await Settle();
                Expect(a.DesiredSize.Width,70,"Remaining presentation restores native contribution");
                Expect(na.Width,70,"Native property remains unchanged");
            }
            finally
            {
                try
                {
                    _host.Content=null;
                    stage.Children.Clear();
                    try { if (second!=null) WinUIRenderer.Unmount(second); }
                    finally { if (first!=null) WinUIRenderer.Unmount(first); }
                }
                finally { _host.Content=previous; }
            }
            Check(!root.IsMounted && child.Bounds==null,"All presentations removed");
            Check(NativeCoreController.ActiveCount==count,"Native controller registry returns to baseline");
        }

        private sealed class SpatialStylesheet : Stylesheet
        {
            public SpatialStylesheet()
            {
                Rule<FlowElement>(
                    element=>element.LayoutBounds=Fill.WithSize(Px(160),Px(30))
                        .Move(Anchor.Top,Px(12))
                        .Relinquish(BoundsDirection.Bottom,Px(10)),
                    element=>element.Tags.Contains("FloatingHeading"),
                    "Tagged headers float above panels and reserve less vertical space.");

                Rule<UIText,TextBlock>(
                    "The floating heading retains native text styling.",
                    native:n=>n.FontSize=18,
                    predicate:element=>element.Tags.Contains("FloatingHeading"));
            }
        }

        private async Task StylesheetSpatial()
        {
            var header=new UIText("Section").Tag("FloatingHeading");
            var sibling=new UIButton("Next").WithBounds(SizeOf(100,40));
            var sheet=new SpatialStylesheet();
            var root=new UIStack { header,sibling }.Native(n=>n.Spacing=0).Stylesheet(sheet);

            await WithMounted(root,async mounted=>
            {
                var panel=(StackPanel)Native(mounted);
                var n=(TextBlock)panel.Children[0];
                var next=(FrameworkElement)panel.Children[1];
                Check(sheet.Conventions.Count==2 && sheet.Conventions[0].HasLogicalConfiguration &&
                    sheet.Conventions[1].HasNativeConfiguration,"Spatial and native rules are documented");
                Expect(n.FontSize,18,"Native stylesheet rule applied");
                Expect(n.RenderSize,new Size(160,30),"Logical stylesheet rule sets presentation");
                Expect(n.DesiredSize,new Size(160,20),"Logical stylesheet rule relinquishes contribution");

                var displaced=Pose(n,panel);
                var adjacent=Pose(next,panel);
                header.LayoutBounds=SizeOf(160,30);
                await Settle();
                Expect(displaced,Shift(Pose(n,panel),0,-12),"Stylesheet displacement independent of measurement");
                Expect(Pose(next,panel).Y,adjacent.Y+10,"Native parent reclaims relinquished space");
                Check(root.Children.Count==2 && panel.Children.Count==2,"Stylesheet leaves hierarchy intact");

                header.LayoutBounds=Auto;
                await Settle();
                Check(n.DesiredSize.Width<160 && n.DesiredSize.Height<30,"Explicit Auto restores native text measurement");
                Expect(n.FontSize,18,"Native stylesheet properties preserved");
            });
        }

        private async Task Overflow()
        {
            var originalClip=new RectangleGeometry { Rect=new Rect(-20,-10,300,100) };
            var child=new UIButton("Overflow").WithBounds(
                Fill.WithSize(Px(160),Px(40)).Move(Anchor.Right,Px(20)));
            var root=new UIStack { child }.WithBounds(SizeOf(100,50))
                .Native(n=>n.Clip=originalClip);

            StackPanel? owner=null;
            var replacement=new RectangleGeometry { Rect=new Rect(0,0,90,45) };
            await WithMounted(root,async mounted=>
            {
                var panel=(StackPanel)Native(mounted);
                owner=panel;
                var n=(FrameworkElement)panel.Children[0];
                var desired=panel.DesiredSize;
                var pose=Pose(n,panel);
                Check(ReferenceEquals(panel.Clip,originalClip),"Show retains existing native clip");

                root.LayoutBounds=SizeOf(100,50).WithOverflow(BoundsOverflow.Hide);
                await Settle();
                var clip=panel.Clip;
                Check(clip!=null && !ReferenceEquals(clip,originalClip),"Hide owns a separate rectangle");
                if (clip!=null)
                    Expect(clip.Rect,new Rect(0,0,panel.RenderSize.Width,panel.RenderSize.Height),
                        "Hide clips to the owning component's render rectangle");
                Expect(panel.DesiredSize,desired,"Hide does not change contribution");
                Expect(Pose(n,panel),pose,"Hide does not change child geometry");

                root.LayoutBounds=SizeOf(120,65).WithOverflow(BoundsOverflow.Hide);
                await Settle();
                if (panel.Clip is { } resizedClip)
                    Expect(resizedClip.Rect,new Rect(0,0,120,65),"Clip tracks resolved size changes");
                else Check(false,"Clip remains installed after resize");

                panel.Clip=replacement;
                Check(!ReferenceEquals(panel.Clip,replacement),"Hide retains clip ownership after native assignment");
                root.LayoutBounds=SizeOf(120,65).WithOverflow(BoundsOverflow.Show);
                await Settle();
                Check(ReferenceEquals(panel.Clip,replacement),"Show restores the latest native clip");
                root.LayoutBounds=Auto.WithOverflow(BoundsOverflow.Hide);
                await Settle();
                if (panel.Clip is { } automaticClip)
                    Expect(automaticClip.Rect,new Rect(0,0,panel.RenderSize.Width,panel.RenderSize.Height),
                        "Overflow is independent of Auto geometry");
                else Check(false,"Automatic geometry still clips when requested");
            });
            Check(owner!=null && ReferenceEquals(owner.Clip,replacement),
                "Unmount restores native clip ownership");
        }

        private static UITreeView Tree()
        {
            var t=new UITreeView();
            t.AddFile("Folder/One.zip");
            return t;
        }

        // Test every built-in concrete component family, including both generic UI<T>
        // paths and all collection materialization adapters. Match the projected type
        // to avoid treating WinUIRenderer's error InfoBar as a successful mount.
        private async Task Compatibility()
        {


            var cases=new (string Name, Func<FlowElement> Create, Type NativeType)[]
            {
                ("UIElement",()=>new FlowElement(),typeof(Border)),
                ("UI<Button>",()=>new UI<Button>().Native(n=>n.Content="Probe"),typeof(Button)),
                ("UI<TextBlock> with binding",()=>new UI<TextBlock>(null,
                    new NativeBinding<TextBlock>("Text",n=>n.Text,"Probe")),typeof(TextBlock)),
                ("UI<Border>",()=>new UI<Border>(),typeof(Border)),
                ("UI<ColorPicker>",()=>new UI<ColorPicker>(),typeof(ColorPicker)),
                ("UI<RadioButtons>",()=>new UI<RadioButtons>(),typeof(RadioButtons)),
                ("UI<Rectangle>",()=>new UI<Microsoft.UI.Xaml.Shapes.Rectangle>(),typeof(Microsoft.UI.Xaml.Shapes.Rectangle)),
                ("UIButton",()=>new UIButton("Probe"),typeof(Button)),
                ("UIText",()=>new UIText("Probe"),typeof(TextBlock)),
                ("UITextBox",()=>new UITextBox("Probe"),typeof(TextBox)),
                ("UINumberBox",()=>new UINumberBox(5),typeof(NumberBox)),
                ("UISlider",()=>new UISlider(50,0,100),typeof(Slider)),
                ("UIToggle",()=>new UIToggle(true),typeof(ToggleSwitch)),
                ("UIComboBox<string>",()=>new UIComboBox<string>(new[]{"A","B"},0),typeof(ComboBox)),
                ("UIIndicator",()=>new UIIndicator(true),typeof(Microsoft.UI.Xaml.Shapes.Ellipse)),
                ("UIProgress",()=>new UIProgress(50),typeof(ProgressBar)),
                ("UIError",()=>new UIError("Probe","Message"),typeof(InfoBar)),
                ("UIStack",()=>new UIStack { new UIButton("Child") },typeof(StackPanel)),
                ("UIWrap",()=>new UIWrap { new UIButton("Child") },typeof(CommunityToolkit.WinUI.Controls.WrapPanel)),
                ("UIExpander",()=>new UIExpander("Probe") { new UIText("Child") },typeof(Expander)),
                ("UIScrollViewer",()=>new UIScrollViewer { new UIText("Child") },typeof(ScrollViewer)),
                ("UIGrid",()=>new UIGrid(new FlowElement[,]{{new UIText("Child")}}),typeof(Grid)),
                ("UIFlexGrid",()=>new UIFlexGrid(new FlowElement[,]{{new UIText("Child")}}),typeof(Border)),
                ("UITreeView",Tree,typeof(TreeView)),
                ("UIField",()=>new UIField(valueType: typeof(string), value: "Probe"),typeof(ContentControl)),
                ("UIField<int>",()=>new UIField<int>(5),typeof(ContentControl)),
                ("UICollection",()=>new UICollection(new[]{1,2}),typeof(ContentControl)),
                ("UICollection1D<int>",()=>new UICollection1D<int>(new[]{1,2}),typeof(ContentControl)),
                ("UICollection2D<int>",()=>new UICollection2D<int>(new[,]{{1,2},{3,4}}),typeof(ContentControl)),
                ("UICollectionEnumerable<int>",()=>new UICollectionEnumerable<int>(Enumerable.Range(1,2)),typeof(ContentControl)),
                ("UICollectionList<int>",()=>new UICollectionList<int>(new List<int>{1,2}),typeof(ContentControl)),
                ("UICollectionReadOnlyList<int>",()=>new UICollectionReadOnlyList<int>(new[]{1,2}),typeof(ContentControl)),
                ("Custom DefineBounds probe",()=>new NaturalProbe(),typeof(Border)),
            };
            foreach(var item in cases)
                await Group(item.Name,async ()=>await Audit(item.Create(),item.NativeType));

            // Outer bounds support does not imply that an internal child host
            // tolerates spatial children. Check container ingress separately.
            var hosts=new (string Name, Func<UIButton,FlowElement> Create)[]
            {
                ("UIStack",child=>new UIStack { child }),
                ("UIWrap",child=>new UIWrap { child }),
                ("UIExpander",child=>new UIExpander("Probe") { child }),
                ("UIScrollViewer",child=>new UIScrollViewer { child }),
                ("UIGrid",child=>new UIGrid(new FlowElement[,]{{child}})),
                ("UIFlexGrid",child=>new UIFlexGrid(new FlowElement[,]{{child}}))
            };
            foreach(var item in hosts)
                await Group(item.Name+" child hosting", async ()=>await AuditChild(item.Create));
        }

        private async Task AuditChild(Func<UIButton,FlowElement> create)
        {
            Button? native=null;
            var child=new UIButton("Child").WithBounds(SizeOf(110,44)).Native(n=>
            {
                native=n; n.MinWidth=0; n.MinHeight=0;
                n.HorizontalAlignment=HorizontalAlignment.Left;
                n.VerticalAlignment=VerticalAlignment.Top;
            });
            var parent=create(child);
            await WithMounted(parent,async mounted=>
            {
                Check(native?.IsLoaded==true && child.Bounds.HasValue,"Child real representation loaded");
                if(native is not { } n || child.Bounds==null) return;
                Expect(n.RenderSize.Width,110,"CHILD SIZE: visual width");
                Expect(n.RenderSize.Height,44,"CHILD SIZE: visual height");
                var initial=await StablePose(n,mounted);
                child.LayoutBounds=Fill.WithSize(Px(110),Px(44)).Move(new Anchor(17,9),Px(1));
                var displaced=await StablePose(n,mounted);

                Expect(displaced,Shift(initial,17,9),"CHILD MOVE: displacement through host");
                child.LayoutBounds=SizeOf(110,44).Relinquish(BoundsDirection.Right,Px(30));
                await Settle();
                Expect(n.DesiredSize.Width,80,"CHILD RELINQUISH: reduced desired width");
                Expect(n.RenderSize.Width,110,"CHILD RELINQUISH: visual width preserved");
                child.LayoutBounds=SizeOf(110,44);
                await Settle();
                Expect(n.DesiredSize.Width,110,"CHILD RESTORE: contribution restored");
            });
        }

        private async Task Audit(FlowElement element,Type expectedType)
        {
            var sentinel=new UIButton("Next").WithBounds(SizeOf(80,100));
            var root=new UIStack(UIOrientation.Horizontal) { element,sentinel }.Native(n=>n.Spacing=0);
            NativeCoreController? controller=null;
            await WithMounted(root,async mounted=>
            {
                var panel=(StackPanel)Native(mounted);
                Check(panel.Children.Count==2,"Both component and adjacent sibling mounted");
                if(panel.Children.Count!=2) return;
                var n=(FrameworkElement)panel.Children[0];
                var s=(FrameworkElement)panel.Children[1];
                bool correct=expectedType.IsInstanceOfType(n) && element.Bounds.HasValue &&
                    !(n is InfoBar error && error.Title.StartsWith("Failed to render",StringComparison.Ordinal));
                Check(correct,$"Real representation: expected {expectedType.Name}, actual {n.GetType().Name}");
                if(!correct) return;
                controller=NativeCoreController.GetController(n);
                bool intercepted=controller?.Measure!=null && controller.Arrange!=null;
                Check(intercepted,intercepted ? "INTERCEPTION: measure and arrange callbacks installed" :
                    "INTERCEPTION: no native measure/arrange controller — custom integration or activation support required");
                if(controller!=null)
                    Check(controller.IsAttached && ReferenceEquals(NativeCoreController.Find(controller.Core),controller) &&
                        System.Runtime.InteropServices.Marshal.ReadIntPtr(controller.Core)==controller.Table.Shadow,
                        "IDENTITY: native core registered with its shadow vtable");
                var initial=Pose(n,panel);
                var initialDesired=n.DesiredSize;
                var initialSibling=Pose(s,panel);
                element.LayoutBounds=SizeOf(240,100);
                await Settle();
                Expect(n.RenderSize.Width,240,"SIZE X: explicit visual width");
                Expect(n.RenderSize.Height,100,"SIZE Y: explicit visual height");
                Expect(n.DesiredSize,new Size(240,100),"SIZE: reported contribution");
                var sized=Pose(n,panel);
                var sibling=Pose(s,panel);
                var slot=LayoutInformation.GetLayoutSlot(n);
                element.LayoutBounds=Fill.WithSize(Px(240),Px(100)).Move(new Anchor(37,19),Px(1));
                await Settle();
                Expect(Pose(n,panel),Shift(sized,37,19),"MOVE: visual geometry");
                Expect(Pose(s,panel),sibling,"MOVE: sibling does not move");
                Expect(LayoutInformation.GetLayoutSlot(n),slot,"MOVE: original layout slot");
                element.LayoutBounds=SizeOf(240,100).Relinquish(BoundsDirection.Right,Px(60));
                await Settle();
                Expect(n.DesiredSize.Width,180,"RELINQUISH: contribution");
                Expect(n.RenderSize.Width,240,"RELINQUISH: visual width preserved");
                Expect(Pose(s,panel).X,sibling.X-60,"RELINQUISH: sibling occupies released space");
                element.LayoutBounds=Auto;
                await Settle();
                Expect(Pose(n,panel),initial,"AUTO: initial visual pose restored");
                Expect(n.DesiredSize,initialDesired,"AUTO: original contribution restored");
                Expect(Pose(s,panel),initialSibling,"AUTO: sibling restored");
            });
            Check(!element.IsMounted && element.Bounds==null,"LIFECYCLE: unmount clears logical presentation");
            if(controller!=null)
                Check(!controller.IsAttached && controller.Measure==null && controller.Arrange==null && NativeCoreController.Find(controller.Core)==null,"LIFECYCLE: controller callbacks removed");
        }
    }
}
