#!/usr/bin/env bash
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
scratch="$(mktemp -d "${TMPDIR:-/tmp}/utilityverse-packages.XXXXXX")"
packages="$scratch/packages"
trap 'rm -rf "$scratch"' EXIT

dotnet pack "$root/UtilityVerse.slnx" --no-restore -c Release -o "$packages"

# Verify the Enum gallery readme and artwork from the archive that will be published.
enum_package="$packages/UtilityVerse.Enum.0.1.0.nupkg"
enum_contents="$(unzip -Z1 "$enum_package")"
for asset in lib/netstandard2.0/UtilityVerse.Enum.dll analyzers/dotnet/cs/UtilityVerse.Enum.Generator.dll; do
    if ! printf '%s\n' "$enum_contents" | grep -Fx "$asset" > /dev/null; then
        echo "Missing Enum assembly: $asset"
        exit 1
    fi
done

if printf '%s\n' "$enum_contents" | grep -E '^(lib/[^/]+/UtilityVerse.Enum.Generator.dll|analyzers/dotnet/cs/UtilityVerse.Enum.dll)$' > /dev/null; then
    echo "Enum runtime and generator assemblies must remain separate."
    exit 1
fi

unzip -p "$enum_package" UtilityVerse.Enum.nuspec > "$scratch/enum.nuspec"
if grep -E 'dependency id="(Microsoft.CodeAnalysis[^\"]*|UtilityVerse.Enum.Generator)"' "$scratch/enum.nuspec" > /dev/null; then
    echo "Enum must not expose compiler or generator dependencies to runtime consumers."
    exit 1
fi
for metadata in '<icon>enum.png</icon>' '<readme>nuget.md</readme>'; do
    if ! grep -F "$metadata" "$scratch/enum.nuspec" > /dev/null; then
        echo "Missing Enum package metadata: $metadata"
        exit 1
    fi
done

for asset in enum.png nuget.md README.md examples.md LICENSE.txt; do
    source="$root/src/Enum/UtilityVerse.Enum/$asset"
    if [ "$asset" = enum.png ]; then
        source="$root/src/Enum/UtilityVerse.Enum/Assets/enum.png"
    elif [ "$asset" = LICENSE.txt ]; then
        source="$root/LICENSE.txt"
    fi

    unzip -p "$enum_package" "$asset" > "$scratch/enum-$asset"
    cmp "$source" "$scratch/enum-$asset"
done

core_package="$packages/UtilityVerse.0.7.0.nupkg"
if unzip -p "$core_package" UtilityVerse.nuspec | grep 'dependency id="UtilityVerse.Shared"' > /dev/null; then
    echo "UtilityVerse must bundle Shared instead of requiring a separate package."
    exit 1
fi

core_contents="$(unzip -Z1 "$core_package")"
while IFS= read -r framework; do
    for extension in dll xml; do
        if ! printf '%s\n' "$core_contents" | grep -Fx "lib/$framework/UtilityVerse.Shared.$extension" > /dev/null; then
            echo "Missing bundled Shared $extension for $framework."
            exit 1
        fi
    done
done < <(printf '%s\n' "$core_contents" | sed -n 's@^lib/\([^/]*\)/UtilityVerse.dll$@\1@p')

if [ -e "$packages/UtilityVerse.Shared.1.0.0.nupkg" ]; then
    echo "Shared must not produce a standalone package."
    exit 1
fi

cat > "$scratch/NuGet.Config" <<EOF
<configuration>
  <packageSources>
    <clear />
    <add key="local" value="$packages" />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="local"><package pattern="UtilityVerse*" /></packageSource>
    <packageSource key="nuget.org"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
EOF

cat > "$scratch/Consumer.csproj" <<'EOF'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFrameworks>net8.0;net11.0</TargetFrameworks>
    <LangVersion>14.0</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
  <ItemGroup>
    <Compile Remove="enum-compatibility/**/*.cs" />
    <PackageReference Include="UtilityVerse" Version="0.7.0" />
    <PackageReference Include="UtilityVerse.Copy" Version="0.6.0" />
    <PackageReference Include="UtilityVerse.Enum" Version="0.1.0" />
    <PackageReference Include="UtilityVerse.ASPNET" Version="0.6.0" />
  </ItemGroup>
</Project>
EOF

cat > "$scratch/Program.cs" <<'EOF'
using UtilityVerse;
using UtilityVerse.Copy;
using UtilityVerse.Extensions;
using UtilityVerse.Enum;

var enumRuntime = typeof(EnumVerseAttribute).Assembly;
if (enumRuntime.GetTypes().Any(type => type.Name == "EnumGenerator") ||
    enumRuntime.GetReferencedAssemblies().Any(reference => reference.Name!.StartsWith("Microsoft.CodeAnalysis", StringComparison.Ordinal)) ||
    Directory.GetFiles(AppContext.BaseDirectory, "UtilityVerse.Enum.Generator.dll").Length != 0)
{
    throw new Exception("Enum runtime assembly must load independently of its compiler generator.");
}

if ("Legacy".ToPackagedLegacyState() != (PackagedLegacyState)(-128) ||
    ((PackagedLegacyState)(-128)).ToStr() != "Legacy" ||
    PackagedLegacyState.ToNamesList()[1] != "Legacy")
{
    throw new Exception("Packaged obsolete enum members must remain convertible.");
}

if ("Friday".ToDayOfWeek() != DayOfWeek.Friday || DayOfWeek.Friday.ToStr() != "Friday")
{
    throw new Exception("Packaged property registration failed.");
}

var calendar = new CalendarDto();
if (calendar.Day.ToStr() is not null || calendar.Day.TryToStr(out var missingDay) || missingDay != string.Empty)
{
    throw new Exception("Packaged nullable metadata formatting failed.");
}

calendar.Day = "Friday".ToDayOfWeek();
if (calendar.Day.ToStr() != "Friday")
{
    throw new Exception("Packaged nullable metadata parsing failed.");
}

if ("in-progress".ToPackagedStatus() != PackagedStatus.Active ||
    PackagedStatus.Active.ToStr() != "in-progress" ||
    (PackagedAccess.Read | PackagedAccess.Execute).ToStr() != "Read, Execute" ||
    "Read, Execute".ToPackagedAccess() != (PackagedAccess.Read | PackagedAccess.Execute) ||
    PackagedStatusEnumVerseExtensions.ToList().Count != 2)
{
    throw new Exception("Packaged enum conversions failed.");
}

var entries = PackagedStatus.ToList();
var names = PackagedStatus.ToNamesList();
var values = PackagedStatus.ToValuesList();
if (entries[1].Value != PackagedStatus.Active || names[1] != "in-progress" ||
    values[1] != PackagedStatus.Active)
{
    throw new Exception("Packaged static enum extensions failed.");
}

if (!ReferenceEquals(entries, PackagedStatus.ToList()) ||
    !ReferenceEquals(names, PackagedStatus.ToNamesList()) ||
    !ReferenceEquals(values, PackagedStatus.ToValuesList()))
{
    throw new Exception("Packaged lists must be cached.");
}

try
{
    ((IList<PackagedStatusEnumVerseExtensions.Entry>)entries).Clear();
    throw new Exception("Packaged lists must reject mutation.");
}
catch (NotSupportedException)
{
    // The installed collection must enforce read-only access, including through IList<T>.
}

var node = new Node { Id = 7 };
node.Next = node;
var copy = node.DeepCopy();
if (ReferenceEquals(copy, node) || !ReferenceEquals(copy.Next, copy) || copy.Id != 7)
    throw new Exception("Packaged generator did not preserve the graph.");
var shallow = new Shallow { Items = new[] { 1 } };
if (!ReferenceEquals(shallow.Items, shallow.ShallowCopy().Items))
    throw new Exception("Packaged shallow copy did not share references.");
if (new[] { 1, 2 }.ToStr(",").Result != "1,2" || Utility.AddRetry(() => 42) != 42)
    throw new Exception("Packaged core helpers failed.");
if (UtilityVerse.ASPNET.Utility.CreateHttpRequest("name", "value").Query["name"] != "value")
    throw new Exception("Packaged ASPNET helper failed.");
var stored = new StoredDerived();
stored.ReadBaseValues().Add(node);
stored.Values.Add(node);
var storedCopy = stored.DeepCopy();
if (storedCopy.Id != 2 || storedCopy.ReadBaseId() != 7 ||
    ReferenceEquals(storedCopy.Values, stored.Values) ||
    ReferenceEquals(storedCopy.ReadBaseValues(), stored.ReadBaseValues()) ||
    !ReferenceEquals(storedCopy.Values[0], storedCopy.ReadBaseValues()[0]) ||
    !ReferenceEquals(storedCopy.Values[0], storedCopy.Values[0].Next))
{
    throw new Exception("Packaged generator did not preserve virtual backing storage.");
}

var collectionNode = new CollectionNode { Id = 11, Label = "derived" };
collectionNode.Next = collectionNode;
var collectionItems = new List<CollectionNode> { collectionNode };
var covariantCopy = new CovariantHolder { Wide = collectionItems, Narrow = collectionItems }.DeepCopy();
var reverseCopy = new ReverseCovariantHolder { Wide = collectionItems, Narrow = collectionItems }.DeepCopy();
if (covariantCopy.Wide is not List<CollectionNode> ||
    !ReferenceEquals(covariantCopy.Wide, covariantCopy.Narrow) ||
    !ReferenceEquals(reverseCopy.Wide, reverseCopy.Narrow) ||
    ReferenceEquals(covariantCopy.Narrow, collectionItems) ||
    covariantCopy.Narrow![0].Label != "derived" ||
    !ReferenceEquals(covariantCopy.Narrow[0], covariantCopy.Narrow[0].Next))
{
    throw new Exception("Packaged generator did not preserve covariant collection aliases.");
}

#if NET9_0_OR_GREATER
var generic = new StoredGenericDerived<int>();
generic.ReadBaseValues().Add(7);
generic.Values.Add(2);
var genericCopy = generic.DeepCopy();
if (genericCopy.ReadBaseValues()[0] != 7 || genericCopy.Values[0] != 2 ||
    ReferenceEquals(genericCopy.Values, generic.Values))
{
    throw new Exception("Packaged generator did not preserve generic backing storage.");
}
#endif

var depthRoot = new DepthNode();
var depthTail = depthRoot;

for (var level = 1; level < 10; level++)
{
    depthTail.Next = new DepthNode();
    depthTail = depthTail.Next;
}

depthTail.Next = depthRoot;
new CopyContext().Copy(depthRoot);
((IDeepCopyable)depthRoot).Copy(new CopyContext());
var interfaceRoot = new InterfaceDepthNode();
interfaceRoot.Next = interfaceRoot;
interfaceRoot.DeepCopy();
interfaceRoot.Next = new InterfaceDepthNode();

try
{
    interfaceRoot.DeepCopy();
    throw new Exception("Packaged depth limit was not enforced.");
}
catch (NotSupportedException)
{
}

Console.WriteLine("Fresh-package consumer passed.");

[DeepCopy(depth: 10)]
public partial class DepthNode
{
    public DepthNode? Next { get; set; }
}

[CopyDepth(1)]
public partial class InterfaceDepthNode : IDeepCopy
{
    public InterfaceDepthNode? Next { get; set; }
}

[DeepCopy]
public partial class Node
{
    public int Id { get; set; }
    public Node? Next { get; set; }
}

[DeepCopy]
public partial class CollectionNode : Node
{
    public string? Label { get; set; }
}

[DeepCopy]
public partial class CovariantHolder
{
    public IEnumerable<Node>? Wide { get; set; }

    public List<CollectionNode>? Narrow { get; set; }
}

[DeepCopy]
public partial class ReverseCovariantHolder
{
    public List<CollectionNode>? Narrow { get; set; }

    public IEnumerable<Node>? Wide { get; set; }
}

[ShallowCopy]
public partial record Shallow
{
    public int[]? Items { get; init; }
}

[DeepCopy]
public partial class StoredBase
{
    public virtual int Id { get; init; } = 7;

    public virtual List<Node> Values { get; } = new();
}

[DeepCopy]
public partial class StoredDerived : StoredBase
{
    public override int Id { get; init; } = 2;

    public override List<Node> Values { get; } = new();

    public int ReadBaseId() => base.Id;

    public List<Node> ReadBaseValues() => base.Values;
}

#if NET9_0_OR_GREATER
[DeepCopy]
public partial class StoredGenericBase<T>
{
    public virtual List<T> Values { get; } = new();
}

[DeepCopy]
public partial class StoredGenericDerived<T> : StoredGenericBase<T>
{
    public override List<T> Values { get; } = new();

    public List<T> ReadBaseValues() => base.Values;
}
#endif

public class CalendarDto
{
    [EnumVerse(Alias = "PackagedWeekday")]
    public DayOfWeek? Day { get; set; }
}

[EnumVerse]
public enum PackagedStatus
{
    Pending,
    [EnumVerseName("in-progress")]
    Active
}

[EnumVerse]
public enum PackagedLegacyState : sbyte
{
    Ready,

    [Obsolete("Use Ready", true)]
    Legacy = -128
}

[Flags, EnumVerse]
public enum PackagedAccess
{
    Read = 1,
    Execute = 4
}

EOF

cp "$scratch/Program.cs" "$scratch/OriginalProgram.txt"

dotnet restore "$scratch/Consumer.csproj" --configfile "$scratch/NuGet.Config" --packages "$scratch/cache"
dotnet run --project "$scratch/Consumer.csproj" --no-restore -c Release -f net8.0
dotnet run --project "$scratch/Consumer.csproj" --no-restore -c Release -f net11.0

# Verify the installed documentation and execute every complete example program.
for package_name in UtilityVerse UtilityVerse.Shared UtilityVerse.ASPNET UtilityVerse.Copy UtilityVerse.Enum; do
    example_document="$scratch/$package_name.examples.md"
    package_source="$root/src/$package_name"

    if [ "$package_name" = "UtilityVerse.Enum" ]; then
        package_source="$root/src/Enum/$package_name"
    fi

    if [ "$package_name" = "UtilityVerse.Shared" ]; then
        cp "$package_source/examples.md" "$example_document"
    else
        package_archive=""

        for candidate in "$packages/$package_name."[0-9]*.nupkg; do
            package_archive="$candidate"
        done

        unzip -p "$package_archive" examples.md > "$example_document"
        cmp "$package_source/examples.md" "$example_document"

        if ! unzip -Z1 "$package_archive" | grep -E "^lib/[^/]+/$package_name\.xml$" > /dev/null; then
            echo "Missing XML method documentation in $package_name."
            exit 1
        fi
    fi

    if [ "$package_name" = "UtilityVerse.Enum" ]; then
        # Compile all public Enum snippets against the installed package, including the root overview.
        for document in README.md nuget.md; do
            printf '\n' >> "$example_document"
            unzip -p "$package_archive" "$document" >> "$example_document"
        done

        awk '/^## 🧭 EnumVerse$/ { active = 1; next } /^## / { active = 0 } active' \
            "$root/README.md" >> "$example_document"
    fi

    example_count="$(awk -v destination="$scratch" '
        /^```csharp$/ {
            count++
            active = 1
            next
        }
        /^```$/ {
            active = 0
            next
        }
        active {
            print > (destination "/example-" count ".txt")
        }
        END {
            print count + 0
        }
    ' "$example_document")"

    if [ "$example_count" -eq 0 ]; then
        echo "No runnable examples found for $package_name."
        exit 1
    fi

    for ((example_index = 1; example_index <= example_count; example_index++)); do
        cp "$scratch/example-$example_index.txt" "$scratch/Program.cs"
        echo "==> $package_name example $example_index/$example_count"
        dotnet run --project "$scratch/Consumer.csproj" --no-restore -c Release -f net8.0
        dotnet run --project "$scratch/Consumer.csproj" --no-restore -c Release -f net11.0
    done

done

# Compile the installed Enum package against its oldest standard contract and older runtimes.
mkdir -p "$scratch/enum-compatibility"
cat > "$scratch/enum-compatibility/EnumCompatibility.csproj" <<'EOF'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFrameworks>netstandard2.0;net461;net6.0;net8.0;net11.0</TargetFrameworks>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <CheckForOverflowUnderflow>true</CheckForOverflowUnderflow>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="UtilityVerse.Enum" Version="0.1.0" />
  </ItemGroup>
</Project>
EOF
cat > "$scratch/enum-compatibility/Enums.cs" <<'EOF'
using System;
using UtilityVerse.Enum;

namespace Compatibility
{
    [Flags, EnumVerse]
    public enum Bits : long
    {
        None = 0,
        Low = 1,
        High = long.MinValue
    }

    [EnumVerse]
    public enum State
    {
        Pending,
        [EnumVerseName("in-progress")]
        Active
    }

    public class CalendarDto
    {
        [EnumVerse(Alias = "CompatibilityWeekday")]
        public DayOfWeek? Day { get; set; }
    }

    public static class Consumer
    {
        public static string Format(Bits value) => value.ToStr();

        public static string? FormatNullable(Bits? value) => value.ToStr();

        public static bool TryFormatNullable(Bits? value, out string text) => value.TryToStr(out text);

        public static Bits Parse(string text) => text.ToBits();

        public static bool TryParse(string text, out State state) => text.TryToState(out state, true);

        public static int Count => StateEnumVerseExtensions.ToList().Count;

#if !ENUMVERSE_LEGACY_COMPILER
        public static int StaticCount => State.ToList().Count;

        public static string FirstName => State.ToNamesList()[0];

        public static State FirstValue => State.ToValuesList()[0];
#endif

        public static DayOfWeek ParseWeekday(string text) => text.ToDayOfWeek();
    }
}
EOF
dotnet restore "$scratch/enum-compatibility/EnumCompatibility.csproj" --configfile "$scratch/NuGet.Config" --packages "$scratch/cache"
dotnet build "$scratch/enum-compatibility/EnumCompatibility.csproj" --no-restore -c Release
dotnet build "$scratch/enum-compatibility/EnumCompatibility.csproj" --no-restore -c Release \
    -p:LangVersion=12.0 -p:DefineConstants=ENUMVERSE_LEGACY_COMPILER

# Diagnostic fixtures are compiled alongside the original consumer smoke test.
cp "$scratch/OriginalProgram.txt" "$scratch/Program.cs"
cat > "$scratch/Diagnostics.cs" <<'EOF'
using UtilityVerse.Copy;
using UtilityVerse.Enum;

[EnumVerse]
public enum DuplicateNames
{
    [EnumVerseName("same")]
    A,
    [EnumVerseName("same")]
    B
}

[EnumVerse]
public enum CollisionModel
{
    A
}

public class CollisionModelEnumVerseExtensions
{
}

public class DuplicateCalendarDto
{
    [EnumVerse]
    public DayOfWeek Day { get; set; }
}

public class InvalidPropertyRegistration
{
    [EnumVerse]
    public string Value { get; set; } = "";
}

public class InvalidEnumNameTarget
{
    [EnumVerseName("active")]
    public PackagedStatus Status;
}

[DeepCopy]
public class AttributeModel { }

public class MarkerModel : IDeepCopy { }

public class Unconfigured { }

[DeepCopy]
public partial class ParentModel
{
    public List<Unconfigured>? Children { get; set; }
}

[DeepCopy]
file partial class FileLocalModel { }

public partial class ShallowModel : IShallowCopy
{
    [CopyPolicy(CopyBehavior.Reset)]
    public int Value { get; set; }
}
EOF

sarif="$scratch/copy-diagnostics.sarif"
if diagnostic_output="$(dotnet build "$scratch/Consumer.csproj" --no-restore -c Release -f net11.0 \
    -p:WarningsNotAsErrors=UV005 -p:ErrorLog="$sarif" 2>&1)"; then
    echo "Expected analyzer errors from the installed Copy package."
    exit 1
fi

for expected in \
    "error UV001: Add 'partial' to the declaration of 'AttributeModel' to generate DeepCopy()" \
    "error UV001: Add 'partial' to the declaration of 'MarkerModel' to generate DeepCopy()" \
    "error UV002: Member 'Children' on 'ParentModel' needs deep-copy support for 'Unconfigured'" \
    "error UV004: Cannot generate a safe copy for 'FileLocalModel'" \
    "warning UV005:" \
    "error UVE001:" \
    "error UVE002:" \
    "error UVE003:" \
    "error UVE004:"; do
    if [[ "$diagnostic_output" != *"$expected"* ]]; then
        printf 'Missing diagnostic %s\n%s\n' "$expected" "$diagnostic_output"
        exit 1
    fi
done

test -s "$sarif"
sarif_content="$(< "$sarif")"
for rule in uv001 uv002 uv004 uv005 uve001 uve002 uve003 uve004; do
    if [[ "$sarif_content" != *"README.md#$rule"* ]]; then
        printf 'Missing help link for %s in the compiler SARIF log\n' "$rule"
        exit 1
    fi
done

echo "Fresh-package analyzer diagnostics passed."

mkdir -p "$root/artifacts/packages"
cp "$packages/"*.nupkg "$packages/"*.snupkg "$root/artifacts/packages/"
