# UtilityVerse.Enum benchmarks

📊 **Historical conversion timing and allocation measurements.**

Compares generated enum conversions with the standard .NET runtime APIs on
**.NET 11 only**, using BenchmarkDotNet 0.15.8 and its memory diagnoser.

[EnumVerseBenchmarks](EnumVerseBenchmarks.cs) calls the generated
`ToStr` / `TryToStr`, `ToOrderStatus` / `TryToOrderStatus`, and
`ToAccess` / `TryToAccess` methods.
[SystemEnumBenchmarks](SystemEnumBenchmarks.cs) calls `Enum.ToString`,
`Enum.Parse<T>`, and `Enum.TryParse<T>`. Runtime methods are the baselines;
parsing uses the generic typed APIs.

[📊 Results](#results) · [⚖️ Coverage and fairness](#coverage-and-fairness) · [▶️ Run it](#run)

## Results

Recorded on **2026-12-02**, using the local UtilityVerse.Enum `0.1.0` source project.
All **36 cases completed**, in **15 minutes 26 seconds**. The tables use only this
expanded run with the renamed classes; earlier trial runs are excluded.

| Environment | Value |
| --- | --- |
| Runtime | .NET 11.0.0, Arm64 RyuJIT, armv8.0-a |
| SDK | 11.0.100 |
| BenchmarkDotNet | 0.15.8 |
| Machine | Apple M4 Pro, 12 cores |
| OS | macOS 27.2.1 (26B131), Darwin 27.2.0 |
| GC | Concurrent Workstation |
| Measurement | Default adaptive job, one launch per case; 12–37 measured iterations after filtering |

These are historical timing and allocation measurements, not a release performance
claim. The suite does not yet contain the equivalent handwritten baseline required
by the repository. Speed ratios, percentage improvements, and comparative conclusions
are deferred until that baseline is implemented and measured in the same run.
The artifacts predate the current generator fixes and assembly split; they are not
measurements of the revised package.

### Raw measurements

Mean and error are nanoseconds per call; error is the reported 99.9% confidence
interval half-width. Allocated is managed bytes per call after initialization.
Sub-nanosecond timings and values near the measurement floor need special care.
The runtime unknown-flags validator was below the overhead floor; its reported
zero does not establish zero cost.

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

This was one run on one interactive machine, using small enums and fixed literal
strings. Results do not establish behavior on other runtimes, larger enums, newly
allocated text, startup, or concurrent workloads. High process priority could not
be enabled, normal OS scheduling applied, and outliers were filtered by the tool.

### Benchmark reports

- [Raw Markdown measurements](results/benchmark-report.md).
- [Original CSV output](results/benchmark-report.csv).
- [Original JSON measurements](results/benchmark-report.json).

CSV and JSON retain BenchmarkDotNet's original instrument-generated statistics,
including ratios, for reproducibility. They do not supply the missing handwritten
baseline and are not a claim of improvement by the current release.

## Coverage and fairness

There are **36 cases: 18 matching scenarios for each implementation**.
Every generated conversion API is exercised, with both case modes where applicable.

| Generated API | Standard runtime comparison | Scenarios |
| --- | --- | --- |
| `status.ToStr()` | `status.ToString()` | Declared enum value and unnamed flags combination |
| `status.TryToStr(out text)` | Validation followed by `ToString()` | Valid and undefined ordinary values; valid and unknown flags |
| `text.ToOrderStatus()` | `Enum.Parse<OrderStatus>()` | Exact and ignore-case matches |
| `text.TryToOrderStatus(out value)` | `Enum.TryParse<OrderStatus>()` | Success and failure, with both case modes |
| `text.ToAccess()` | `Enum.Parse<Access>()` | Flags combination, with both case modes |
| `text.TryToAccess(out value)` | `Enum.TryParse<Access>()` | Flags success and failure, with both case modes |

.NET has no direct bool/out-string equivalent of `TryToStr`. Its ordinary-value
baseline uses `Enum.IsDefined` before `ToString`; its flags baseline checks the
known-bit mask before `ToString`. The mask is valid for this enum because zero and
every supported individual bit are declared. Both wrappers return false and an
empty string on unsupported input, matching EnumVerse. They are labelled as
wrappers in the reports rather than presented as a single built-in API.

| Input | Value |
| --- | --- |
| Valid ordinary value/name | `OrderStatus.Processing` / `"Processing"` |
| Ignore-case ordinary name | `"pRoCeSsInG"` |
| Undefined ordinary value/name | `(OrderStatus)999` / `"Unknown"` |
| Valid flags value/name | `Access.Read` combined with `Access.Execute` / `"Read, Execute"` |
| Ignore-case flags name | `"rEaD, eXeCuTe"` |
| Unknown flags value/name | `(Access)8` / `"Read, Unknown"` |

Both classes use the same enums and field inputs. Setup validates every result
and checks that the process is actually running .NET 11 before measurement.
Methods return their results to prevent dead-code elimination. Try methods return
both the success flag and output value as a value tuple, so neither output is lost.
Input construction and validation happen outside the timed operations; there are
no manual timing loops. Timing covers warmed conversions, not generator execution,
compilation, startup, or initial metadata/list allocation.

Each operation is synchronous and runs on one thread. Cases run separately to
avoid competing for cores and caches. Idle cores are expected: this measures
individual-call cost, not aggregate throughput from concurrent callers.

The suite uses fixed literal strings and small int-backed enums, not a mixed-input
workload. Parsing timings can benefit from interned string identity in the generated
switches; newly allocated text needs a separate comparison.

These inputs have matching results in both implementations. They do not cover all
semantic differences: EnumVerse rejects numeric fallback, does not trim ordinary
enum names, supports custom names, and detects ambiguous ignore-case matches.
The runtime APIs have different behavior for some of those inputs. Custom names,
aliases, very large enums, and exception construction/catching are outside this
suite. Invalid-input costs are measured through the try methods.

## Run

Use the repository's .NET 11 SDK and run from the repository root:

```sh
dotnet run --project benchmarks/Enum/UtilityVerse.Enum.Benchmarks.csproj -c Release -- --filter '*' --job Dry --noOverwrite --artifacts benchmarks/Enum/BenchmarkDotNet.Artifacts/dry
dotnet run --project benchmarks/Enum/UtilityVerse.Enum.Benchmarks.csproj -c Release -- --filter '*' --noOverwrite --exporters json --artifacts benchmarks/Enum/BenchmarkDotNet.Artifacts/full
```

The first command validates execution; its timings are not performance results.
The second uses BenchmarkDotNet's default adaptive measurement settings. Allow
several minutes for all 36 cases. Use `--filter '*.FormatDeclared'` to run one pair.
Do not run builds, tests, or other CPU-heavy tasks during measurement.

The project targets `net11.0` and is not packed or published. This benchmark target
does not change UtilityVerse.Enum's .NET Standard 2.0 compatibility contract.

BenchmarkDotNet 0.15.8 does not recognize .NET 11 in its normal SDK-version checks.
[Program.cs](Program.cs) reuses its standard project generator, CLI builder, and
child-process executor with an explicit `net11.0` target and serial builds. Timing,
warmup, overhead correction, allocation measurement, and process isolation still
come from BenchmarkDotNet. Serial builds affect compilation only, outside the
reported timings. Replace this workaround when the package supports .NET
11 directly. See the [toolchain documentation](https://benchmarkdotnet.org/articles/configs/toolchains.html)
and the [0.15.8 SDK validator](https://github.com/dotnet/BenchmarkDotNet/blob/v0.15.8/src/BenchmarkDotNet/Validators/DotNetSdkValidator.cs).

If the editor underlines generated methods after a clean Release build, run:

```sh
dotnet build benchmarks/Enum/UtilityVerse.Enum.Benchmarks.csproj -c Debug
```

The editor's design-time configuration expects the generator's Debug DLL. The
repository Release cleanup removes that DLL; building Debug restores it.

Generated logs and reports stay in the gitignored `BenchmarkDotNet.Artifacts/`
folder. The recorded results above are copied into this project for review.
