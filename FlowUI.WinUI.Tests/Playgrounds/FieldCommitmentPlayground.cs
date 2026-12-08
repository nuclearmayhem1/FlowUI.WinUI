using System;
using FlowUI.WinUI.Core;
using FlowUI.WinUI.Components;
using FlowUI.WinUI.Core.Component;
using Microsoft.UI.Xaml;
using static FlowUI.WinUI.Core.Component.ExpressionExtensions;

public static class FieldCommitmentPlayground
{
    public static UIStack Create()
        => new UIStack
        {

        new UIText("Field Commitment Playground")
            .Native(n => n.FontSize = 28),

        Section("NumberBox",
            Probe("Default commitment", ~L(50)),
            Probe("Alternate commitment", !~L(50))),

        Section("TextBox",
            Probe("Default commitment", ~L("Hello")),
            Probe("Alternate commitment", !~L("Hello"))),

        Section("Slider",
            Probe("Default commitment", 0 <= ~L(50) <= 100),
            Probe("Alternate commitment", 0 <= !~L(50) <= 100)),

        Section("Single — float",
            Probe("Default commitment", 0f <= ~L(0.5f) <= 1f),
            Probe("Alternate commitment", 0f <= !~L(0.5f) <= 1f)),

        Section("Half",
            Probe("Default commitment",
                (Half)0 <= ~L((Half)0.5) <= (Half)1),
            Probe("Alternate commitment",
                (Half)0 <= !~L((Half)0.5) <= (Half)1))

        }.Native(n =>
        {
            n.Padding = new Thickness(24);
            n.Spacing = 24;
        });

    private static UIStack Section(
        string title,
        UIStack defaultCommitment,
        UIStack alternateCommitment)
        => new UIStack
        {
            new UIText(title).Native(n => n.FontSize = 20),

            new UIStack(UIOrientation.Horizontal)
            {
                defaultCommitment,
                alternateCommitment
            }.Native(n => n.Spacing = 24)
        }.Native(n => n.Spacing = 12);

    private static UIStack Probe<T>(
        string title,
        LiftedExpression<T> expression)
    {
        var stack = new UIStack
        {
            new UIText(title)
        }.Native(n =>
        {
            n.Width = 280;
            n.Spacing = 8;
        });

        var field = (UIField)stack.Add(expression)!;

        var value = new UIText($"Value: {field.Value}");
        var counter = new UIText("Edits: 0");

        int edits = 0;

        field.OnEdited = _ =>
        {
            value.Text.Value = $"Value: {field.Value}";
            counter.Text.Value = $"Edits: {++edits}";
        };

        stack.Add(value);
        stack.Add(counter);

        return stack;
    }
}