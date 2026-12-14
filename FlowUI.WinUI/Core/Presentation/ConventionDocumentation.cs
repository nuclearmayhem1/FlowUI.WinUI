using System;
using System.Text;

namespace FlowUI.WinUI.Core;

public static class ConventionDocumentation
{
    public static string Generate(Stylesheet stylesheet)
    {
        ArgumentNullException.ThrowIfNull(stylesheet);

        var documentation = new StringBuilder();

        documentation.AppendLine(
            $"# {stylesheet.GetType().Name}");

        documentation.AppendLine();

        documentation.AppendLine(
            $"Conventions enabled: {stylesheet.ConventionsEnabled}");

        documentation.AppendLine(
            $"Documented rules: {stylesheet.Conventions.Count}");

        foreach (var convention in stylesheet.Conventions)
        {
            documentation.AppendLine();

            documentation.AppendLine(
                $"## Rule {convention.Order}");

            documentation.AppendLine();

            documentation.AppendLine(
                $"- Native type: {convention.NativeType?.FullName ?? "None"}");

            if (convention.NativeTag != null)
                documentation.AppendLine($"- Native tag: {convention.NativeTag}");

            documentation.AppendLine(
                $"- Template: {convention.TemplateName ?? "Inline"}");

            documentation.AppendLine(
                $"- Applicability: {(convention.HasPredicate
                    ? "Conditional"
                    : "Unconditional")}");

            documentation.AppendLine();

            documentation.AppendLine(convention.Explanation);
        }

        return documentation.ToString();
    }
}