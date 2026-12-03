// ---------------------------------------------------------------
// Copyright (c) Pritom Purkayasta All rights reserved.
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using BenchmarkDotNet.Attributes;

namespace UtilityVerse.Enum.Benchmarks;

public class EnumVerseBenchmarks
{
    private OrderStatus status;
    private OrderStatus undefinedStatus;
    private string name = null!;
    private string ignoreCaseName = null!;
    private string invalidName = null!;
    private Access access;
    private Access unknownAccess;
    private string flagsName = null!;
    private string ignoreCaseFlagsName = null!;
    private string invalidFlagsName = null!;

    [GlobalSetup]
    public void Setup()
    {
        if (Environment.Version.Major != 11)
        {
            throw new InvalidOperationException("These benchmarks require .NET 11.");
        }

        status = OrderStatus.Processing;
        undefinedStatus = (OrderStatus)999;
        name = "Processing";
        ignoreCaseName = "pRoCeSsInG";
        invalidName = "Unknown";
        access = Access.Read | Access.Execute;
        unknownAccess = (Access)8;
        flagsName = "Read, Execute";
        ignoreCaseFlagsName = "rEaD, eXeCuTe";
        invalidFlagsName = "Read, Unknown";

        if (FormatDeclared() != "Processing" ||
            TryFormatDeclared() != (true, "Processing") ||
            TryFormatUndefined() != (false, string.Empty) ||
            ParseExact() != status ||
            ParseIgnoreCase() != status ||
            TryParseExact() != (true, status) ||
            TryParseIgnoreCase() != (true, status) ||
            TryParseInvalid() != (false, default(OrderStatus)) ||
            TryParseInvalidIgnoreCase() != (false, default(OrderStatus)))
        {
            throw new InvalidOperationException("Benchmark inputs must produce the expected conversion results.");
        }

        if (FormatFlags() != flagsName ||
            TryFormatFlags() != (true, flagsName) ||
            TryFormatUnknownFlags() != (false, string.Empty) ||
            ParseFlags() != access ||
            ParseFlagsIgnoreCase() != access ||
            TryParseFlags() != (true, access) ||
            TryParseFlagsIgnoreCase() != (true, access) ||
            TryParseFlagsInvalid() != (false, default(Access)) ||
            TryParseFlagsInvalidIgnoreCase() != (false, default(Access)))
        {
            throw new InvalidOperationException("Benchmark inputs must produce the expected conversion results.");
        }
    }

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(FormatDeclared))]
    public string FormatDeclared() => status.ToStr();

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(TryFormatDeclared))]
    public (bool Success, string Text) TryFormatDeclared()
    {
        var success = status.TryToStr(out var text);
        return (success, text);
    }

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(TryFormatUndefined))]
    public (bool Success, string Text) TryFormatUndefined()
    {
        var success = undefinedStatus.TryToStr(out var text);
        return (success, text);
    }

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(ParseExact))]
    public OrderStatus ParseExact() => name.ToOrderStatus();

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(ParseIgnoreCase))]
    public OrderStatus ParseIgnoreCase() => ignoreCaseName.ToOrderStatus(ignoreCase: true);

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(TryParseExact))]
    public (bool Success, OrderStatus Value) TryParseExact()
    {
        var success = name.TryToOrderStatus(out var value);
        return (success, value);
    }

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(TryParseIgnoreCase))]
    public (bool Success, OrderStatus Value) TryParseIgnoreCase()
    {
        var success = ignoreCaseName.TryToOrderStatus(out var value, ignoreCase: true);
        return (success, value);
    }

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(TryParseInvalid))]
    public (bool Success, OrderStatus Value) TryParseInvalid()
    {
        var success = invalidName.TryToOrderStatus(out var value);
        return (success, value);
    }

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(TryParseInvalidIgnoreCase))]
    public (bool Success, OrderStatus Value) TryParseInvalidIgnoreCase()
    {
        var success = invalidName.TryToOrderStatus(out var value, ignoreCase: true);
        return (success, value);
    }

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(FormatFlags))]
    public string FormatFlags() => access.ToStr();

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(TryFormatFlags))]
    public (bool Success, string Text) TryFormatFlags()
    {
        var success = access.TryToStr(out var text);
        return (success, text);
    }

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(TryFormatUnknownFlags))]
    public (bool Success, string Text) TryFormatUnknownFlags()
    {
        var success = unknownAccess.TryToStr(out var text);
        return (success, text);
    }

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(ParseFlags))]
    public Access ParseFlags() => flagsName.ToAccess();

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(ParseFlagsIgnoreCase))]
    public Access ParseFlagsIgnoreCase() => ignoreCaseFlagsName.ToAccess(ignoreCase: true);

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(TryParseFlags))]
    public (bool Success, Access Value) TryParseFlags()
    {
        var success = flagsName.TryToAccess(out var value);
        return (success, value);
    }

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(TryParseFlagsIgnoreCase))]
    public (bool Success, Access Value) TryParseFlagsIgnoreCase()
    {
        var success = ignoreCaseFlagsName.TryToAccess(out var value, ignoreCase: true);
        return (success, value);
    }

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(TryParseFlagsInvalid))]
    public (bool Success, Access Value) TryParseFlagsInvalid()
    {
        var success = invalidFlagsName.TryToAccess(out var value);
        return (success, value);
    }

    [Benchmark(Description = "EnumVerse")]
    [BenchmarkCategory(nameof(TryParseFlagsInvalidIgnoreCase))]
    public (bool Success, Access Value) TryParseFlagsInvalidIgnoreCase()
    {
        var success = invalidFlagsName.TryToAccess(out var value, ignoreCase: true);
        return (success, value);
    }
}
