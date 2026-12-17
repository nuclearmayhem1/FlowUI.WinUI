using System;
using System.Diagnostics;
using System.Linq;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Rendering;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.System;
using FlowElement = FlowUI.WinUI.Core.UIElement;
using NativeElement = Microsoft.UI.Xaml.UIElement;

namespace FlowUI.WinUI.Components;

public enum FoldoutAnimation { None, FlowOut, MoveOut, Materialize, Fade }

public class UIFoldout : Component<UIFoldout, Button>
{
    public UIProperty<string> Text { get; }
    public UIProperty<bool> IsOpen { get; }
    public UIProperty<FoldoutAnimation> Animation { get; }
    public UIProperty<TimeSpan> AnimationDuration { get; }
    public UIProperty<Func<double, double>> AnimationEasing { get; }
    public UIProperty<double> AnimationProgress { get; }
    public UIProperty<BoundsDirection> FoldoutDirection { get; }
    public UIProperty<bool> DismissOnOutsideClick { get; }
    public UIProperty<bool> DismissOnEscape { get; }
    public Action? OnClick { get; set; }

    private bool _running, _clockWrite, _connected, _resumeOnMount;
    private long _lastTick;
    private UILayer PanelLayer => Layers.Single(l => l.PresentationKey == "Foldout");

    public FlowElement Content { get => PanelLayer.Content; set => PanelLayer.Content = value; }
    public FlowElement? FoldoutAnchor { get => PanelLayer.Anchor; set => PanelLayer.Anchor = value; }
    public BoundsDeclaration FoldoutBounds { get => PanelLayer.LayoutBounds; set => PanelLayer.LayoutBounds = value; }

    public UIFoldout(string text = "", FlowElement? content = null,
        bool isOpen = false, string? name = null) : this(text, isOpen, name)
    {
        Layers.Add(new UILayer(content ?? new UIStack())
        {
            PresentationKey = "Foldout", Presentation = static (owner, size) => ((UIFoldout)owner).Present(size), Anchor = this, IsVisible = isOpen,
            LayoutBounds = BoundsConfiguration.BottomEdge.Extend(BoundsDirection.Bottom, BoundsExtent.Auto)
        });
    }

    // CloneCore copies the layer collection and remaps its anchors itself.
    private UIFoldout(string text, bool isOpen, string? name) : base(name)
    {
        Text = Property(nameof(Text), text);
        IsOpen = Property(nameof(IsOpen), isOpen, onChanged: _ => Start());
        Animation = Property(nameof(Animation), FoldoutAnimation.FlowOut,
            validate: v => Enum.IsDefined(v));
        AnimationDuration = Property(nameof(AnimationDuration), TimeSpan.FromMilliseconds(200),
            validate: v => v >= TimeSpan.Zero);
        AnimationEasing = Property<Func<double, double>>(nameof(AnimationEasing), Easing.Linear,
            validate: v => v != null);
        AnimationProgress = Property(nameof(AnimationProgress), isOpen ? 1d : 0d,
            validate: double.IsFinite, coerce: v => Math.Clamp(v, 0, 1), onChanged: ProgressChanged);
        FoldoutDirection = Property(nameof(FoldoutDirection), BoundsDirection.Bottom,
            validate: v => v != BoundsDirection.None && (v & ~BoundsDirection.All) == 0);
        DismissOnOutsideClick = Property(nameof(DismissOnOutsideClick), true);
        DismissOnEscape = Property(nameof(DismissOnEscape), true);
    }

    private void ProgressChanged(double value)
    {
        if (!_clockWrite) _running = false;
        if (Layers.Any(l => l.PresentationKey == "Foldout")) PanelLayer.IsVisible = value > 0;
    }

    private void SetProgress(double value)
    {
        _clockWrite = true;
        try { AnimationProgress.Value = value; }
        finally { _clockWrite = false; }
    }

    public void Open()
    {
        if (IsOpen.Value) Start();
        else IsOpen.Value = true;
    }

    public void Close()
    {
        if (!IsOpen.Value) Start();
        else IsOpen.Value = false;
    }

    private void Start()
    {
        _lastTick = Stopwatch.GetTimestamp();
        _running = _connected && Animation.Value != FoldoutAnimation.None && AnimationDuration.Value > TimeSpan.Zero;
        if (!_running) SetProgress(IsOpen.Value ? 1 : 0);
    }

    private void Tick()
    {
        if (!_running) return;
        var now = Stopwatch.GetTimestamp();
        var elapsed = Stopwatch.GetElapsedTime(_lastTick, now);
        _lastTick = now;
        var duration = AnimationDuration.Value.TotalSeconds;
        var target = IsOpen.Value ? 1d : 0d;
        var p = AnimationProgress.Value;
        var step = duration <= 0 || Animation.Value == FoldoutAnimation.None ? 1 : elapsed.TotalSeconds / duration;
        SetProgress(target == 1 ? Math.Min(1, p + step) : Math.Max(0, p - step));
        if (AnimationProgress.Value == target) _running = false;
    }

    protected override void Configure(ComponentContext<Button> context)
        => context.Bind(Text, (native, value) => native.Content = value);

    protected override void Connect(ComponentContext<Button> context)
    {
        var button = context.Native;
        NativeElement? inputRoot = null;
        bool active = true;
        bool Contains(object? source)
        {
            var host = Window?.CurrentLayerHost;
            for (var current = source as DependencyObject; current != null; current = VisualTreeHelper.GetParent(current))
                if (ReferenceEquals(current, button) || host?.IsInsideLayer(current, PanelLayer) == true) return true;
            return false;
        }
        PointerEventHandler pointer = (_, e) =>
        {
            if (IsOpen.Value && DismissOnOutsideClick.Value && !Contains(e.OriginalSource)) IsOpen.Value = false;
        };
        KeyEventHandler key = (_, e) =>
        {
            if (IsOpen.Value && DismissOnEscape.Value && e.Key == VirtualKey.Escape)
            { IsOpen.Value = false; e.Handled = true; }
        };
        RoutedEventHandler lost = (_, _) =>
        {
            button.DispatcherQueue.TryEnqueue(() =>
            {
                if (active && IsOpen.Value && DismissOnOutsideClick.Value && button.XamlRoot is { } root &&
                    !Contains(FocusManager.GetFocusedElement(root))) IsOpen.Value = false;
            });
        };
        void DetachInput()
        {
            if (inputRoot == null) return;
            inputRoot.RemoveHandler(NativeElement.PointerPressedEvent, pointer);
            inputRoot.RemoveHandler(NativeElement.KeyDownEvent, key);
            inputRoot.LostFocus -= lost;
            inputRoot = null;
        }
        void AttachInput()
        {
            var root = button.XamlRoot?.Content;
            if (ReferenceEquals(root, inputRoot)) return;
            DetachInput();
            inputRoot = root;
            inputRoot?.AddHandler(NativeElement.PointerPressedEvent, pointer, true);
            inputRoot?.AddHandler(NativeElement.KeyDownEvent, key, true);
            if (inputRoot != null) inputRoot.LostFocus += lost;
        }
        RoutedEventHandler click = (_, _) => { IsOpen.Value = !IsOpen.Value; OnClick?.Invoke(); };
        void Frame(object? sender, object args) { AttachInput(); Tick(); }
        _connected = true;
        if (_resumeOnMount) { _resumeOnMount = false; Start(); }
        context.Subscribe(() => button.Click += click, () => button.Click -= click);
        context.Subscribe(() => CompositionTarget.Rendering += Frame, () => CompositionTarget.Rendering -= Frame);
        context.OnCleanup(() => { active = false; _connected = false; _resumeOnMount = _running; _running = false; DetachInput(); });
    }

    private LayerPresentation Present(Windows.Foundation.Size size)
    {
        var p = AnimationProgress.Value;
        var eased = p == 0 || p == 1 ? p : AnimationEasing.Value(p);
        p = Math.Clamp(double.IsFinite(eased) ? eased : p, 0, 1);
        var animation = Animation.Value;
        var direction = FoldoutDirection.Value;
        double w = size.Width, h = size.Height;
        double x = 0, y = 0, cw = w, ch = h, dx = 0, dy = 0;
        bool left = (direction & BoundsDirection.Left) != 0;
        bool right = (direction & BoundsDirection.Right) != 0;
        bool top = (direction & BoundsDirection.Top) != 0;
        bool bottom = (direction & BoundsDirection.Bottom) != 0;
        bool reveal = animation is FoldoutAnimation.FlowOut or FoldoutAnimation.MoveOut;
        if (reveal)
        {
            if (left || right) { cw = w*p; x = left ? right ? (w-cw)/2 : w-cw : 0; }
            if (top || bottom) { ch = h*p; y = top ? bottom ? (h-ch)/2 : h-ch : 0; }
            if (animation == FoldoutAnimation.MoveOut)
            {
                dx = left == right ? 0 : left ? w-cw : cw-w;
                dy = top == bottom ? 0 : top ? h-ch : ch-h;
            }
        }
        return new LayerPresentation(reveal && p < 1 ? new Windows.Foundation.Rect(x,y,cw,ch) : null,
            dx, dy, animation == FoldoutAnimation.Materialize ? p : 1,
            animation == FoldoutAnimation.Fade ? p : 1, p > 0);
    }

    protected override FlowElement CreateClone()
        => new UIFoldout(Text.Value, IsOpen.Value, null)
        {
            Animation = { Value = Animation.Value },
            AnimationDuration = { Value = AnimationDuration.Value },
            AnimationEasing = { Value = AnimationEasing.Value },
            AnimationProgress = { Value = AnimationProgress.Value },
            FoldoutDirection = { Value = FoldoutDirection.Value },
            DismissOnOutsideClick = { Value = DismissOnOutsideClick.Value },
            DismissOnEscape = { Value = DismissOnEscape.Value },
            OnClick = OnClick
        };
}
