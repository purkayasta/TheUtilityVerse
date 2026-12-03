# 📚 EnumVerse examples and API recipes

Complete, independent programs for **UtilityVerse.Enum 0.1.0**, providing enum to
string conversion using source generation. Every `csharp` block
can replace `Program.cs` in a console project with the package installed.
Package verification compiles and runs every block on .NET 8 and .NET 11.
Each program checks its expected behavior and throws if the contract changes.
Changing `LangVersion` is optional when the project already uses a suitable
language version. Conversions and class-qualified lists need **C# 10+**; only
enum-qualified list calls such as `OrderStatus.ToList()` need **C# 14+**, available
with the .NET 10+ SDK. Most programs below use that optional syntax. The compiler version and the target runtime are separate: the same syntax
can target .NET 8. Set the consuming project's language version explicitly when
its target defaults to an older C# version:

```xml
<PropertyGroup>
    <LangVersion>14.0</LangVersion>
</PropertyGroup>
```

The package's runtime contract is .NET Standard 2.0. Package verification compiles
.NET Standard 2.0, .NET Framework 4.6.1, and .NET 6 / 8 / 11 consumers; only .NET 8
and .NET 11 are executed. Older compiler hosts compatible with Roslyn 4.11 can use
the class-qualified API shown in [recipe 18](#18-complete-api-and-older-compiler-calls).
The generated code requires C# 10+ because it uses file-scoped namespaces. Targets
that default below C# 10 need an explicit language setting even for conversions.
Older targets are compile-checked; this does not establish execution there or
Microsoft support for newer language versions on those targets.

```sh
dotnet new console -n EnumVerseDemo
cd EnumVerseDemo
dotnet add package UtilityVerse.Enum --version 0.1.0
```

## 🗺️ Recipe index

- [1. Basic formatting and parsing](#1-basic-formatting-and-parsing)
- [2. Custom text and case handling](#2-custom-text-and-case-handling)
- [3. Try methods and invalid input](#3-try-methods-and-invalid-input)
- [4. Throwing methods](#4-throwing-methods)
- [5. Aliases and canonical formatting](#5-aliases-and-canonical-formatting)
- [6. Ambiguous ignore-case names](#6-ambiguous-ignore-case-names)
- [7. Custom parsing names](#7-custom-parsing-names)
- [8. Declared member lists for menus and validation](#8-declared-member-lists-for-menus-and-validation)
- [9. Flags and named combinations](#9-flags-and-named-combinations)
- [10. Custom flags text and malformed tokens](#10-custom-flags-text-and-malformed-tokens)
- [11. Flags ambiguity and multibit-only members](#11-flags-ambiguity-and-multibit-only-members)
- [12. Empty, whitespace, numeric, and escaped names](#12-empty-whitespace-numeric-and-escaped-names)
- [13. Namespaces, nested enums, and repeated simple names](#13-namespaces-nested-enums-and-repeated-simple-names)
- [14. Underlying integer types and high bits](#14-underlying-integer-types-and-high-bits)
- [15. Empty enums and keyword identifiers](#15-empty-enums-and-keyword-identifiers)
- [16. Register through a DTO property](#16-register-through-a-dto-property)
- [17. Enums from referenced assemblies](#17-enums-from-referenced-assemblies)
- [18. Complete API and older compiler calls](#18-complete-api-and-older-compiler-calls)
- [19. Names that collide with list methods](#19-names-that-collide-with-list-methods)
- [20. String extensions and namespace imports](#20-string-extensions-and-namespace-imports)
- [21. Positional record properties](#21-positional-record-properties)
- [22. Nullable enum values and properties](#22-nullable-enum-values-and-properties)
- [23. Alias for same-named enums from different assemblies](#23-alias-for-same-named-enums-from-different-assemblies)
- [Compile-time diagnostics and fixes](#-compile-time-diagnostics-and-fixes)

## 🤖 Contract for coding agents

| Task | Generate this code |
| :--- | :--- |
| Opt in | Import `UtilityVerse.Enum`; annotate an enum declaration or one enum-valued property with `[EnumVerse]`. No `partial` declaration is needed. |
| Format | Call `value.ToStr()` or `value.TryToStr(out var text)`. Nullable receivers are supported; null formats as null, and Try formatting returns false with an empty string. |
| Parse | Call `text.To{Stem}()` or `text.TryTo{Stem}(out var value)`. The stem is `Alias` when configured, otherwise the enum’s simple name. |
| Change wire text | Add `[EnumVerseName("text")]` to a member. Use configured text when parsing. |
| Change the generated class and parsing names | Set `[EnumVerse(Alias = "Stem")]` to generate `StemEnumVerseExtensions`, `ToStem()`, and `TryToStem()`. Use a nonempty C# identifier without `@`. |
| Register an external enum | Annotate one property of that enum type with `[EnumVerse]`; import the enum’s namespace. Extensions are generated in the consuming assembly. |
| Avoid duplicates | Register each underlying enum type exactly once per assembly. Nullable and non-nullable properties count as the same enum. |
| Read declarations | Use `{EnumName}.ToList()`, `.ToValuesList()`, or `.ToNamesList()` with C# 14+. Older compilers call these on `{AliasOrEnumName}EnumVerseExtensions`. Lists include aliases. |
| Read lists | Each list call returns a cached `IReadOnlyList<T>`; adding, removing, or replacing items is not supported. |
| Handle user input | Check the Try method’s Boolean result before using its out value. |
| Use flags | Add `[Flags]`; declare a zero member and individual bits when those values must format. |
| Reference nested enums | Use the namespace-level generated class, such as `Sales.StatusEnumVerseExtensions`. |

All programs below are independent. Do not concatenate them into one source file.

## Generated API at a glance

For an enum named `OrderStatus`, one generated file,
`OrderStatusEnumVerseExtensions.g.cs`, contains the static class of the same name.
Namespaces and containing types prefix the filename when applicable. The class
contains every conversion, all three list methods, its nested `Entry` type, and
private implementation details. No handwritten extension class is needed.

| Call | Return type | Behavior |
| :--- | :--- | :--- |
| `status.ToStr()` | `string` | Configured text; throws `ArgumentOutOfRangeException` for unsupported values. |
| `status.TryToStr(out var text)` | `bool` | False with `string.Empty` for unsupported values. |
| `nullableStatus.ToStr()` | `string?` | Null stays null; present values use the ordinary formatting rules. |
| `nullableStatus.TryToStr(out var text)` | `bool` | False with `string.Empty` for null or unsupported values. |
| `text.ToOrderStatus(ignoreCase: false)` | `OrderStatus` | Throws `ArgumentNullException` for null and `FormatException` for invalid or ambiguous text. |
| `text.TryToOrderStatus(out var status, ignoreCase: false)` | `bool` | False with `default(OrderStatus)` for null, invalid, or ambiguous text. |
| `OrderStatus.ToList()` | `IReadOnlyList<OrderStatusEnumVerseExtensions.Entry>` | Declared value-and-name pairs. |
| `OrderStatus.ToNamesList()` | `IReadOnlyList<string>` | Configured strings, including custom names. |
| `OrderStatus.ToValuesList()` | `IReadOnlyList<OrderStatus>` | Declared enum values. |

Each `Entry` is a readonly struct with get-only `Value` and `Name` properties.
All lists preserve declaration order, include aliases, and return cached read-only
collections. They are not dictionaries, are not sorted by numeric value, and contain
no unnamed flags combinations. Empty enums return empty read-only lists. Repeated
calls reuse the same collection. `Array.AsReadOnly` wrappers enforce read-only
access, including through `IList<T>` casts; the arrays are private. `Entry` contains
only an enum value and an immutable string, so callers cannot modify its contents.

## 1. Basic formatting and parsing

Opt in with `[EnumVerse]`. Extensions live in the enum’s namespace; import it
where you call them. Default strings match member names exactly.

```csharp
using System;
using UtilityVerse.Enum;

var status = "Active".ToOrderStatus();
if (status != OrderStatus.Active || status.ToStr() != "Active")
{
    throw new Exception("Basic conversion failed.");
}

Console.WriteLine(status.ToStr()); // Active

[EnumVerse]
public enum OrderStatus
{
    Pending,
    Active,
    Done
}
```

## 2. Custom text and case handling

A custom name replaces the original name for both parsing and formatting.
Ignore-case matching is ordinal and must be requested explicitly.

```csharp
using System;
using UtilityVerse.Enum;

var status = "IN-PROGRESS".ToOrderStatus(ignoreCase: true);
if (status != OrderStatus.Active || status.ToStr() != "in-progress" ||
    "Active".TryToOrderStatus(out _) || "IN-PROGRESS".TryToOrderStatus(out _))
{
    throw new Exception("Custom names or case handling failed.");
}

if (!"DONE".TryToOrderStatus(out var done, ignoreCase: true) || done != OrderStatus.Done)
{
    throw new Exception("Ignore-case Try parsing failed.");
}

[EnumVerse]
public enum OrderStatus
{
    [EnumVerseName("in-progress")]
    Active,

    Done
}
```

## 3. Try methods and invalid input

Both Try methods return false on failure. The output is `default(TEnum)` for
parsing and `string.Empty` for formatting. Check the Boolean result: an enum’s
default value need not be a declared member.

```csharp
using System;
using UtilityVerse.Enum;

string? missing = null;
foreach (var text in new[] { missing, "", "unknown", "1", " Ready " })
{
    if (text.TryToState(out var value) || value != default(State))
    {
        throw new Exception("Invalid input was accepted.");
    }
}

if (((State)99).TryToStr(out var formatted) || formatted != string.Empty)
{
    throw new Exception("Unsupported value was formatted.");
}

if (!State.Ready.TryToStr(out formatted) || formatted != "Ready")
{
    throw new Exception("Valid value was rejected.");
}

[EnumVerse]
public enum State
{
    Ready = 1,
    Done = 2
}
```

## 4. Throwing methods

`ToStr` throws `ArgumentOutOfRangeException` for unsupported values. Parsing
throws `ArgumentNullException` for null and `FormatException` for invalid or
ambiguous text.

```csharp
using System;
using UtilityVerse.Enum;

Expect<ArgumentNullException>(() => ((string?)null).ToState());
Expect<FormatException>(() => "missing".ToState());
Expect<ArgumentOutOfRangeException>(() => ((State)99).ToStr());

static void Expect<TException>(Action action) where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }

    throw new Exception($"Expected {typeof(TException).Name}.");
}

[EnumVerse]
public enum State
{
    Ready
}
```

## 5. Aliases and canonical formatting

All aliases parse; formatting chooses the first declaration for each value.
A value cannot remember which alias produced it. Aliases of the same value may
share a conversion string.

```csharp
using System;
using UtilityVerse.Enum;

if ("running".ToState() != State.Active || State.Legacy.ToStr() != "active" ||
    "finished".ToState() != State.Done || State.Completed.ToStr() != "finished")
{
    throw new Exception("Alias conversion failed.");
}

if (State.ToList().Count != 4 ||
    State.ToNamesList()[1] != "running")
{
    throw new Exception("Aliases were omitted from member lists.");
}

[EnumVerse]
public enum State
{
    [EnumVerseName("active")]
    Active = 1,

    [EnumVerseName("running")]
    Legacy = Active,

    [EnumVerseName("finished")]
    Done = 2,

    [EnumVerseName("finished")]
    Completed = Done
}
```

## 6. Ambiguous ignore-case names

Case-sensitive names may differ only by case. Ignore-case parsing fails if
matching names represent distinct values, even if one spelling matches exactly.
Names representing the same value are safe.

```csharp
using System;
using UtilityVerse.Enum;

if ("Ready".ToState() != State.Ready || "READY".ToState() != State.READY ||
    "Ready".TryToState(out var value, ignoreCase: true) || value != default(State) ||
    "done".ToState(ignoreCase: true) != State.Done)
{
    throw new Exception("Case ambiguity handling failed.");
}

[EnumVerse]
public enum State
{
    Ready = 1,
    READY = 2,
    Done = 3,
    DONE = Done
}
```

## 7. Custom parsing names

`Alias` controls both the generated class prefix and parsing names. Without an
alias, both use the enum’s simple name; formatting stays `ToStr`.

```csharp
using System;
using UtilityVerse.Enum;

var state = "Ready".ToWorkflowState();
if (state != Status.Ready || !"DONE".TryToWorkflowState(out var done, true) ||
    done != Status.Done || WorkflowStateEnumVerseExtensions.ToStr(state) != "Ready")
{
    throw new Exception("Custom class alias failed.");
}

[EnumVerse(Alias = "WorkflowState")]
public enum Status
{
    Ready,
    Done
}
```

## 8. Declared member lists for menus and validation

`ToList()`, `ToValuesList()`, and `ToNamesList()` return cached read-only lists of all
declared members in declaration order, including aliases. `Entry` is a readonly
struct with `Value` and `Name` properties. Use `ToList()` to keep each pair together.
All methods live in one generated `StateEnumVerseExtensions` class and file.
The enum-qualified calls below need C# 14+. See recipe 18 for older compiler calls.
List order follows the source declarations even when numeric values are unsorted.
`ToList()` is the generated method's name; it returns `IReadOnlyList<Entry>`, not
a mutable LINQ-style list. Direct `Add`, `Clear`, or index assignment does not
compile against `IReadOnlyList<T>`. Casting to `IList<T>` does not permit writes:
the following runnable checks verify that the wrapper rejects them.
If you need editable data, create your own `new List<T>(readOnlyList)` copy.

```csharp
using System;
using System.Collections.Generic;
using UtilityVerse.Enum;

IReadOnlyList<StateEnumVerseExtensions.Entry> entries = State.ToList();
IReadOnlyList<State> values = State.ToValuesList();
IReadOnlyList<string> names = State.ToNamesList();
if (entries.Count != 3 || entries[1].Value != State.Active || entries[1].Name != "in-progress" ||
    values[0] != State.Pending || values[2] != State.Active || names[1] != "in-progress" ||
    !ReferenceEquals(entries, State.ToList()) ||
    !ReferenceEquals(values, State.ToValuesList()) ||
    !ReferenceEquals(names, State.ToNamesList()))
{
    throw new Exception("Member list contract failed.");
}

foreach (var entry in entries)
{
    Console.WriteLine($"{entry.Value}: {entry.Name}");
}

ExpectReadOnly(entries);
ExpectReadOnly(values);
ExpectReadOnly(names);

static void ExpectReadOnly<T>(IReadOnlyList<T> list)
{
    if (list is T[] || !((ICollection<T>)list).IsReadOnly)
    {
        throw new Exception("A mutable backing collection was exposed.");
    }

    try
    {
        // The cast is possible, but mutation must still be rejected.
        ((IList<T>)list).Clear();
    }
    catch (NotSupportedException)
    {
        return;
    }

    throw new Exception("List mutation must throw NotSupportedException.");
}

[EnumVerse]
public enum State
{
    Pending = 10,

    [EnumVerseName("in-progress")]
    Active = 2,

    Legacy = Active
}
```

## 9. Flags and named combinations

Exact declared values win. Otherwise formatting combines declared single-bit
names in ascending bit order, separated by comma-space. Parsing accepts names of
combined values too; aliases and duplicate tokens are valid.

```csharp
using System;
using System.Linq;
using UtilityVerse.Enum;

var access = Access.Read | Access.Execute;
if (access.ToStr() != "Read, Execute" || Access.ReadWrite.ToStr() != "ReadWrite" ||
    " ReadAlias , EXECUTE , Read ".ToAccess(ignoreCase: true) != access ||
    "ReadWrite, Execute".ToAccess() != (Access.ReadWrite | Access.Execute) ||
    Access.None.ToStr() != "None")
{
    throw new Exception("Flags conversion failed.");
}

// Use ordinary enum operators with the parsed value.
access |= Access.Write;
access &= ~Access.Execute;
if ((access & Access.Write) == 0 || access != Access.ReadWrite)
{
    throw new Exception("Flags operators failed.");
}

if (Access.ToList().Count != 6 || Access.ToNamesList()[2] != "ReadAlias" ||
    Access.ToValuesList().Contains(Access.Read | Access.Execute))
{
    throw new Exception("Lists must include aliases and named combinations, without inventing unnamed combinations.");
}

[Flags, EnumVerse]
public enum Access
{
    None = 0,
    Read = 1,
    ReadAlias = Read,
    Write = 2,
    ReadWrite = Read | Write,
    Execute = 4
}
```

## 10. Custom flags text and malformed tokens

Flags names must be nonempty, contain no comma, and have no surrounding
whitespace. Input tokens may have surrounding whitespace. Invalid tokens reset
the parse result to default, even when earlier tokens were valid.

```csharp
using System;
using UtilityVerse.Enum;

if (" read-file , WRITE-FILE ".ToAccess(true) != (Access.Read | Access.Write) ||
    (Access.Read | Access.Write).ToStr() != "read-file, write-file")
{
    throw new Exception("Custom flags names failed.");
}

foreach (var text in new[] { "", " ", ",read-file", "read-file,", "read-file,,write-file", "read-file,unknown", "1" })
{
    if (text.TryToAccess(out var value) || value != default(Access))
    {
        throw new Exception("Malformed flags were accepted.");
    }
}

if (((Access)8).TryToStr(out _) || ((Access)0).TryToStr(out _))
{
    throw new Exception("Unknown bits or undeclared zero were formatted.");
}

[Flags, EnumVerse]
public enum Access
{
    [EnumVerseName("read-file")]
    Read = 1,

    [EnumVerseName("write-file")]
    Write = 2
}
```

## 11. Flags ambiguity and multibit-only members

Ignore-case ambiguity is checked on every token. A declared multibit value
formats exactly, but decomposition uses only declared single-bit members.
Consequently a parsed combination can be valid yet have no supported formatting.

```csharp
using System;
using UtilityVerse.Enum;

if ("A,B".TryToCaseBits(out var failed, true) || failed != default(CaseBits))
{
    throw new Exception("Ambiguous flags token was accepted.");
}

var value = "Pair, High".ToSparseBits();
if (SparseBits.Pair.ToStr() != "Pair" || value != (SparseBits.Pair | SparseBits.High) ||
    value.TryToStr(out var text) || text != string.Empty)
{
    throw new Exception("Multibit decomposition contract failed.");
}

[Flags, EnumVerse]
public enum CaseBits
{
    A = 1,
    a = 2,
    B = 4
}

[Flags, EnumVerse]
public enum SparseBits
{
    Pair = 3,
    High = 4
}
```

## 12. Empty, whitespace, numeric, and escaped names

Ordinary enums accept arbitrary non-null configured strings, including empty
strings, whitespace, numeric text, quotes, and line breaks. They never trim input
or infer numeric values. These permissive name rules apply to ordinary enums.

```csharp
using System;
using UtilityVerse.Enum;

if ("".ToToken() != Token.Empty || " spaced ".ToToken() != Token.Spaced ||
    "12".ToToken() != Token.Numeric || "quote\"\\\n".ToToken() != Token.Escaped ||
    Token.Escaped.ToStr() != "quote\"\\\n" || "spaced".TryToToken(out _) ||
    "13".TryToToken(out _))
{
    throw new Exception("Literal text contract failed.");
}

[EnumVerse]
public enum Token
{
    [EnumVerseName("")]
    Empty,

    [EnumVerseName(" spaced ")]
    Spaced,

    [EnumVerseName("12")]
    Numeric = 12,

    [EnumVerseName("quote\"\\\n")]
    Escaped = 13
}
```

## 13. Namespaces, nested enums, and repeated simple names

Accessible nested enums get namespace-level extension classes. For enums with
the same simple name, use distinct aliases to give their parsing extensions
distinct names. Class-qualified calls also work, as shown below.
An internal containing type makes its enum’s generated class internal.

```csharp
using System;
using UtilityVerse.Enum;

if (Sales.SalesStatusEnumVerseExtensions.ToSalesStatus("Open") != Sales.Order.Status.Open ||
    Shipping.ShippingStatusEnumVerseExtensions.ToShippingStatus("Sent") != Shipping.Status.Sent)
{
    throw new Exception("Namespace or nested enum conversion failed.");
}

namespace Sales
{
    internal class Order
    {
        [EnumVerse(Alias = "SalesStatus")]
        public enum Status
        {
            Open
        }
    }
}

namespace Shipping
{
    [EnumVerse(Alias = "ShippingStatus")]
    public enum Status
    {
        Sent
    }
}
```

## 14. Underlying integer types and high bits

All eight integer underlying types are supported. Signed high bits survive
flags parsing and formatting, including under checked arithmetic. Each enum
below exercises its highest bit together with its lowest bit.

```csharp
using System;
using UtilityVerse.Enum;

checked
{
    if ((SByteBits.Low | SByteBits.High).ToStr() != "Low, High" ||
        "High, Low".ToSByteBits() != (SByteBits.Low | SByteBits.High) ||
        "High, Low".ToByteBits() != (ByteBits.Low | ByteBits.High) ||
        "High, Low".ToShortBits() != (ShortBits.Low | ShortBits.High) ||
        "High, Low".ToUShortBits() != (UShortBits.Low | UShortBits.High) ||
        "High, Low".ToIntBits() != (IntBits.Low | IntBits.High) ||
        "High, Low".ToUIntBits() != (UIntBits.Low | UIntBits.High) ||
        "High, Low".ToLongBits() != (LongBits.Low | LongBits.High) ||
        "High, Low".ToULongBits() != (ULongBits.Low | ULongBits.High))
    {
        throw new Exception("Underlying integer conversion failed.");
    }
}

[Flags, EnumVerse]
public enum SByteBits : sbyte
{
    Low = 1,
    High = sbyte.MinValue
}

[Flags, EnumVerse]
public enum ByteBits : byte
{
    Low = 1,
    High = 128
}

[Flags, EnumVerse]
public enum ShortBits : short
{
    Low = 1,
    High = short.MinValue
}

[Flags, EnumVerse]
public enum UShortBits : ushort
{
    Low = 1,
    High = 32768
}

[Flags, EnumVerse]
public enum IntBits : int
{
    Low = 1,
    High = int.MinValue
}

[Flags, EnumVerse]
public enum UIntBits : uint
{
    Low = 1,
    High = 2147483648U
}

[Flags, EnumVerse]
public enum LongBits : long
{
    Low = 1,
    High = long.MinValue
}

[Flags, EnumVerse]
public enum ULongBits : ulong
{
    Low = 1,
    High = 9223372036854775808UL
}
```

## 15. Empty enums and keyword identifiers

Empty enums have empty member lists and no supported conversions. Escaped C#
identifiers use their unescaped name as the default conversion text.

```csharp
using System;
using UtilityVerse.Enum;

if (Empty.ToList().Count != 0 || Empty.ToNamesList().Count != 0 ||
    Empty.ToValuesList().Count != 0 || "".TryToEmpty(out _) ||
    ((Empty)0).TryToStr(out _) || @event.@class.ToStr() != "class" ||
    "class".Toevent() != @event.@class)
{
    throw new Exception("Empty enum or keyword handling failed.");
}

[EnumVerse]
public enum Empty
{
}

[EnumVerse]
public enum @event
{
    @class
}
```

## 16. Register through a DTO property

Annotate one property instead of the enum declaration. The enum itself needs no
`[EnumVerse]` attribute. Configure the generated class and parsing names on the registering property;
other DTO properties of the same type share the generated conversions. Registering
the enum a second time produces `UVE004`, even with identical configuration.

```csharp
using System;
using UtilityVerse.Enum;

var first = new OrderDto { Status = "in-progress".ToOrderState() };
var second = new SummaryDto { Status = first.Status };
if (second.Status.ToStr() != "in-progress" ||
    State.ToList().Count != 2)
{
    throw new Exception("DTO property registration failed.");
}

public enum State
{
    [EnumVerseName("in-progress")]
    Active,

    Done
}

public class OrderDto
{
    [EnumVerse(Alias = "OrderState")]
    public State Status { get; set; }
}

public class SummaryDto
{
    public State Status { get; set; }
}
```

## 17. Enums from referenced assemblies

The .NET library owns `DayOfWeek` and `FileAccess`; the consumer does not edit
those enum declarations. The same property registration works with an accessible
enum from another NuGet package. Generated classes stay in the enum's namespace
but belong to your assembly. Flags, named combinations, and member lists work
through the same API.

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
    public DayOfWeek Day { get; set; }

    [EnumVerse]
    public FileAccess Access { get; set; }
}
```

## 18. Complete API and older compiler calls

All seven method names, including nullable formatting overloads, are callable
through the same generated static class.
This complete program also works with C# 12 and a compiler host compatible with
Roslyn 4.11. It needs no enum-qualified static extension syntax. Importing
`UtilityVerse.Enum` makes the registration attribute available; fully qualified
class calls can be used without bringing string extensions into scope.

```csharp
using System;
using System.Collections.Generic;
using UtilityVerse.Enum;

var parsed = OrderStatusEnumVerseExtensions.ToOrderStatus("in-progress");
if (parsed != OrderStatus.Active ||
    OrderStatusEnumVerseExtensions.ToStr(parsed) != "in-progress" ||
    !OrderStatusEnumVerseExtensions.TryToStr(parsed, out var text) || text != "in-progress" ||
    !OrderStatusEnumVerseExtensions.TryToOrderStatus("DONE", out var done, ignoreCase: true) ||
    done != OrderStatus.Done)
{
    throw new Exception("Class-qualified conversions failed.");
}

OrderStatus? optional = null;
if (OrderStatusEnumVerseExtensions.ToStr(optional) is not null ||
    OrderStatusEnumVerseExtensions.TryToStr(optional, out var missing) || missing != string.Empty)
{
    throw new Exception("Class-qualified nullable formatting failed.");
}

IReadOnlyList<OrderStatusEnumVerseExtensions.Entry> entries = OrderStatusEnumVerseExtensions.ToList();
IReadOnlyList<string> names = OrderStatusEnumVerseExtensions.ToNamesList();
IReadOnlyList<OrderStatus> values = OrderStatusEnumVerseExtensions.ToValuesList();
if (entries[1].Value != OrderStatus.Active || entries[1].Name != "in-progress" ||
    names[1] != "in-progress" || values[1] != OrderStatus.Active)
{
    throw new Exception("Class-qualified lists failed.");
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

The generated class suffix is `EnumVerseExtensions` (plural).
Replace `.Entries`, `.Names`, and `.Values` with
`.ToList()`, `.ToNamesList()`, and `.ToValuesList()`. The methods return cached
read-only collections; callers cannot modify them. Parsing and formatting
call syntax stays the same.

## 19. Names that collide with list methods

An enum member can already be named `ToList`, `ToNamesList`, or `ToValuesList`.
Use the generated static class to avoid that member hiding an extension method.
If the enum type itself is named `ToList`, `ToNamesList`, `ToValuesList`, `ToStr`,
or `TryToStr`, the generator emits ordinary methods for that enum: C# extension
blocks forbid methods named after their receiver type. This is a naming limit,
not a runtime-version restriction. The class-qualified API remains available.

```csharp
using System;
using UtilityVerse.Enum;

if (LabelsEnumVerseExtensions.ToList().Count != 3 ||
    LabelsEnumVerseExtensions.ToNamesList()[0] != "ToList" ||
    LabelsEnumVerseExtensions.ToValuesList()[2] != Labels.ToValuesList ||
    ToListEnumVerseExtensions.ToList().Count != 1 ||
    ToNamesListEnumVerseExtensions.ToNamesList()[0] != "Ready" ||
    ToValuesListEnumVerseExtensions.ToValuesList()[0] != ToValuesList.Ready ||
    ToStrEnumVerseExtensions.ToStr(ToStr.Ready) != "Ready" ||
    !TryToStrEnumVerseExtensions.TryToStr(TryToStr.Ready, out var text) || text != "Ready")
{
    throw new Exception("Class-qualified naming fallback failed.");
}

[EnumVerse]
public enum Labels
{
    ToList,
    ToNamesList,
    ToValuesList
}

[EnumVerse]
public enum ToList
{
    Ready
}

[EnumVerse]
public enum ToNamesList
{
    Ready
}

[EnumVerse]
public enum ToValuesList
{
    Ready
}

[EnumVerse]
public enum ToStr
{
    Ready
}

[EnumVerse]
public enum TryToStr
{
    Ready
}
```

## 20. String extensions and namespace imports

Import the enum's namespace to make its extension methods available. String
extensions appear on every `string` in that scope; IntelliSense cannot filter
by the string's contents, variable name, or attributes. Conversion still accepts
only supported text. Use a Try method for input that might be invalid. To avoid
importing these extensions in a file, use fully qualified static calls instead.
The enum-qualified list methods are suggested on the enum type, not on strings.

```csharp
using System;
using Shop;
using UtilityVerse.Enum;

string input = "Ready";
if (!input.TryToOrderStatus(out var status) || status != OrderStatus.Ready ||
    "unrelated".TryToOrderStatus(out _) || OrderStatus.ToList().Count != 1 ||
    Shop.OrderStatusEnumVerseExtensions.ToOrderStatus(input) != status)
{
    throw new Exception("Namespace imports or input validation failed.");
}

namespace Shop
{
    [EnumVerse]
    public enum OrderStatus
    {
        Ready
    }
}
```

## 21. Positional record properties

Use the `property:` attribute target on a positional record parameter. The
attribute registers the generated property, and the enum declaration needs no
registration attribute. The same one-registration-per-enum rule applies.

```csharp
using System;
using UtilityVerse.Enum;

var order = new OrderDto("in-progress".ToOrderState());
if (order.Status != State.Active || order.Status.ToStr() != "in-progress" ||
    State.ToList()[0].Name != "in-progress" || State.ToValuesList().Count != 2)
{
    throw new Exception("Positional record registration failed.");
}

public enum State
{
    [EnumVerseName("in-progress")]
    Active,

    Done
}

public record OrderDto(
    [property: EnumVerse(Alias = "OrderState")] State? Status);
```

## 22. Nullable enum values and properties

Nullable enums use the same formatting method names. `ToStr()` returns null for a
null enum; `TryToStr()` returns false and `string.Empty`. Present values preserve
custom names, aliases, flags, and unsupported-value errors. Register a nullable
property to generate conversions for its underlying enum. Nullable metadata enums
and positional record properties use the same registration rules.

Parsing keeps its existing non-nullable return/out types. A parsed value can be
assigned to a nullable variable. To represent absent or invalid optional input as
null, check the Try result explicitly. A null string is still a failed parse;
`ToOrderState()` still throws for null. Lists stay read-only and contain declared
members only; use the underlying enum type's list methods, with no added null item.

```csharp
using System;
using UtilityVerse.Enum;

var order = new OrderDto();
if (order.Status.ToStr() is not null || order.Status.TryToStr(out var text) || text != string.Empty)
{
    throw new Exception("Missing enum formatting failed.");
}

order.Status = "in-progress".ToOrderState();
if (order.Status != State.Active || order.Status.ToStr() != "in-progress" ||
    !order.Status.TryToStr(out text) || text != "in-progress")
{
    throw new Exception("Present nullable enum formatting failed.");
}

string? input = null;
State? selected = input.TryToOrderState(out var parsed) ? parsed : null;
if (selected is not null || parsed != default(State))
{
    throw new Exception("Optional input must use the Try result.");
}

State? unsupported = (State)99;
if (unsupported.TryToStr(out text) || text != string.Empty || State.ToList().Count != 2)
{
    throw new Exception("Unsupported values must fail and null must not appear in member lists.");
}

Access? access = Access.Read | Access.Write;
if (access.ToStr() != "Read, Write")
{
    throw new Exception("Nullable flags formatting failed.");
}

access = null;
if (access.ToStr() is not null || access.TryToStr(out text) || text != string.Empty)
{
    throw new Exception("Missing flags formatting failed.");
}

public enum State
{
    [EnumVerseName("in-progress")]
    Active = 1,

    Done = 2
}

public class OrderDto
{
    [EnumVerse(Alias = "OrderState")]
    public State? Status { get; set; }
}

[Flags, EnumVerse]
public enum Access
{
    Read = 1,
    Write = 2
}
```

Register each underlying enum only once. For example, annotating both a `State`
property and a `State?` property produces `UVE004`. Keep the registration on one
property; other nullable and non-nullable properties share its generated API.
There is no additional nullable-out parsing overload, so `out var` calls keep
working without ambiguity.

## 23. Alias for same-named enums from different assemblies

Two referenced packages can expose enums with the same simple name. `Alias`
changes both generated class names and parsing method names.
Distinct aliases let string parsing extensions coexist when both namespaces are imported.

This complete example registers two real .NET types named `ThreadState`, supplied
by different assemblies. Formatting resolves by receiver type and preserves the
original member strings.

```csharp
using System;
using System.Diagnostics;
using System.Threading;
using UtilityVerse.Enum;

var snapshot = new ThreadSnapshot
{
    Managed = "Running".ToManagedThreadState(),
    Process = "Wait".ToProcessThreadState()
};

if (snapshot.Managed != System.Threading.ThreadState.Running ||
    snapshot.Process != System.Diagnostics.ThreadState.Wait ||
    snapshot.Managed.ToStr() != "Running" || snapshot.Process.ToStr() != "Wait" ||
    !"Running".TryToManagedThreadState(out var managed) || managed != snapshot.Managed ||
    !"Wait".TryToProcessThreadState(out var process) || process != snapshot.Process)
{
    throw new Exception("Same-named external enum conversions failed.");
}

if (typeof(System.Threading.ThreadState).Assembly == typeof(System.Diagnostics.ThreadState).Assembly ||
    System.Threading.ManagedThreadStateEnumVerseExtensions.ToNamesList().Count == 0 ||
    System.Diagnostics.ProcessThreadStateEnumVerseExtensions.ToNamesList().Count == 0)
{
    throw new Exception("Expected separate enum assemblies and generated classes.");
}

public class ThreadSnapshot
{
    [EnumVerse(Alias = "ManagedThreadState")]
    public System.Threading.ThreadState Managed { get; set; }

    [EnumVerse(Alias = "ProcessThreadState")]
    public System.Diagnostics.ThreadState Process { get; set; }
}
```

Omit `Alias` for enums with distinct names. Aliases must be nonempty C# identifiers
without `@`; they do not rename enum types, formatting methods, or member strings.
Distinct aliases resolve generated class-name collisions in the same namespace
and string parsing ambiguity when both enum namespaces are imported.

## 🩺 Compile-time diagnostics and fixes

Invalid declarations deliberately do not generate extensions. Use these rules
before producing code; the table documents invalid shapes without adding failing
programs to the runnable examples above.

| Diagnostic | Invalid declaration or configuration | Fix |
| :--- | :--- | :--- |
| `UVE001` | Non-enum or collection property type | Register a property whose type is an enum or nullable enum. |
| `UVE001` | Private/protected-only enum or owner, file-local type, or generic owner | Use an accessible public/internal enum in non-generic owners. |
| `UVE001` | Empty, null, invalid, or `@`-prefixed `Alias` | Omit it or use a valid nonempty C# identifier. |
| `UVE001` | Null member conversion string | Supply a non-null string. |
| `UVE001` | Same conversion string on different values | Give distinct values distinct text; equal-valued aliases may share text. |
| `UVE001` | Flags text is empty, contains a comma, or has surrounding whitespace | Use nonempty token text with no comma or surrounding whitespace. |
| `UVE002` | Existing `{EnumName}EnumVerseExtensions` class | Rename the existing declaration or set a distinct class `Alias`. |
| `UVE002` | Repeated enum simple names in one namespace | Set distinct `Alias` values for both class and parsing names. |
| `UVE002` | Parsing name hidden by a string instance method, such as `ToLower()` | Rename the enum or choose an alias that avoids the conflicting parsing name. |
| `UVE002` | Source extension signatures overlap generated conversion methods | Rename the conflicting source method or enum, or choose an alias that avoids a parsing-name conflict. |
| `UVE003` | `[EnumVerseName]` on a class or struct field, including an enum-valued field | Move the attribute to the enum member declaration. |
| `CS0592` | `[EnumVerse]` on a class or field; `[EnumVerseName]` on a class, enum declaration, or property | Apply `[EnumVerse]` to an enum or an enum-valued property; apply `[EnumVerseName]` to enum members. |
| `UVE004` | More than one `[EnumVerse]` registration for the same enum type | Keep the attribute on its enum declaration or one property per assembly. |

[Full guide](README.md) · [NuGet package](https://www.nuget.org/packages/UtilityVerse.Enum/)
