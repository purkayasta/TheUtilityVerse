# UtilityVerse.Enum instructions

Follow [repository instructions](../../../AGENTS.md). These rules also cover
`tests/UtilityVerse.Enum.UnitTest/` and `tests/UtilityVerse.Enum.Test/`.

- `../UtilityVerse.Enum.Generator/EnumGenerator.cs` owns attribute discovery,
  semantic validation, diagnostics, collisions, and incremental source equality.
  `EnumEmitter.cs` in that project owns emitted C#.
- Keep the runtime attribute assembly `UtilityVerse.Enum.dll` at netstandard2.0
  without Roslyn references. The nonpackable `UtilityVerse.Enum.Generator` project
  uses centrally managed Roslyn 4.11 and ships only under `analyzers/dotnet/cs`
  inside the Enum package. Never place generator types in the runtime DLL.
  Runtime conversions must not call Roslyn, reflection, generic conversions, or
  dictionaries, and must not box enum values.
- Nullable formatting overloads preserve null in `ToStr()` and return false with
  `string.Empty` in `TryToStr()`. Present values delegate to the non-nullable
  overloads. Normalize nullable property registrations to their underlying enum
  for discovery, duplicate detection, and collisions. Parsing keeps its existing
  non-nullable output signatures to avoid ambiguous `out var` calls.
- Keep switches for exact formatting/parsing and ordinal ignore-case matching.
  Preserve alias order, ambiguity checks, underlying bit width, and signed high bits.
  Declared formatting returns cached strings; unnamed flags strings may allocate.
- Diagnose parsing names hidden by public string instance methods callable with
  no arguments. Preserve obsolete enum members through typed numeric constants
  and literal names so generated code never introduces obsolete member references.
- Name generated classes `{AliasOrEnumName}EnumVerseExtensions` in the enum’s namespace;
  emit all members in one file per enum and keep collision checks aligned.
  Use C# 14 extension blocks when the consumer's language version permits them;
  otherwise emit equivalent ordinary methods. `ToList`, `ToValuesList`, and
  `ToNamesList` return cached read-only lists using private `Array.AsReadOnly`
  wrappers; callers must not receive mutable arrays or collections.
- Discover `[EnumVerse]` on enum declarations and nullable or non-nullable enum-valued
  properties, including enum types from referenced assemblies. Register each enum
  type once per consuming assembly; duplicate source registrations report UVE004
  and skip that enum. `Alias` on the registration controls both the generated class
  and parsing method prefixes;
  omit it to use the enum's simple name. Parsing methods use `To{AliasOrEnumName}`
  and `TryTo{AliasOrEnumName}`. Allow repeated parsing names across registrations; callers
  can qualify parsing calls with the generated class. Keep
  `[EnumVerseName]` restricted to enum members. Report metadata validation failures
  at the source registration, and check collisions in the merged compilation namespace.
- Keep public API, diagnostics, README, examples, and runtime tests aligned. Add
  new IDs to `AnalyzerReleases.Unshipped.md`; never rewrite shipped history.
  For an explicitly requested release, move unshipped entries under `Release <version>`
  in `AnalyzerReleases.Shipped.md`, matching the Enum package version, and leave an
  empty unshipped table for future changes. Build the generator to validate release
  tracking. The shipped table records the diagnostic contract, not successful NuGet
  publication. Never finalize an unrequested future release.
- Run focused generator tests, the sample, the root build workflow, and installed
  package/examples execution on .NET 8 and .NET 11. Compile installed consumers
  against .NET Standard 2.0, .NET Framework 4.6.1, and .NET 6 too; these are
  compatibility checks, not claims of execution on those older runtimes. Test incremental source reuse after
  unrelated edits and regeneration after member/configuration/collision changes.
  Package verification runs every C# block in Enum's `examples.md`, `README.md`,
  and `nuget.md` with C# 14. It also compile-checks the
  class-qualified fallback with C# 12. Keep each documented C# block a complete,
  independent program and state compiler requirements separately from runtimes.
- Do not claim performance improvements without throughput/allocation measurements
  against platform conversion and equivalent handwritten code.
