![UtilityVerse — less boilerplate, more building](assets/readme-banner.svg)

[![Development build status](https://img.shields.io/github/actions/workflow/status/purkayasta/TheUtilityVerse/dotnet.yml?branch=development&style=flat-square&label=build&color=527346)](https://github.com/purkayasta/TheUtilityVerse/actions/workflows/dotnet.yml)
[![UtilityVerse on NuGet](https://img.shields.io/nuget/v/UtilityVerse?style=flat-square&logo=nuget&label=UtilityVerse&color=527346)](https://www.nuget.org/packages/UtilityVerse/)
[![UtilityVerse.Copy on NuGet](https://img.shields.io/nuget/v/UtilityVerse.Copy?style=flat-square&logo=nuget&label=Copy&color=a0653b)](https://www.nuget.org/packages/UtilityVerse.Copy/)
[![UtilityVerse.Enum on NuGet](https://img.shields.io/nuget/v/UtilityVerse.Enum?style=flat-square&logo=nuget&label=Enum&color=2563eb)](https://www.nuget.org/packages/UtilityVerse.Enum/)
[![UtilityVerse.ASPNET on NuGet](https://img.shields.io/nuget/v/UtilityVerse.ASPNET?style=flat-square&logo=nuget&label=ASPNET&color=587263)](https://www.nuget.org/packages/UtilityVerse.ASPNET/)

Everyday helpers. Copies that understand your object graph. HTTP helpers for tests.
Typed enum conversions. Install the package you need, then get back to your application.

[Pick a package](#packages) · [See it work](#object-copying) ·
[Explore the examples](#runnable-examples) · [Contribute](#build-and-contribute)

---

## Packages

### Four packages. Four jobs.

| Package | Reach for it when… | Install |
| :--- | :--- | :--- |
| **[UtilityVerse](src/UtilityVerse/nuget.md)** | You need extensions, retries, pagination, encoding, or conversions. | `dotnet add package UtilityVerse` |
| **[UtilityVerse.Copy](src/UtilityVerse.Copy/README.md)** | Your partial C# models need generated deep or shallow copies. | `dotnet add package UtilityVerse.Copy` |
| **[UtilityVerse.ASPNET](src/UtilityVerse.ASPNET/nuget.md)** | You need HTTP request helpers for ASP.NET Core tests. | `dotnet add package UtilityVerse.ASPNET` |
| **[UtilityVerse.Enum](src/Enum/UtilityVerse.Enum/README.md)** | You need generated typed enum/string conversions and declared member lists. | `dotnet add package UtilityVerse.Enum` |

**Compatibility:** Core and ASPNET ship .NET Standard 2.1 and .NET 6 / 8 / 9 / 10 / 11
assemblies. Copy and Enum target .NET Standard 2.0 for compiler-host compatibility;
individual copy features have consumer-framework requirements documented in the
[Copy guide](src/UtilityVerse.Copy/README.md).
Enum requires a compiler host compatible with Roslyn 4.11+ and C# 10+ for generated
conversions. Enum-qualified list calls require C# 14; older supported compilers
use the generated class. See the [Enum compatibility guide](src/Enum/UtilityVerse.Enum/README.md#-quick-start).

Shared's support assembly is bundled inside UtilityVerse. You do not install a
separate Shared package.

## Object copying

### New objects. Same relationships.

Mark a partial model with `[DeepCopy]`, then call the generated method. Even a
self-reference points to the new object after copying.

```csharp
using System;
using UtilityVerse.Copy;

var original = new Node { Name = "root" };
original.Next = original;

var copy = original.DeepCopy();

Console.WriteLine(ReferenceEquals(original, copy));  // False
Console.WriteLine(ReferenceEquals(copy, copy.Next)); // True

[DeepCopy]
public partial class Node
{
    public string Name { get; set; } = "";

    public Node? Next { get; set; }
}
```

| Deep copy | Shallow copy |
| :--- | :--- |
| `[DeepCopy]` or `IDeepCopy` → `DeepCopy()` | `[ShallowCopy]` or `IShallowCopy` → `ShallowCopy()` |
| Copies supported mutable state, preserving aliases and cycles. | Copies the object while sharing its reference fields, including arrays. |

Lists, dictionaries, queues, and stacks are supported within the documented
type constraints. Queues keep FIFO order; stacks keep LIFO order.

> **A deliberate boundary:** Deep copies default to **5 graph levels**, with the
> root at level 1. Use `[DeepCopy(depth: 10)]` or `[CopyDepth(10)]` with `IDeepCopy`
> to choose 1–100. Invalid configuration warns and falls back to 5. Unsupported
> shapes produce diagnostics; runtime depth and execution-stack guards can stop
> an unsafe copy.

**[Explore supported models, copy policies, and diagnostics →](src/UtilityVerse.Copy/README.md)**

## 🧭 EnumVerse

### Typed enums. Consistent names.

**EnumVerse 0.1.0** provides enum to string conversion using source generation.
[Release notes](src/Enum/UtilityVerse.Enum/README.md#release-010).

Use `[EnumVerse]` to generate enum/string conversions, nullable formatting, custom
names, flags parsing, and member-list methods. You can also place `[EnumVerse]` on one enum-valued DTO
property to register a type from another package. Register each enum type once per
assembly; nullable enum properties register the same underlying type. Install
**[UtilityVerse.Enum on NuGet](https://www.nuget.org/packages/UtilityVerse.Enum/)**.

```csharp
using System;
using UtilityVerse.Enum;

var status = "in-progress".ToOrderStatus();
Console.WriteLine(status.ToStr()); // in-progress
Console.WriteLine(OrderStatus.ToList().Count); // 2 value/name entries
Console.WriteLine(OrderStatus.ToNamesList()[1]); // in-progress
Console.WriteLine(OrderStatus.ToValuesList()[1]); // Active

[EnumVerse]
public enum OrderStatus
{
    Pending,

    [EnumVerseName("in-progress")]
    Active
}
```

The enum-qualified list methods need C# 14+, even when targeting an older .NET
runtime. Set `LangVersion` to `14.0` in the consuming project when needed. With an
older compiler, call the same methods on `OrderStatusEnumVerseExtensions` instead.
Each call returns a cached read-only list; all generated methods live in that one
class and generated file.

When enums from different namespaces or packages share a name, register them with
distinct `Alias` values, such as `[EnumVerse(Alias = "SalesStatus")]`, to generate
`SalesStatusEnumVerseExtensions`; parsing remains `ToStatus()` and `TryToStatus()`.
Use class-qualified parsing calls when namespaces expose the same enum name. See the
[same-named external enum example](src/Enum/UtilityVerse.Enum/examples.md#23-alias-for-same-named-enums-from-different-assemblies).

**[EnumVerse guide →](src/Enum/UtilityVerse.Enum/README.md)** ·
[Complete examples](src/Enum/UtilityVerse.Enum/examples.md)

## Everyday helpers

### Keep the small things small.

Extensions live in `UtilityVerse.Extensions`; static helpers live on
`UtilityVerse.Utility`. Helpers that use the result convention expose `Result`,
`HasError`, and `Error` so callers can handle failures explicitly.

```csharp
using System;
using UtilityVerse.Extensions;

var result = new[] { 10, 20, 30 }.ToStr(", ");

Console.WriteLine(result.HasError ? result.Error : result.Result);
// 10, 20, 30
```

**[Browse the core guide →](src/UtilityVerse/nuget.md)** ·
[Read the migration notes](src/UtilityVerse/breaking-changes.md)

## Runnable examples

### Start with code you can run.

Each published package includes an `examples.md` with complete C# programs.
XML documentation ships beside its assemblies for IDEs and coding tools.
Package verification compiles and runs those examples against freshly installed
packages on .NET 8 and .NET 11.

| Everyday work | Object graphs | HTTP tests | Enum conversions |
| :--- | :--- | :--- | :--- |
| [Strings, collections, dates, JSON, retries, and pagination](src/UtilityVerse/examples.md) | [Copy modes, cycles, containers, policies, and depth](src/UtilityVerse.Copy/examples.md) | [Build HTTP requests for tests](src/UtilityVerse.ASPNET/examples.md) | [Names, aliases, flags, failures, and member lists](src/Enum/UtilityVerse.Enum/examples.md) |

[Enum benchmark measurements on .NET 11](benchmarks/Enum/README.md) compare generated
conversions with the standard runtime APIs, including time and allocations.

Working on result types? See the [Shared repository examples](src/UtilityVerse.Shared/examples.md).

## Build and contribute

### Make the toolkit more useful.

Repository development uses **.NET SDK 11.0.100**, selected by `global.json`.

```sh
./scripts/build.sh
bash scripts/verify-packages.sh
```

The build script cleans outputs, formats changed C# files, restores, builds, and
tests. On Windows, use `scripts/build.ps1`. Package verification checks Release
packages, fresh consumers, bundled Shared assemblies, examples, package artwork, and Copy/Enum diagnostics.

Discuss a contribution in an issue, branch from `development`, and target your PR
at `development`. Publishing runs from `master` through NuGet Trusted Publishing;
only new package versions are uploaded.

**[Contribution and publishing guide →](CONTRIBUTING.md)**

---

UtilityVerse · Less boilerplate. More building.
