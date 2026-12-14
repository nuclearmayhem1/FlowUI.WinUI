using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core;
using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

public static class TreeViewPlayground
{
    private static bool _failNextLoad = true;

    private sealed class AbominationStylesheet : Stylesheet
    {
        public AbominationStylesheet()
        {
            NativeTagRule<FontIcon>("FolderClosed", icon =>
            {
                icon.Glyph = "\uE734";
                icon.FontSize = 42;
                icon.Foreground = new SolidColorBrush(Colors.DeepPink);
                icon.RenderTransform = new RotateTransform { Angle = -25 };
            }, "Closed folders are represented by violently pink, oversized, tilted icons to communicate the structural instability of the entire application.");

            NativeTagRule<FontIcon>("FolderOpen", icon =>
            {
                icon.Glyph = "\uE783";
                icon.FontSize = 56;
                icon.Foreground = new SolidColorBrush(Colors.Lime);
                icon.RenderTransform = new RotateTransform { Angle = 35 };
            }, "Opening a folder rewards the user with an even larger radioactive green icon, aggressively punishing curiosity.");

            NativeTagRule<FontIcon>("File", icon =>
            {
                icon.Glyph = "\uE74D";
                icon.FontSize = 32;
                icon.Foreground = new SolidColorBrush(Colors.OrangeRed);
                icon.RenderTransform = new RotateTransform { Angle = 180 };
            }, "Files are represented by upside-down orange garbage cans, accurately reflecting the visual quality of this stylesheet.");

            NativeTagRule<TextBlock>("ItemName", text =>
            {
                text.FontFamily = new FontFamily("Comic Sans MS");
                text.FontSize = 28;
                text.FontWeight = Microsoft.UI.Text.FontWeights.ExtraBold;
                text.FontStyle = Windows.UI.Text.FontStyle.Italic;
                text.Foreground = new SolidColorBrush(Colors.Magenta);
                text.CharacterSpacing = 200;
                text.TextDecorations = Windows.UI.Text.TextDecorations.Underline;
            }, "All item names use oversized, magenta, bold, italic, underlined Comic Sans with excessive character spacing to systematically dismantle readability and professional credibility.");

            NativeTagRule<Button>("LoadMore", button =>
            {
                button.Content = "G I V E   M E   M O R E";
                button.Background = new SolidColorBrush(Colors.Yellow);
                button.Foreground = new SolidColorBrush(Colors.Blue);
                button.BorderBrush = new SolidColorBrush(Colors.Red);
                button.BorderThickness = new Thickness(6);
                button.CornerRadius = new CornerRadius(25, 0, 25, 0);
                button.FontFamily = new FontFamily("Comic Sans MS");
                button.FontSize = 24;
                button.Padding = new Thickness(20);
            }, "Pagination is presented as a disproportionately large yellow warning sign with aggressive red borders, demanding additional suffering from the user.");

            NativeTagRule<ProgressBar>("Loading", progress =>
            {
                progress.Foreground = new SolidColorBrush(Colors.Lime);
                progress.Background = new SolidColorBrush(Colors.DeepPink);
                progress.Height = 24;
                progress.RenderTransform = new SkewTransform { AngleX = 25 };
            }, "Loading progress is communicated through a diagonally distorted radioactive green bar against a violently pink background, ensuring that even waiting is an unpleasant experience.");

            NativeTagRule<Border>("Error", error =>
            {
                error.Background = new SolidColorBrush(Colors.Lime);
                error.BorderBrush = new SolidColorBrush(Colors.Magenta);
                error.BorderThickness = new Thickness(8);
                error.CornerRadius = new CornerRadius(30, 0, 30, 0);
                error.Padding = new Thickness(16);

                if (error.Child is Grid content)
                {
                    foreach (var child in content.Children)
                    {
                        if (child is FontIcon icon)
                        {
                            icon.Glyph = "\uE76E";
                            icon.FontSize = 48;
                            icon.Foreground = new SolidColorBrush(Colors.Blue);
                        }

                        if (child is TextBlock text)
                        {
                            text.FontFamily = new FontFamily("Comic Sans MS");
                            text.FontSize = 26;
                            text.Foreground = new SolidColorBrush(Colors.Red);
                            text.FontWeight = Microsoft.UI.Text.FontWeights.Black;
                        }
                    }
                }
            }, "Errors are celebrated with a radioactive green background, enormous magenta borders, asymmetric corners and oversized Comic Sans, making operational failure visually indistinguishable from a catastrophic design failure.");

            NativeTagRule<Button>("Retry", button =>
            {
                button.Content = "DO IT AGAIN!!!";
                button.Background = new SolidColorBrush(Colors.Purple);
                button.Foreground = new SolidColorBrush(Colors.Yellow);
                button.BorderBrush = new SolidColorBrush(Colors.Cyan);
                button.BorderThickness = new Thickness(5);
                button.CornerRadius = new CornerRadius(0);
                button.FontFamily = new FontFamily("Comic Sans MS");
                button.FontSize = 24;
                button.Padding = new Thickness(16);
            }, "The retry button combines purple, yellow and cyan with excessive typography and aggressive wording to discourage recovery while technically permitting it.");
        }
    }

    private static readonly string[] Database =
    {
        "Client A/", "Client B/",
        "Client A/Machine 1/", "Client A/Machine 2/", "Client B/Machine 3/",
        "Client A/Machine 1/Scan 01.zip", "Client A/Machine 1/Scan 02.zip", "Client A/Machine 1/Scan 03.zip",
        "Client A/Machine 2/Scan 01.zip", "Client A/Machine 2/Scan 02.zip", "Client A/Machine 2/Scan 03.zip",
        "Client B/Machine 3/Scan 01.zip", "Client B/Machine 3/Scan 02.zip", "Client B/Machine 3/Scan 03.zip", "Client B/Machine 3/Scan 04.zip"
    };

    public static UIStack Create()
    {
        var status = new UIText("Selected: none");
        var activity = new UIText("Waiting for initialization");
        var tree = new UITreeView
        {
            OnInitialize = context => Load(context, 0),
            OnFolderOpenedFirst = context => Load(context, 0),
            OnLoadMore = (context, token) => Load(context, (int)token!),
            OnFolderOpened = context => { activity.Text.Value = "Opened: " + context.Path; return Task.CompletedTask; },
            OnFolderClosed = context => { activity.Text.Value = "Closed: " + context.Path; return Task.CompletedTask; },
            OnSelectionChanged = context => { status.Text.Value = "Selected: " + (context.Node == null ? "none" : context.Path); return Task.CompletedTask; },
            Indentation = 80,
            GuideMode = TreeGuideMode.Branches,
            GuideStyle = new()
            {
                Brush = new SolidColorBrush(Colors.Red),
                Thickness = 8,
                StrokeDashArray = new DoubleCollection { 1, 1 },
                Opacity = 1
            }
        };
        var root = new UIStack().Stylesheet(new AbominationStylesheet());
        root.Add(status);
        root.Add(activity);
        root.Add(tree);
        return root;
    }

    private static async Task<TreeLoadResult> Load(TreeOperationContext context, int offset)
    {
        for (int i = 0; i <= 100; i += 5)
        {
            context.Progress.Report(i);
            await Task.Delay(150, context.CancellationToken);
        }
        var prefix = context.Path.TrimEnd('/');
        if (prefix.Length > 0) prefix += "/";
        var entries = Database.Where(path => path.StartsWith(prefix, StringComparison.Ordinal))
            .Select(path => path.Substring(prefix.Length))
            .Where(path => path.Length > 0 && !path.TrimEnd('/').Contains('/'))
            .ToArray();
        const int pageSize = 2;
        if (_failNextLoad && context.Path == "Client A/Machine 1" && offset > 0)
        {
            _failNextLoad = false;
            throw new Exception("Simulated continuation failure.");
        }
        foreach (var entry in entries.Skip(offset).Take(pageSize))
        {
            if (entry.EndsWith("/", StringComparison.Ordinal)) context.AddFolder(entry.TrimEnd('/'));
            else context.AddFile(entry);
        }
        var next = offset + pageSize;
        return next >= entries.Length ? new TreeLoadResult(true) : new TreeLoadResult(false, next);
    }
}
