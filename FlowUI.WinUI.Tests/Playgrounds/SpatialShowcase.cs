using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using System.Linq;
using Windows.Foundation;
using Windows.UI;
using FlowElement = FlowUI.WinUI.Core.UIElement;

namespace FlowUI.WinUI.Tests;

/// <summary>Interactive demonstration of the spatial contract, using ordinary native controls.</summary>
public static class SpatialShowcase
{
    private static BoundsConfiguration Auto => BoundsConfiguration.Auto;
    private static BoundsConfiguration Fill => BoundsConfiguration.Fill;
    private static BoundsExtent Px(double n) => BoundsExtent.Pixels(n);
    private static BoundsExtent Rel(double n) => BoundsExtent.Relative(n);
    private static BoundsConfiguration SizeOf(double w, double h) => Auto.WithSize(Px(w), Px(h));
    private static SolidColorBrush Brush(byte r, byte g, byte b)
        => new(Color.FromArgb(255, r, g, b));

    private static UIText Text(string text, double size = 14)
        => new UIText(text).Native(n =>
        {
            n.FontSize = size;
            n.TextWrapping = TextWrapping.Wrap;
        });

    private static UIText Subtle(string text)
        => Text(text, 13).Native(n => n.Foreground = Brush(164, 177, 194));

    private static UIStack Column(params FlowElement[] items)
    {
        var stack = new UIStack().Native(n => n.Spacing = 10);
        foreach (var item in items) stack.Add(item);
        return stack;
    }

    private static UIStack Row(params FlowElement[] items)
    {
        var stack = new UIStack(UIOrientation.Horizontal).Native(n => n.Spacing = 10);
        foreach (var item in items) stack.Add(item);
        return stack;
    }

    private static UIWrap Wrap(params FlowElement[] items)
    {
        var wrap = new UIWrap(UIOrientation.Horizontal).Native(n =>
        {
            n.HorizontalSpacing = 16;
            n.VerticalSpacing = 16;
        });
        foreach (var item in items) wrap.Add(item);
        return wrap;
    }

    private static UIStack Card(params FlowElement[] items)
        => Column(items).Native(n =>
        {
            n.Background = Brush(36, 43, 54);
            n.BorderBrush = Brush(59, 70, 87);
            n.BorderThickness = new Thickness(1);
            n.CornerRadius = new CornerRadius(10);
            n.Padding = new Thickness(18);
            n.HorizontalAlignment = HorizontalAlignment.Stretch;
        });

    private static UIStack Stage(params FlowElement[] items)
        => Column(items).Native(n =>
        {
            n.Background = Brush(23, 29, 39);
            n.BorderBrush = Brush(73, 84, 102);
            n.BorderThickness = new Thickness(1);
            n.CornerRadius = new CornerRadius(6);
            n.Padding = new Thickness(20);
            n.HorizontalAlignment = HorizontalAlignment.Stretch;
        });

    private static UIStack Section(string title, string description, params FlowElement[] items)
    {
        var section = Card(Text(title, 20), Subtle(description));
        foreach (var item in items) section.Add(item);
        return section;
    }

    private static UIStack Slider(string title, double value, double min, double max,
        Action<double> set, Func<double, string>? format = null)
    {
        format ??= n => $"{n:0} DIP";
        var label = Subtle($"{title}: {format(value)}");
        var slider = new UISlider(value, min, max, n =>
        {
            label.Text.Value = $"{title}: {format(n)}";
            set(n);
        }).Native(n =>
        {
            n.StepFrequency = 1;
            n.HorizontalAlignment = HorizontalAlignment.Stretch;
        });
        return Column(label, slider);
    }

    private static UIComboBox<string> Choice(string[] values, int initial, Action<string> set)
        => new UIComboBox<string>(values, initial) { OnSelectionCommitted = set }
            .Native(n => n.HorizontalAlignment = HorizontalAlignment.Stretch);

    private static UIToggle Switch(string title, bool value, Action<bool> set)
        => new UIToggle(value, set).Native(n => n.Header = title);

    private static UIButton ActionButton(string title, Action action)
        => new UIButton(title, action).Native(n => n.HorizontalAlignment = HorizontalAlignment.Left);

    private static UIButton Neighbor(string title = "Neighbor")
        => new UIButton(title)
            .WithBounds(SizeOf(108, 40))
            .Native(n =>
            {
                n.Background = Brush(47, 101, 93);
                n.Foreground = Brush(221, 251, 238);
                n.MinWidth = 0;
                n.MinHeight = 0;
                n.HorizontalAlignment = HorizontalAlignment.Left;
                n.VerticalAlignment = VerticalAlignment.Top;
            });

    // Real native Button; no extra presentation wrapper or private ABI access.
    // LayoutUpdated is subscribed through the normal component lifecycle.
    public sealed class ProbeButton : Component<ProbeButton, Button>
    {
        public string Label { get; set; } = "Target";
        public Size? DefinedNaturalSize { get; set; }
        public Action<string>? Report { get; set; }
        public Action? Clicked { get; set; }

        public ProbeButton() { }

        protected override void DefineBounds()
        {
            if (DefinedNaturalSize is { } size)
                NaturalBounds.SetSize(size);
        }

        protected override void Configure(ComponentContext<Button> context)
        {
            var n = context.Native;
            n.Content = Label;
            n.MinWidth = 0;
            n.MinHeight = 0;
            n.Padding = new Thickness(4);
            n.HorizontalAlignment = HorizontalAlignment.Left;
            n.VerticalAlignment = VerticalAlignment.Top;
            n.Background = Brush(66, 106, 184);
            n.Foreground = Brush(245, 249, 255);
        }

        protected override void Connect(ComponentContext<Button> context)
        {
            var n = context.Native;
            string? previous = null;
            void LayoutChanged(object? sender, object args)
            {
                if (Report == null || !n.IsLoaded) return;
                var d = n.DesiredSize;
                var r = n.RenderSize;
                var text = $"Render: {r.Width:0.0} × {r.Height:0.0}    |    Desired: {d.Width:0.0} × {d.Height:0.0}";
                if (n.Parent is FrameworkElement parent)
                {
                    var p = n.TransformToVisual(parent).TransformPoint(new Point(0, 0));
                    text += $"    |    Origin: ({p.X:0.0}, {p.Y:0.0})";
                }
                if (previous == text) return;
                previous = text;
                Report(text);
            }
            void Click(object sender, RoutedEventArgs args) => Clicked?.Invoke();
            if (Report != null)
                context.Subscribe(() => n.LayoutUpdated += LayoutChanged,
                    () => n.LayoutUpdated -= LayoutChanged);
            if (Clicked != null)
                context.Subscribe(() => n.Click += Click, () => n.Click -= Click);
        }
    }

    private static ProbeButton Probe(out UIText readout, string label = "Target",
        Size? natural = null)
    {
        var output = Subtle("Waiting for native layout…");
        readout = output;
        return new ProbeButton
        {
            Label = label,
            DefinedNaturalSize = natural,
            Report = s => output.Text.Value = s
        };
    }

    // A logical stylesheet convention, not a native transform or margin hack.
    private sealed class WorkspaceStylesheet : Stylesheet
    {
        public WorkspaceStylesheet()
        {
            Rule<UIText, TextBlock>(
                "Tagged section labels sit above their panel and reserve less vertical space.",
                configure: e => e.LayoutBounds = Fill
                    .Move(Anchor.Top, Px(9))
                    .Relinquish(BoundsDirection.Bottom, Px(8)),
                native: n => { n.FontSize = 13; n.Foreground = Brush(142, 181, 250); },
                predicate: e => e.Tags.Contains("WorkspaceHeading"));
        }
    }

    private static UIText FloatingHeading(string title)
    {
        var heading = Text(title);
        heading.AddTag("WorkspaceHeading");
        return heading;
    }

    public static UIStack Create(Action? goBack = null)
    {
        var root = Column();
        if (goBack != null) root.Add(ActionButton("‹ Verification environments", goBack));
        root.Add(Text("Spatial showcase", 30));
        root.Add(Subtle("A real workspace layout, followed by interactive experiments with its spatial primitives."));
        root.Add(Workspace());
        root.Add(Text("Explore the primitives", 24));
        root.Add(Subtle("Change each declaration and compare the blue target's presentation with the space its native parent receives."));
        root.Add(SizeExperiment());
        root.Add(MovementExperiment());
        root.Add(RelinquishExperiment());
        root.Add(AnchorExperiment());
        root.Add(OverflowExperiment());
        root.Add(InterpolationExperiment());
        root.Add(NaturalExperiment());
        root.Add(NativeControlsExperiment());
        return root.Stylesheet(new WorkspaceStylesheet()).Native(n =>
        {
            n.Padding = new Thickness(24);
            n.Spacing = 20;
            n.Background = Brush(24, 30, 40);
            n.RequestedTheme = ElementTheme.Dark;
            n.HorizontalAlignment = HorizontalAlignment.Stretch;
        });
    }

    private static UIStack Workspace()
    {
        var status = Text("In progress", 13).Native(n => n.Foreground = Brush(126, 214, 179));
        status.LayoutBounds = Fill.Move(Anchor.Top, Px(8))
            .Relinquish(BoundsDirection.Bottom, Px(6));
        var progress = new UIProgress(67).WithBounds(Auto.WithWidth(Rel(.92)).WithHeight(Px(12)));
        var summary = Subtle("12 of 18 tasks complete");
        var complete = ActionButton("Complete next task", () =>
        {
            var count = Math.Min(18, (int)Math.Round(progress.Value.Value * 18 / 100) + 1);
            progress.Value.Value = count * 100d / 18;
            summary.Text.Value = $"{count} of 18 tasks complete";
            status.Text.Value = count == 18 ? "Complete" : "In progress";
        });
        complete.LayoutBounds = BoundsConfiguration.TopLeft
            .Extend(BoundsDirection.Right, BoundsExtent.Auto)
            .Extend(BoundsDirection.Bottom, BoundsExtent.Auto)
            .Extend(BoundsDirection.Right, Px(12));

        var project = Card(FloatingHeading("PROJECT"), Text("Interface refresh", 23), status,
            summary, progress, complete).WithBounds(Auto.WithWidth(Px(340)));

        var opened = Subtle("Choose how much room the action receives.");
        var target = new ProbeButton
        {
            Label = "Open editor",
            DefinedNaturalSize = new Size(148, 42),
            Clicked = () => opened.Text.Value = "Editor opened · native button interaction preserved"
        };
        var from = Fill;
        var to = Fill.Extend(BoundsDirection.Right, Px(82))
            .Extend(BoundsDirection.Bottom, Px(18))
            .Move(Anchor.Right, Px(8))
            .Relinquish(BoundsDirection.Bottom, Px(10));
        target.LayoutBounds = from.Lerp(to, .5, Easing.SmoothStep);
        var controls = Card(FloatingHeading("QUICK ACTION"), Text("Workspace actions", 21),
            target, Slider("Action prominence", 50, 0, 100,
                t => target.LayoutBounds = from.Lerp(to, t / 100, Easing.SmoothStep),
                t => $"{t:0}%"), opened).WithBounds(Auto.WithWidth(Px(340)));

        var strip = Row(Neighbor("Design"), Neighbor("Review"), Neighbor("Publish"));
        var preview = Column(strip).WithBounds(SizeOf(240, 42).WithOverflow(BoundsOverflow.Hide))
            .Native(n =>
            {
                n.Background = Brush(23, 29, 39);
                n.BorderBrush = Brush(88, 102, 124);
                n.BorderThickness = new Thickness(1);
                n.HorizontalAlignment = HorizontalAlignment.Left;
            });
        var activity = Card(FloatingHeading("ACTIVITY"), Text("Upcoming milestones", 21),
            Subtle("Compact preview"), preview,
            Switch("Clip compact preview", true, hide =>
                preview.LayoutBounds = SizeOf(240, 42).WithOverflow(hide ? BoundsOverflow.Hide : BoundsOverflow.Show)))
            .WithBounds(Auto.WithWidth(Px(390)));

        return Card(Text("Workspace overview", 24),
            Wrap(project, controls, activity));
    }

    private static UIStack SizeExperiment()
    {
        var target = Probe(out var metrics);
        double width = 55, height = 52;
        var mode = "Pixels";
        var declaration = Subtle("");
        void Apply()
        {
            target.LayoutBounds = mode switch
            {
                "Auto" => Auto,
                "Relative" => Auto.WithSize(Rel(.25 + width * .005), Px(height)),
                _ => SizeOf(80 + width * 2, height)
            };
            declaration.Text.Value = mode switch
            {
                "Auto" => "Auto — original native measurement",
                "Relative" => $"Width {25 + width * .5:0}% of available width; height {height:0} DIP",
                _ => $"Width {80 + width * 2:0} DIP; height {height:0} DIP"
            };
        }
        Apply();

        var stage = Stage(target, Neighbor()).WithBounds(Auto.WithHeight(Px(160)));
        return Section("Size and automatic measurement",
            "Auto preserves native geometry. Relative widths use the finite width of this vertical host.",
            stage, metrics, declaration,
            Choice(new[] { "Auto", "Pixels", "Relative" }, 1, value => { mode = value; Apply(); }),
            Slider("Width setting", width, 0, 100, value => { width = value; Apply(); }, n => $"{n:0}%"),
            Slider("Explicit height", height, 28, 80, value => { height = value; Apply(); }));
    }

    private static UIStack MovementExperiment()
    {
        var target = Probe(out var metrics).WithBounds(SizeOf(160, 50));
        RotateTransform? rotation = null;
        target.Native(n =>
        {
            rotation = new RotateTransform();
            n.RenderTransform = rotation;
            n.RenderTransformOrigin = new Point(.5, .5);
        });
        double x = 0, y = 0;
        void Apply() => target.LayoutBounds = Fill.WithSize(Px(160), Px(50))
            .Move(new Anchor(x, y), Px(1));
        Apply();
        return Section("Displacement and independent native transforms",
            "The target moves while its measured contribution and the neighboring button remain unchanged. Rotate it to exercise native transform coexistence.",
            Stage(Row(target, Neighbor())).WithBounds(Auto.WithHeight(Px(126))), metrics,
            Slider("Horizontal movement", x, -18, 36, v => { x = v; Apply(); }),
            Slider("Vertical movement", y, -16, 35, v => { y = v; Apply(); }),
            Slider("Native rotation", 0, -20, 20, v => { if (rotation != null) rotation.Angle = v; },
                v => $"{v:0}°"));
    }

    private static UIStack RelinquishExperiment()
    {
        var target = Probe(out var metrics);
        double release = 30;
        bool all = false, relative = false;
        void Apply()
        {
            var bounds = Fill.WithSize(Px(180), Px(56));
            target.LayoutBounds = all
                ? bounds.Relinquish(BoundsDirection.Right)
                : bounds.Relinquish(BoundsDirection.Right, relative ? Rel(release / 100) : Px(release));
        }
        Apply();
        return Section("Relinquishment",
            "The blue button retains its width. The green neighbor moves into the space released from native measurement.",
            Stage(Row(target, Neighbor())).WithBounds(Auto.WithHeight(Px(112))), metrics,
            Slider("Release amount", release, 0, 100, v => { release = v; Apply(); }, n => $"{n:0}"),
            Switch("Interpret amount as percentage of width", relative, v => { relative = v; Apply(); }),
            Switch("Release entire horizontal contribution", all, v => { all = v; Apply(); }));
    }

    private static UIStack AnchorExperiment()
    {
        var target = Probe(out var metrics, "Tile", new Size(150, 44));
        var anchor = "Full rectangle";
        double extension = 20, bottom = 20;
        bool automatic = false;
        void Apply()
        {
            var b = anchor switch
            {
                "Top edge" => BoundsConfiguration.TopEdge,
                "Top-left point" => BoundsConfiguration.TopLeft,
                "Center point" => BoundsConfiguration.Center,
                "Right half" => BoundsConfiguration.FromAnchors(Anchor.Top, Anchor.BottomRight),
                _ => Fill
            };
            target.LayoutBounds = b.Extend(BoundsDirection.Right, automatic ? BoundsExtent.Auto : Px(extension))
                .Extend(BoundsDirection.Bottom, Px(bottom));
        }
        Apply();
        return Section("Anchors and extension",
            "The natural reference is 150 × 44 DIP. Select a reference region, then extend its right and bottom edges.",
            Stage(Row(target, Neighbor())).WithBounds(Auto.WithHeight(Px(154))), metrics,
            Choice(new[] { "Full rectangle", "Top edge", "Top-left point", "Center point", "Right half" }, 0,
                v => { anchor = v; Apply(); }),
            Slider("Right extension", extension, 12, 90, v => { extension = v; Apply(); }),
            Slider("Bottom extension", bottom, 12, 56, v => { bottom = v; Apply(); }),
            Switch("Use automatic right extension", automatic, v => { automatic = v; Apply(); }));
    }

    private static UIStack OverflowExperiment()
    {
        var target = Probe(out var metrics, "Overflowing child");
        double x = 90;
        void Apply() => target.LayoutBounds = Fill.WithSize(Px(160), Px(46)).Move(Anchor.Right, Px(x));
        Apply();
        var owner = Column(target).Native(n =>
        {
            n.Background = Brush(52, 62, 80);
            n.BorderBrush = Brush(164, 177, 194);
            n.BorderThickness = new Thickness(2);
            n.Padding = new Thickness(10);
            n.HorizontalAlignment = HorizontalAlignment.Left;
        });
        void Clip(bool hide) => owner.LayoutBounds = SizeOf(220, 72)
            .WithOverflow(hide ? BoundsOverflow.Hide : BoundsOverflow.Show);
        Clip(true);
        return Section("Owning bounds and overflow",
            "The outlined panel owns the clip. Toggle Hide to trim its displaced child at that boundary without changing layout.",
            Stage(owner).WithBounds(Auto.WithHeight(Px(130))), metrics,
            Slider("Child displacement", x, 0, 160, value => { x = value; Apply(); }),
            Switch("Hide overflow", true, Clip));
    }

    private static UIStack InterpolationExperiment()
    {
        var target = Probe(out var metrics);
        var from = Fill.WithSize(Px(110), Px(42));
        var to = Fill.WithSize(Px(220), Px(70)).Move(Anchor.BottomRight, Px(22))
            .Relinquish(BoundsDirection.Right, Px(60));
        double progress = 0;
        Func<double, double> easing = Easing.Linear;
        void Apply() => target.LayoutBounds = from.Lerp(to, progress / 100, easing);
        Apply();
        return Section("Interpolation and easing",
            "One declaration morphs between two complete configurations, including movement and relinquishment.",
            Stage(Row(target, Neighbor())).WithBounds(Auto.WithHeight(Px(156))), metrics,
            Slider("Progress", progress, 0, 100, v => { progress = v; Apply(); }, n => $"{n:0}%"),
            Choice(new[] { "Linear", "Ease in", "Ease out", "Smooth step" }, 0, choice =>
            {
                easing = choice switch
                {
                    "Ease in" => Easing.EaseIn,
                    "Ease out" => Easing.EaseOut,
                    "Smooth step" => Easing.SmoothStep,
                    _ => Easing.Linear
                };
                Apply();
            }));
    }

    private static UIStack NaturalExperiment()
    {
        var native = Probe(out var nativeMetrics, "Native natural");
        var defined = Probe(out var customMetrics, "Defined natural", new Size(180, 62));
        double release = 0;
        bool explicitSize = false;
        void Apply()
        {
            var baseline = explicitSize ? Fill.WithSize(Px(230), Px(76)) : Fill;
            // Both declarations are identical; their natural baselines are distinct.
            BoundsDeclaration declaration = !explicitSize && release == 0
                ? Auto
                : baseline.Relinquish(BoundsDirection.Right, Px(release));
            native.LayoutBounds = declaration;
            defined.LayoutBounds = declaration;
        }
        Apply();
        return Section("Custom natural bounds",
            "Two native buttons receive the same declaration. The second component overrides its natural reference through DefineBounds.",
            Stage(native, nativeMetrics, defined, customMetrics),
            Switch("Override both natural sizes with 230 × 76 DIP", explicitSize,
                v => { explicitSize = v; Apply(); }),
            Slider("Relinquish from both", release, 0, 60, v => { release = v; Apply(); }));
    }

    private static UIStack NativeControlsExperiment()
    {
        var text = new UI<TextBlock>().Native(n =>
        {
            n.Text = "A generic WinUI TextBlock with the same spatial declaration.";
            n.Foreground = Brush(223, 233, 249);
            n.TextWrapping = TextWrapping.Wrap;
            n.HorizontalAlignment = HorizontalAlignment.Left;
        });
        var rectangle = new UI<Microsoft.UI.Xaml.Shapes.Rectangle>().Native(n =>
        {
            n.Fill = Brush(66, 106, 184);
            n.RadiusX = 5;
            n.RadiusY = 5;
            n.HorizontalAlignment = HorizontalAlignment.Left;
        });
        var toggle = new UIToggle(false).Native(n =>
        {
            n.Header = "Native interaction";
            n.HorizontalAlignment = HorizontalAlignment.Left;
        });

        double width = 220, shift = 0;
        void Apply()
        {
            var bounds = Fill.WithSize(Px(width), Px(60))
                .Move(Anchor.Right, Px(shift))
                .Relinquish(BoundsDirection.Bottom, Px(8));
            text.LayoutBounds = bounds;
            rectangle.LayoutBounds = bounds;
            toggle.LayoutBounds = bounds;
        }
        Apply();
        return Section("One declaration, different native controls",
            "The same geometry applies to a generic TextBlock, a native shape, and an interactive ToggleSwitch.",
            Stage(text, rectangle, toggle).WithBounds(Auto.WithHeight(Px(235))),
            Slider("Shared width", width, 160, 280, v => { width = v; Apply(); }),
            Slider("Shared displacement", shift, 0, 40, v => { shift = v; Apply(); }));
    }
}
