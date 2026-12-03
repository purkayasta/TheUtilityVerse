# Enum conversion results

Historical .NET 11 measurements from 2026-12-02, before the current generator fixes
and assembly split. These are raw results, not release performance claims. The
required equivalent handwritten baseline has not been measured; relative improvement
conclusions are deferred. Zero or sub-nanosecond times can be below resolution.

[Benchmark setup and limitations](../README.md#results) · [Original CSV](benchmark-report.csv) · [Original JSON](benchmark-report.json)

| Scenario | Implementation | Mean | Error | Allocated |
| --- | --- | ---: | ---: | ---: |
| FormatDeclared | EnumVerseBenchmarks | 0.5533 ns | 0.0352 ns | 0 B |
| FormatDeclared | SystemEnumBenchmarks | 4.5548 ns | 0.0892 ns | 24 B |
| FormatFlags | EnumVerseBenchmarks | 6.5386 ns | 0.0775 ns | 48 B |
| FormatFlags | SystemEnumBenchmarks | 12.1073 ns | 0.0131 ns | 72 B |
| ParseExact | EnumVerseBenchmarks | 0.2906 ns | 0.0084 ns | 0 B |
| ParseExact | SystemEnumBenchmarks | 7.5333 ns | 0.0321 ns | 0 B |
| ParseFlags | EnumVerseBenchmarks | 26.2019 ns | 0.1759 ns | 152 B |
| ParseFlags | SystemEnumBenchmarks | 17.0005 ns | 0.2463 ns | 0 B |
| ParseFlagsIgnoreCase | EnumVerseBenchmarks | 27.0112 ns | 0.2632 ns | 152 B |
| ParseFlagsIgnoreCase | SystemEnumBenchmarks | 20.8658 ns | 0.4392 ns | 0 B |
| ParseIgnoreCase | EnumVerseBenchmarks | 0.8073 ns | 0.0016 ns | 0 B |
| ParseIgnoreCase | SystemEnumBenchmarks | 8.9871 ns | 0.0320 ns | 0 B |
| TryFormatDeclared | EnumVerseBenchmarks | 0.1102 ns | 0.0150 ns | 0 B |
| TryFormatDeclared | SystemEnumBenchmarks | 4.1125 ns | 0.0254 ns | 24 B |
| TryFormatFlags | EnumVerseBenchmarks | 5.2247 ns | 0.0847 ns | 48 B |
| TryFormatFlags | SystemEnumBenchmarks | 11.4492 ns | 0.0317 ns | 72 B |
| TryFormatUndefined | EnumVerseBenchmarks | 0.1174 ns | 0.0107 ns | 0 B |
| TryFormatUndefined | SystemEnumBenchmarks | 0.3760 ns | 0.0008 ns | 0 B |
| TryFormatUnknownFlags | EnumVerseBenchmarks | 0.6100 ns | 0.0090 ns | 0 B |
| TryFormatUnknownFlags | SystemEnumBenchmarks | 0.0000 ns | 0.0000 ns | 0 B |
| TryParseExact | EnumVerseBenchmarks | 0.3470 ns | 0.0100 ns | 0 B |
| TryParseExact | SystemEnumBenchmarks | 7.0231 ns | 0.0621 ns | 0 B |
| TryParseFlags | EnumVerseBenchmarks | 26.1010 ns | 0.0414 ns | 152 B |
| TryParseFlags | SystemEnumBenchmarks | 19.4318 ns | 0.2156 ns | 0 B |
| TryParseFlagsIgnoreCase | EnumVerseBenchmarks | 26.3932 ns | 0.0479 ns | 152 B |
| TryParseFlagsIgnoreCase | SystemEnumBenchmarks | 21.2064 ns | 0.4429 ns | 0 B |
| TryParseFlagsInvalid | EnumVerseBenchmarks | 25.7887 ns | 0.0864 ns | 152 B |
| TryParseFlagsInvalid | SystemEnumBenchmarks | 17.3293 ns | 0.2124 ns | 0 B |
| TryParseFlagsInvalidIgnoreCase | EnumVerseBenchmarks | 26.9366 ns | 0.1928 ns | 152 B |
| TryParseFlagsInvalidIgnoreCase | SystemEnumBenchmarks | 19.5549 ns | 0.1227 ns | 0 B |
| TryParseIgnoreCase | EnumVerseBenchmarks | 0.8040 ns | 0.0209 ns | 0 B |
| TryParseIgnoreCase | SystemEnumBenchmarks | 8.1420 ns | 0.0809 ns | 0 B |
| TryParseInvalid | EnumVerseBenchmarks | 0.7992 ns | 0.0190 ns | 0 B |
| TryParseInvalid | SystemEnumBenchmarks | 11.5928 ns | 0.0844 ns | 0 B |
| TryParseInvalidIgnoreCase | EnumVerseBenchmarks | 0.8005 ns | 0.0224 ns | 0 B |
| TryParseInvalidIgnoreCase | SystemEnumBenchmarks | 9.8902 ns | 0.1116 ns | 0 B |
