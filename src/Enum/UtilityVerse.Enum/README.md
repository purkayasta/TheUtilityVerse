# 🧭 EnumVerse · UtilityVerse.Enum

![EnumVerse icon](https://raw.githubusercontent.com/purkayasta/TheUtilityVerse/development/src/Enum/UtilityVerse.Enum/Assets/enum.png)

[![UtilityVerse.Enum NuGet version](https://img.shields.io/nuget/v/UtilityVerse.Enum?style=flat-square&logo=nuget&logoColor=white&label=NuGet&color=2563eb)](https://www.nuget.org/packages/UtilityVerse.Enum/)
[![UtilityVerse.Enum downloads](https://img.shields.io/nuget/dt/UtilityVerse.Enum?style=flat-square&logo=nuget&logoColor=white&label=downloads&color=16a34a)](https://www.nuget.org/packages/UtilityVerse.Enum/#statistics-body-tab)

Enum to string conversion using source generation, with typed parsing and member lists.
Mark an enum or an enum-valued property with `[EnumVerse]`, then call `ToStr()`, `ToYourEnum()`, or their
`Try` variants. Custom names, aliases, and flags use the same generated API.

[Quick start](#-quick-start) · [Conversions](#conversions) · [Flags](#flags) ·
[Property registration](#-register-an-enum-through-a-dto) · [Member lists](#declared-member-lists) · [Examples](examples.md) ·
[NuGet](https://www.nuget.org/packages/UtilityVerse.Enum/)

## Release 0.1.0

The initial release includes typed parsing and formatting, nullable formatting,
custom member strings, flags, and cached read-only member lists. Register source
or external enums through an enum declaration or one enum-valued property.
Aliases control both the generated class name and parsing method names.

Diagnostics `UVE001`–`UVE004` are finalized in the
[0.1.0 release table](AnalyzerReleases.Shipped.md). This table records the diagnostic
contract; NuGet publication and indexing are separate release steps.

The runtime attributes target .NET Standard 2.0. The separate generator requires
a compiler host compatible with Roslyn 4.11+ and emits C# 10+ code. Enum-qualified
list calls require C# 14; class-qualified calls support C# 10–13.

## 🚀 Quick start

```sh
dotnet add package UtilityVerse.Enum
```

You do not normally need to change `LangVersion` to use this package. With a
compatible compiler host, the default C# versions for .NET 6 and newer support
conversions and class-qualified list calls.

| Call | Required language version |
| --- | --- |
| `status.ToStr()`, `text.ToOrderStatus()` and their Try variants | C# 10+ |
| `OrderStatusEnumVerseExtensions.ToList()` and other class-qualified list calls | C# 10+ |
| `OrderStatus.ToList()`, `.ToNamesList()` and `.ToValuesList()` | C# 14+ |

The examples below use the optional C# 14 enum-qualified list syntax. If your
project already selects C# 14 or newer, no setting is needed. To use that syntax
when the target defaults to an older language version, use a .NET 10+ SDK and set:

```xml
<PropertyGroup>
    <LangVersion>14.0</LangVersion>
</PropertyGroup>
```

This selects compiler syntax; it does not change the target runtime. To keep
C# 10–13, use the generated static class for lists instead. See the
[complete API and fallback example](examples.md#18-complete-api-and-older-compiler-calls).

A compiler host compatible with Roslyn 4.11+ is required in either case. The current
generated code uses file-scoped namespaces, so C# versions below 10 are not
supported. Targets such as .NET Standard 2.0 and .NET Framework default to C# 7.3;
consumers targeting them must explicitly select C# 10 or newer with a compatible
compiler. Older targets are compile-checked, not executed; selecting a newer
language version is not a claim of Microsoft-supported language/target combinations.
See [Microsoft's language-version defaults](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-versioning#defaults).

```csharp
using System;
using UtilityVerse.Enum;

var status = "in-progress".ToOrderStatus();
Console.WriteLine(status.ToStr()); // in-progress

if ("DONE".TryToOrderStatus(out var done, ignoreCase: true))
{
    Console.WriteLine(done.ToStr()); // Done
}

// C# 14+: all generated methods live in OrderStatusEnumVerseExtensions.
var entries = OrderStatus.ToList();       // IReadOnlyList<Entry>: Value and Name
var names = OrderStatus.ToNamesList();    // IReadOnlyList<string>: configured text
var values = OrderStatus.ToValuesList();  // IReadOnlyList<OrderStatus>
if (entries[1].Value != OrderStatus.Active || entries[1].Name != "in-progress" ||
    names[1] != "in-progress" || values[1] != OrderStatus.Active)
{
    throw new Exception("Member-list conversion failed.");
}

[EnumVerse]
public enum OrderStatus
{
    Pending,

    [EnumVerseName("in-progress")]
    Active,

    Done
}
```

Import `UtilityVerse.Enum`, mark an enum or enum-valued property with `[EnumVerse]`, and use the
extensions generated in that enum's namespace. See [runnable examples](examples.md).
No generic conversion API, runtime reflection, dictionaries, or enum boxing is used.
Requires a compiler host compatible with **Roslyn 4.11+**.
The generator and runtime attribute assemblies target .NET Standard 2.0. Only the
compiler-loaded generator references Roslyn 4.11; the runtime DLL contains the
attributes and can be inspected without loading compiler dependencies.
The runtime contract is .NET Standard 2.0, not .NET 8. Applications need a modern
compiler compatible with Roslyn 4.11 to run the generator, even when targeting
an older runtime. This does not require the application's runtime to be upgraded.
Package verification compiles against .NET Standard 2.0, .NET Framework 4.6.1,
and .NET 6 / 8 / 11; it runs installed consumers and examples on .NET 8 and .NET 11.
Older runtimes are compile-checked, not executed. Runtimes predating .NET Standard
2.0 are outside this package's compatibility contract.

📄 **License:** [MIT](https://github.com/purkayasta/TheUtilityVerse/blob/development/LICENSE.txt). The NuGet package includes `LICENSE.txt`
alongside its documentation and icon.

## 🧾 Register an enum through a DTO

Apply `[EnumVerse]` to a property whose type is an enum or nullable enum. The type may
be declared locally or supplied by a referenced package. The generator emits
`{EnumName}EnumVerseExtensions` in that enum's namespace, inside the consuming
assembly. Import the enum's namespace to call the extensions.

```csharp
using System;
using System.IO;
using UtilityVerse.Enum;

var dto = new ScheduleDto
{
    Day = "Friday".ToWeekday(),
    Access = "Read, Write".ToFileAccess()
};

if (dto.Day != DayOfWeek.Friday || dto.Day.ToStr() != "Friday" ||
    dto.Access != FileAccess.ReadWrite || dto.Access.ToStr() != "ReadWrite" ||
    DayOfWeek.ToList().Count != 7)
{
    throw new Exception("Property registration failed.");
}

Console.WriteLine(dto.Day.ToStr()); // Friday

public class ScheduleDto
{
    [EnumVerse(Alias = "Weekday")]
    public DayOfWeek? Day { get; set; }

    [EnumVerse]
    public FileAccess? Access { get; set; }
}
```

Register each enum type **exactly once per consuming assembly**: annotate either
the enum declaration or one property. Other DTO properties of the same type need
no attribute and can use the same conversions. Multiple registrations produce
`UVE004` and skip generation for that enum, even if their `Alias` values
match. Registration in a referenced assembly is not a registration in your source.

`Alias` on the property controls the generated class and parsing method names.
Existing member names,
aliases, `[Flags]`, underlying integer types, and any `[EnumVerseName]` metadata
are read from the enum. A property cannot override individual member strings.
Nullable enum properties are supported. Collections and non-enum property types produce `UVE001`.
For positional records, put `[property: EnumVerse]` on the record parameter:
[positional record example](examples.md#21-positional-record-properties).

If a dependency already supplies `{EnumName}EnumVerseExtensions`, use those
extensions directly. A conflicting generated class produces `UVE002`.

## Conversions

For an enum named `OrderStatus`, the generated class is `OrderStatusEnumVerseExtensions`.
Its generated file contains all conversion methods and nullable formatting overloads, all three list methods,
and the nested `Entry` type. Namespaces and containing types prefix the filename
when applicable. Import the enum's namespace to use extension syntax; every
method can also be called through the generated static class:
[complete API example](examples.md#18-complete-api-and-older-compiler-calls).

| Method | Result |
| --- | --- |
| `status.ToStr()` | Configured text; throws `ArgumentOutOfRangeException` for unsupported values. |
| `status.TryToStr(out var text)` | False and `string.Empty` for unsupported values. |
| `nullableStatus.ToStr()` | `string?`: null stays null; present values use the same formatting rules. |
| `nullableStatus.TryToStr(out var text)` | False and `string.Empty` for null or unsupported values. |
| `text.ToOrderStatus(ignoreCase: false)` | Enum value; throws `ArgumentNullException` for null and `FormatException` for invalid or ambiguous text. |
| `text.TryToOrderStatus(out var status, ignoreCase: false)` | False and `default(OrderStatus)` for null, invalid, or ambiguous text. |

`ignoreCase` is optional and defaults to `false`. Matching uses ordinal string
comparison. `[EnumVerse(Alias = "State")]` generates `StateEnumVerseExtensions`
with `ToState()` and `TryToState()`; formatting method names stay the same.

String extensions are available on every `string` where their namespace is
imported. IntelliSense uses the receiver type, not the string's contents.
Unsupported text fails as described above. Use fully qualified static calls when
you want conversions without importing the namespace's string extensions:
[namespace example](examples.md#20-string-extensions-and-namespace-imports).

`[EnumVerseName("in-progress")]` replaces a member's name for both formatting and
parsing. Its original member name no longer parses. Members without overrides use
`nameof`, so renaming a member updates its default string and all generated references.
Overrides stay unchanged. Ordinary enum inputs are never trimmed. Numeric text is
rejected unless explicitly configured as a member's conversion string. Ordinary
enums may explicitly configure empty strings and whitespace.

Equal-valued aliases all parse. Formatting chooses the first declared member's
configured string; a round trip cannot preserve which alias the caller originally
used. Duplicate strings are allowed for aliases of the same value. Duplicate
strings for distinct values are errors. Names differing only by case are valid;
ignore-case parsing fails if a string matches more than one distinct value, even
when it exactly matches one of their configured spellings.

## 🏷️ Alias: distinguish enums with the same name

`Alias` supplies the name used by the generated class and parsing methods.
Without it, `Status` generates `StatusEnumVerseExtensions`, `ToStatus()`, and
`TryToStatus()`. With `[EnumVerse(Alias = "SalesStatus")]`, it generates
`SalesStatusEnumVerseExtensions`, `ToSalesStatus()`, and `TryToSalesStatus()`
in the enum's namespace.

| Registration | Generated class | Parsing methods |
| --- | --- | --- |
| `[EnumVerse(Alias = "SalesStatus")]` on `Sales.Status` | `Sales.SalesStatusEnumVerseExtensions` | `ToSalesStatus()` / `TryToSalesStatus()` |
| `[EnumVerse(Alias = "ShippingStatus")]` on `Shipping.Status` | `Shipping.ShippingStatusEnumVerseExtensions` | `ToShippingStatus()` / `TryToShippingStatus()` |

When both namespaces are imported, use `"Ready".ToSalesStatus()` or
`"Ready".ToShippingStatus()` to select the enum. Class-qualified calls such as
`Sales.SalesStatusEnumVerseExtensions.ToSalesStatus("Ready")` also work.
Use distinct aliases for parsing extensions imported together. A different
assembly or return type alone does not disambiguate a string extension call.
`ToStr()` resolves by its enum receiver type. Namespace aliases alone do not import
extension methods; add an ordinary `using` directive or call the generated class directly.

The alias must be a nonempty C# identifier without `@`. It does not change the enum
type, formatting method names, member strings, or list methods.
Distinct aliases resolve generated-class collisions within a namespace, including
nested enums with the same simple name. External enums can be registered on one
DTO property each: see the
[runnable example with same-named enums from different assemblies](examples.md#23-alias-for-same-named-enums-from-different-assemblies).

Existing aliased registrations must migrate parsing calls: for example,
`[EnumVerse(Alias = "SalesStatus")]` now uses `ToSalesStatus()` /
`TryToSalesStatus()` instead of `ToStatus()` / `TryToStatus()`, including
class-qualified calls. Registrations without an alias keep their existing names.

## Nullable enums

`OrderStatus?` values support `ToStr()` and `TryToStr()`. Null formats as null;
Try formatting returns false with `string.Empty`. A present unsupported value
still throws `ArgumentOutOfRangeException` from `ToStr()`. Flags, custom names,
and aliases use the same rules as non-nullable values.

Register a nullable enum property with `[EnumVerse]` exactly as an ordinary enum
property. It registers the underlying enum, so registering both `OrderStatus`
and `OrderStatus?` in one assembly is a duplicate (`UVE004`). Nullable enums from
referenced assemblies and positional record properties work too.

Parsing methods retain their non-nullable return/out types: a successful result
can be assigned to `OrderStatus?`. For an optional input, use the Try result to
choose between the parsed value and null. A null string still fails parsing;
it is not silently treated as a successful missing value. Member lists contain
only declared enum members and do not add a null entry. Call list methods on the
underlying enum type. See the [complete nullable example](examples.md#22-nullable-enum-values-and-properties).

## Flags

`[Flags]` enables comma-separated combinations. An exact declared value wins,
including named combinations and aliases. Otherwise formatting uses declared
single-bit members in ascending bit order, choosing each bit's first alias, with
output such as `"Read, Write"`. Unknown bits fail, even if a declared multibit member
could cover them. Zero formats only if a zero-valued member is declared.

Parsing accepts configured names and combinations, permits spaces around tokens,
and treats duplicate tokens as harmless. Empty tokens, unknown names, and ambiguous
ignore-case tokens fail. A token may name a declared combination. Flags member
strings cannot be empty, contain commas, or have leading/trailing whitespace.
Use normal C# operators to check or modify flags.

## Declared member lists

All members for an enum are generated in one `{EnumName}EnumVerseExtensions` static
class and one generated file, in the enum's namespace. The generator uses C# 14
extension blocks when the consuming compilation supports them:

| Call | Returns |
| --- | --- |
| `OrderStatus.ToList()` | `IReadOnlyList<OrderStatusEnumVerseExtensions.Entry>` with `Value`/`Name` pairs. |
| `OrderStatus.ToValuesList()` | `IReadOnlyList<OrderStatus>` with the declared enum values. |
| `OrderStatus.ToNamesList()` | `IReadOnlyList<string>` with the configured member strings. |

All three methods return cached read-only lists in declaration order, including aliases.
The lists are not dictionaries and are not sorted by numeric value. Empty enums
return empty read-only lists. Repeated calls return the same collection instance.
The nested `readonly struct Entry` keeps each value and its configured string
together. Unnamed flags combinations never appear. The methods expose
`IReadOnlyList<T>` backed by private `Array.AsReadOnly` wrappers. Callers cannot
add, remove, clear, or replace items, even by casting to `IList<T>`: mutation throws
`NotSupportedException`. The backing arrays are never exposed.

The new syntax needs a C# 14+ compiler, not a newer runtime. Older language versions
receive equivalent ordinary static methods; call
`OrderStatusEnumVerseExtensions.ToList()`, `.ToValuesList()`, or `.ToNamesList()`.
These class-qualified calls also work with C# 14. If an enum member has the same
name as a list method, use the class-qualified call. Enums whose type name is
`ToList`, `ToValuesList`, `ToNamesList`, `ToStr`, or `TryToStr` use ordinary methods
because extension blocks forbid members named after their receiver type.
See the [runnable collision examples](examples.md#19-names-that-collide-with-list-methods).

Declared-value formatting returns existing strings. Unnamed flags combinations
can allocate strings; flags parsing can allocate token arrays and trimmed strings.
No throughput or comparative allocation improvement is claimed without measurements.

## Benchmarks

See the [.NET 11 benchmark measurements](../../../benchmarks/Enum/README.md) for raw
historical BenchmarkDotNet timings and allocations. Improvement claims are deferred
until an equivalent handwritten baseline is measured alongside the platform APIs.

## Supported shapes

Public/internal source enums and accessible nested enums outside generic containing
types are supported, with all eight underlying integer types.
Obsolete members remain in conversions and lists. Generated code uses their numeric
values and literal names to avoid obsolete-member warnings or errors. Direct user
references to those members still follow the member's normal compiler diagnostics. A nested enum gets a
namespace-level extension class; effective accessibility is internal if any owner
is internal. Private/protected-only enums or owners, file-local types, and generic
owners are unsupported. Enums from referenced assemblies can opt in through a
property in the consuming assembly.

The generator checks existing declarations, source extension signatures in the
current compilation, and other opted-in enums before emitting code. Conflicts
report the conflicting declaration and skip the affected enum. It does not rename
anything automatically. Use distinct `Alias` values for conflicting generated class names.
Same-named enums in different namespaces are supported; qualify parsing calls when needed. Conflicts
introduced downstream or by another generator use normal compiler diagnostics.

## Diagnostics

`[EnumVerse]` belongs on an enum declaration or an enum-valued property.
`[EnumVerseName]` belongs on an enum member, not a class field or property that
references an enum. Invalid declaration kinds produce compiler error `CS0592`; non-enum fields produce `UVE003`.

### UVE001

Unsupported shape, non-enum property type, invalid
`Alias`, null conversion string, duplicate
strings for different values, or a flags name that cannot be tokenized safely.
The diagnostic identifies the affected declaration. Correct it before generation.

### UVE002

A generated extension class or method signature conflicts with an existing source
declaration or another opted-in enum. Rename the conflicting declaration, enum,
or class alias. The affected enum receives no generated source.
Parsing names such as `ToString()` or `ToLower()` also conflict with public string
instance methods: those methods would be called instead of the generated parser.
Rename the enum or set an alias that avoids the conflicting parsing name.

### UVE003

`[EnumVerseName]` was applied to a field outside an enum. Move it to the enum
member whose conversion text you want to configure. An enum-valued field on a
class or struct does not define an enum member and cannot customize its text.

### UVE004

The same enum type was registered more than once in the current assembly. Keep
`[EnumVerse]` on either its enum declaration or one enum-valued property. Remove
it from the other registration sites. No extensions are generated for that enum
until the duplicate registrations are removed.

## Updating earlier examples

For examples written against development prototypes, use the generated class suffix
`EnumVerseExtensions` (plural). Replace `Entries`, `Names`, and `Values` property
reads with `ToList()`, `ToNamesList()`, and `ToValuesList()` calls. These calls return
cached read-only lists. `ToStr`, `TryToStr`, and parsing syntax stay the same.
Version 0.1.0 is the first public release; these are prototype migration notes.

## Development

Run `dotnet test tests/UtilityVerse.Enum.UnitTest` and
`dotnet run --project tests/UtilityVerse.Enum.Test`. Run the repository build and
package checks before committing. Tests compile generated code with checked
arithmetic and exercise runtime behavior, diagnostics, cached read-only lists and mutation rejection,
and incremental regeneration. The 0.1.0 diagnostic contract is recorded in
[AnalyzerReleases.Shipped.md](AnalyzerReleases.Shipped.md). Add future diagnostic
changes to [AnalyzerReleases.Unshipped.md](AnalyzerReleases.Unshipped.md) and finalize
them under the matching package version when preparing a release.
