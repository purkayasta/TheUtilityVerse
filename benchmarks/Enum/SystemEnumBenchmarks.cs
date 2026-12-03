// ---------------------------------------------------------------
// Copyright (c) Pritom Purkayasta All rights reserved.
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using BenchmarkDotNet.Attributes;

namespace UtilityVerse.Enum.Benchmarks;

public class SystemEnumBenchmarks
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

    [Benchmark(Description = "ToString()", Baseline = true)]
    [BenchmarkCategory(nameof(FormatDeclared))]
    public string FormatDeclared() => status.ToString();

    [Benchmark(Description = "IsDefined() + ToString()", Baseline = true)]
    [BenchmarkCategory(nameof(TryFormatDeclared))]
    public (bool Success, string Text) TryFormatDeclared() => TryFormatStatus(status);

    [Benchmark(Description = "IsDefined() + ToString()", Baseline = true)]
    [BenchmarkCategory(nameof(TryFormatUndefined))]
    public (bool Success, string Text) TryFormatUndefined() => TryFormatStatus(undefinedStatus);

    [Benchmark(Description = "Enum.Parse()", Baseline = true)]
    [BenchmarkCategory(nameof(ParseExact))]
    public OrderStatus ParseExact() => global::System.Enum.Parse<OrderStatus>(name);

    [Benchmark(Description = "Enum.Parse()", Baseline = true)]
    [BenchmarkCategory(nameof(ParseIgnoreCase))]
    public OrderStatus ParseIgnoreCase() => global::System.Enum.Parse<OrderStatus>(ignoreCaseName, ignoreCase: true);

    [Benchmark(Description = "Enum.TryParse()", Baseline = true)]
    [BenchmarkCategory(nameof(TryParseExact))]
    public (bool Success, OrderStatus Value) TryParseExact()
    {
        var success = global::System.Enum.TryParse<OrderStatus>(name, out var value);
        return (success, value);
    }

    [Benchmark(Description = "Enum.TryParse()", Baseline = true)]
    [BenchmarkCategory(nameof(TryParseIgnoreCase))]
    public (bool Success, OrderStatus Value) TryParseIgnoreCase()
    {
        var success = global::System.Enum.TryParse<OrderStatus>(ignoreCaseName, ignoreCase: true, out var value);
        return (success, value);
    }

    [Benchmark(Description = "Enum.TryParse()", Baseline = true)]
    [BenchmarkCategory(nameof(TryParseInvalid))]
    public (bool Success, OrderStatus Value) TryParseInvalid()
    {
        var success = global::System.Enum.TryParse<OrderStatus>(invalidName, out var value);
        return (success, value);
    }

    [Benchmark(Description = "Enum.TryParse()", Baseline = true)]
    [BenchmarkCategory(nameof(TryParseInvalidIgnoreCase))]
    public (bool Success, OrderStatus Value) TryParseInvalidIgnoreCase()
    {
        var success = global::System.Enum.TryParse<OrderStatus>(invalidName, ignoreCase: true, out var value);
        return (success, value);
    }

    [Benchmark(Description = "ToString()", Baseline = true)]
    [BenchmarkCategory(nameof(FormatFlags))]
    public string FormatFlags() => access.ToString();

    [Benchmark(Description = "Flag validation + ToString()", Baseline = true)]
    [BenchmarkCategory(nameof(TryFormatFlags))]
    public (bool Success, string Text) TryFormatFlags() => TryFormatAccess(access);

    [Benchmark(Description = "Flag validation + ToString()", Baseline = true)]
    [BenchmarkCategory(nameof(TryFormatUnknownFlags))]
    public (bool Success, string Text) TryFormatUnknownFlags() => TryFormatAccess(unknownAccess);

    [Benchmark(Description = "Enum.Parse()", Baseline = true)]
    [BenchmarkCategory(nameof(ParseFlags))]
    public Access ParseFlags() => global::System.Enum.Parse<Access>(flagsName);

    [Benchmark(Description = "Enum.Parse()", Baseline = true)]
    [BenchmarkCategory(nameof(ParseFlagsIgnoreCase))]
    public Access ParseFlagsIgnoreCase() => global::System.Enum.Parse<Access>(ignoreCaseFlagsName, ignoreCase: true);

    [Benchmark(Description = "Enum.TryParse()", Baseline = true)]
    [BenchmarkCategory(nameof(TryParseFlags))]
    public (bool Success, Access Value) TryParseFlags()
    {
        var success = global::System.Enum.TryParse<Access>(flagsName, out var value);
        return (success, value);
    }

    [Benchmark(Description = "Enum.TryParse()", Baseline = true)]
    [BenchmarkCategory(nameof(TryParseFlagsIgnoreCase))]
    public (bool Success, Access Value) TryParseFlagsIgnoreCase()
    {
        var success = global::System.Enum.TryParse<Access>(ignoreCaseFlagsName, ignoreCase: true, out var value);
        return (success, value);
    }

    [Benchmark(Description = "Enum.TryParse()", Baseline = true)]
    [BenchmarkCategory(nameof(TryParseFlagsInvalid))]
    public (bool Success, Access Value) TryParseFlagsInvalid()
    {
        var success = global::System.Enum.TryParse<Access>(invalidFlagsName, out var value);
        return (success, value);
    }

    [Benchmark(Description = "Enum.TryParse()", Baseline = true)]
    [BenchmarkCategory(nameof(TryParseFlagsInvalidIgnoreCase))]
    public (bool Success, Access Value) TryParseFlagsInvalidIgnoreCase()
    {
        var success = global::System.Enum.TryParse<Access>(invalidFlagsName, ignoreCase: true, out var value);
        return (success, value);
    }

    private static (bool Success, string Text) TryFormatStatus(OrderStatus value)
    {
        if (!global::System.Enum.IsDefined(value))
        {
            return (false, string.Empty);
        }

        return (true, value.ToString());
    }

    private static (bool Success, string Text) TryFormatAccess(Access value)
    {
        // None and every individual bit are declared, so this mask validates all supported combinations.
        var knownBits = Access.Read | Access.Write | Access.Execute;
        if ((value & ~knownBits) != 0)
        {
            return (false, string.Empty);
        }

        return (true, value.ToString());
    }
}
