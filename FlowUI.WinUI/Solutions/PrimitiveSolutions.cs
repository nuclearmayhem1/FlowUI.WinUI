using System;
using System.Globalization;
using FlowUI.WinUI.Core.Component.Solution;
using FlowUI.WinUI.Components;
using System.Numerics;
using FlowUI.WinUI.Core;

namespace FlowUI.WinUI.Solutions;

public static class PrimitiveSolutions
{
    public static SolutionDeclaration<bool, UIIndicator> Boolean { get; } =
        new(
            "Boolean",
            value => new UIIndicator(value));

    public static SolutionDeclaration<string, UIText> String { get; } =
        new(
            "String",
            value => new UIText(value));

    public static SolutionDeclaration<char, UIText> Char { get; } =
        new(
            "Char",
            value => new UIText(value.ToString()));

    public static SolutionDeclaration<byte, UIText> Byte { get; } =
        Numeric<byte>("Byte");

    public static SolutionDeclaration<sbyte, UIText> SByte { get; } =
        Numeric<sbyte>("SByte");

    public static SolutionDeclaration<short, UIText> Int16 { get; } =
        Numeric<short>("Int16");

    public static SolutionDeclaration<ushort, UIText> UInt16 { get; } =
        Numeric<ushort>("UInt16");

    public static SolutionDeclaration<int, UIText> Int32 { get; } =
        Numeric<int>("Int32");

    public static SolutionDeclaration<uint, UIText> UInt32 { get; } =
        Numeric<uint>("UInt32");

    public static SolutionDeclaration<long, UIText> Int64 { get; } =
        Numeric<long>("Int64");

    public static SolutionDeclaration<ulong, UIText> UInt64 { get; } =
        Numeric<ulong>("UInt64");

    public static SolutionDeclaration<nint, UIText> IntPtr { get; } =
        Numeric<nint>("IntPtr");

    public static SolutionDeclaration<nuint, UIText> UIntPtr { get; } =
        Numeric<nuint>("UIntPtr");

    public static SolutionDeclaration<float, UIText> Single { get; } =
        Numeric<float>("Single");

    public static SolutionDeclaration<double, UIText> Double { get; } =
        Numeric<double>("Double");

    public static SolutionDeclaration<decimal, UIText> Decimal { get; } =
        Numeric<decimal>("Decimal");

    public static SolutionDeclaration<Half, UIText> Half { get; } =
        Numeric<Half>("Half");

    public static SolutionDeclaration<Int128, UIText> Int128 { get; } =
        Numeric<Int128>("Int128");

    public static SolutionDeclaration<UInt128, UIText> UInt128 { get; } =
        Numeric<UInt128>("UInt128");

    public static SolutionDeclaration<BigInteger, UIText> BigInteger { get; } =
        Numeric<BigInteger>("BigInteger");

    public static SolutionDeclaration<UIText> Enum { get; } =
        new(
            "Enum",
            SolutionPattern.Singular<System.Enum>(),
            context => new UIText(context.Source!.ToString()!));

    public static SolutionDeclaration<DateTime, UIText> DateTime { get; } =
        Textual<DateTime>("DateTime");

    public static SolutionDeclaration<DateTimeOffset, UIText> DateTimeOffset { get; } =
        Textual<DateTimeOffset>("DateTimeOffset");

    public static SolutionDeclaration<DateOnly, UIText> DateOnly { get; } =
        Textual<DateOnly>("DateOnly");

    public static SolutionDeclaration<TimeOnly, UIText> TimeOnly { get; } =
        Textual<TimeOnly>("TimeOnly");

    public static SolutionDeclaration<TimeSpan, UIText> TimeSpan { get; } =
        Textual<TimeSpan>("TimeSpan");

    public static SolutionDeclaration<Guid, UIText> Guid { get; } =
        Textual<Guid>("Guid");

    private static SolutionDeclaration<T, UIText> Textual<T>(string name)
        where T : struct
        => new(
            name,
            value => new UIText(value.ToString()!));

    private static SolutionDeclaration<T, UIText> Numeric<T>(string name)
        where T : struct, IFormattable
        => new(
            name,
            value => new UIText(
                value.ToString("G", CultureInfo.CurrentCulture)));
}