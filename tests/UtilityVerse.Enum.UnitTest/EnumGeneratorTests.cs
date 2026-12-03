// ---------------------------------------------------------------
// Copyright (c) Pritom Purkayasta All rights reserved.
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Reflection;
using System.Runtime.Loader;
using Basic.Reference.Assemblies;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace UtilityVerse.Enum.UnitTest;

public sealed class EnumGeneratorTests
{
    private static readonly CSharpParseOptions ParseOptions = new(LanguageVersion.Latest);

    private static readonly MetadataReference[] References =
    [
        .. Net100.References.All,
        MetadataReference.CreateFromFile(typeof(EnumVerseAttribute).Assembly.Location),
    ];

    [Fact]
    public void Generation_KeepsAllMembersInOneNamedFile_WithOlderCompilerSyntax()
    {
        var (_, _, result) = Generate("namespace Shop { [EnumVerse] public enum ToState { Pending } }");
        var source = Assert.Single(Assert.Single(result.Results).GeneratedSources);
        Assert.Equal("Shop.ToStateEnumVerseExtensions.g.cs", source.HintName);
        var text = source.SourceText.ToString();
        Assert.Contains("static class ToStateEnumVerseExtensions", text);
        Assert.Contains(" ToList()", text);
        Assert.Contains(" ToValuesList()", text);
        Assert.Contains(" ToNamesList()", text);
        Assert.Contains(" ToStr(this global::Shop.ToState value)", text);
        Assert.Contains(" ToToState(this string? text", text);
        Assert.DoesNotContain("extension(", text);
        Assert.Contains("public static global::System.Collections.Generic.IReadOnlyList<Entry> ToList()", text);
    }

    [Fact]
    public void Conversions_RespectNamesAliasesFailuresAndCollections()
    {
        Execute("""
            [EnumVerse]
            public enum OrderStatus
            {
                Pending,
                [EnumVerseName("in-progress")]
                Active,
                [EnumVerseName("active-alias")]
                Alias = Active,
                [EnumVerseName("12")]
                Numeric = 12,
                [EnumVerseName("")]
                Empty = 13,
                [EnumVerseName("quote\"\\\n")]
                Escaped = 14
            }
            """, """
            Check(OrderStatus.Active.ToStr() == "in-progress");
            Check(OrderStatus.Alias.ToStr() == "in-progress");
            Check("active-alias".ToOrderStatus() == OrderStatus.Active);
            Check("IN-PROGRESS".ToOrderStatus(ignoreCase: true) == OrderStatus.Active);
            Check("12".ToOrderStatus() == OrderStatus.Numeric);
            Check("".ToOrderStatus() == OrderStatus.Empty);
            Check("quote\"\\\n".ToOrderStatus() == OrderStatus.Escaped);
            Check(!"Active".TryToOrderStatus(out var failed) && failed == default);
            Check(!" Pending ".TryToOrderStatus(out failed));
            Check(!"1".TryToOrderStatus(out failed));
            Check(!"in-PROGRESS".TryToOrderStatus(out failed));
            Check(!((string?)null).TryToOrderStatus(out failed) && failed == default);
            Check(!((OrderStatus)99).TryToStr(out var text) && text == string.Empty);
            Throws<ArgumentNullException>(() => ((string?)null).ToOrderStatus());
            Throws<FormatException>(() => "bad".ToOrderStatus());
            Throws<ArgumentOutOfRangeException>(() => ((OrderStatus)99).ToStr());
            Check(OrderStatusEnumVerseExtensions.ToValuesList().Count == 6);
            Check(OrderStatusEnumVerseExtensions.ToNamesList()[2] == "active-alias");
            Check(OrderStatusEnumVerseExtensions.ToList()[2].Value == OrderStatus.Active);
            Check(OrderStatusEnumVerseExtensions.ToList()[2].Name == "active-alias");
            var entries = OrderStatusEnumVerseExtensions.ToList();
            var values = OrderStatusEnumVerseExtensions.ToValuesList();
            var names = OrderStatusEnumVerseExtensions.ToNamesList();
            Check(ReferenceEquals(entries, OrderStatusEnumVerseExtensions.ToList()));
            Check(ReferenceEquals(values, OrderStatusEnumVerseExtensions.ToValuesList()));
            Check(ReferenceEquals(names, OrderStatusEnumVerseExtensions.ToNamesList()));
            Check(entries is not OrderStatusEnumVerseExtensions.Entry[]);
            Check(values is not OrderStatus[]);
            Check(names is not string[]);
            Throws<NotSupportedException>(() => ((IList<OrderStatusEnumVerseExtensions.Entry>)entries).Clear());
            Throws<NotSupportedException>(() => ((IList<OrderStatus>)values)[0] = OrderStatus.Active);
            Throws<NotSupportedException>(() => ((IList<string>)names)[0] = "changed");
            Throws<NotSupportedException>(() => ((IList<OrderStatusEnumVerseExtensions.Entry>)entries).Add(entries[0]));
            Throws<NotSupportedException>(() => ((IList<OrderStatus>)values).RemoveAt(0));
            Throws<NotSupportedException>(() => ((IList<string>)names).Insert(0, "changed"));
            Throws<NotSupportedException>(() => ((System.Collections.IList)names)[0] = "changed");
            Check(OrderStatusEnumVerseExtensions.ToList().Count == 6);
            Check(OrderStatusEnumVerseExtensions.ToValuesList()[0] == OrderStatus.Pending);
            Check(OrderStatusEnumVerseExtensions.ToNamesList()[0] == "Pending");
            """);
    }

    [Fact]
    public void NullableFormatting_PreservesNullAndDelegatesPresentValues()
    {
        Execute("""
            [EnumVerse]
            public enum State
            {
                [EnumVerseName("in-progress")]
                Active = 1,
                Alias = Active
            }

            [Flags, EnumVerse]
            public enum Access : long
            {
                Low = 1,
                High = long.MinValue
            }
            """, """
            State? status = null;
            Check(status.ToStr() is null);
            Check(!status.TryToStr(out var text) && text == string.Empty);
            Check(StateEnumVerseExtensions.ToStr(status) is null);
            status = State.Alias;
            Check(status.ToStr() == "in-progress");
            Check(status.TryToStr(out text) && text == "in-progress");
            status = (State)99;
            Throws<ArgumentOutOfRangeException>(() => status.ToStr());
            Check(!status.TryToStr(out text) && text == string.Empty);
            Access? access = Access.Low | Access.High;
            Check(access.ToStr() == "Low, High");
            Check(access.TryToStr(out text) && text == "Low, High");
            access = null;
            Check(access.ToStr() is null);
            Check(!access.TryToStr(out text) && text == string.Empty);
            access = (Access)2;
            Check(!access.TryToStr(out text) && text == string.Empty);
            Throws<ArgumentOutOfRangeException>(() => access.ToStr());
            """);
    }

    [Theory]
    [InlineData("String")]
    [InlineData("Lower")]
    [InlineData("Upper")]
    [InlineData("LowerInvariant")]
    [InlineData("UpperInvariant")]
    [InlineData("CharArray")]
    public void Parsing_RejectsNamesShadowedByStringInstanceMethods(string name)
    {
        var (_, _, result) = Generate($"[EnumVerse] public enum {name} {{ Ready }}");
        Assert.Empty(result.GeneratedTrees);
        Assert.Contains(result.Diagnostics, diagnostic => diagnostic.Id == "UVE002");
    }

    [Fact]
    public void Alias_ChangesClassAndParsingMethods()
    {
        Execute("""
            [EnumVerse(Alias = "WorkflowState")]
            public enum Lower
            {
                Ready
            }
            """, """
            Check("Ready".ToWorkflowState() == Lower.Ready);
            Check("Ready".TryToWorkflowState(out var state) && state == Lower.Ready);
            Check(WorkflowStateEnumVerseExtensions.ToWorkflowState("Ready") == Lower.Ready);
            Check(WorkflowStateEnumVerseExtensions.ToStr(Lower.Ready) == "Ready");
            """);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ObsoleteMembers_PreserveConversionsAndListsWithoutObsoleteReferences(bool error)
    {
        var models = $$"""
            [Flags, EnumVerse]
            public enum State : sbyte
            {
                Ready = 1,

                [Obsolete("Use Ready", {{(error ? "true" : "false")}})]
                Legacy = -128,

                [Obsolete("Use Ready", {{(error ? "true" : "false")}})]
                [EnumVerseName("old-ready")]
                OldReady = Ready
            }
            """;
        var (driver, compilation, _) = Generate(models);
        driver.RunGeneratorsAndUpdateCompilation(compilation, out var generated, out _, TestContext.Current.CancellationToken);
        Assert.DoesNotContain(generated.GetDiagnostics(TestContext.Current.CancellationToken),
            diagnostic => diagnostic.Id is "CS0618" or "CS0619");

        Execute(models, """
            Check("Legacy".ToState() == (State)(-128));
            Check("old-ready".ToState() == State.Ready);
            Check(((State)(-128)).ToStr() == "Legacy");
            Check(((State)(-127)).ToStr() == "Ready, Legacy");
            Check(StateEnumVerseExtensions.ToList().Count == 3);
            Check(StateEnumVerseExtensions.ToValuesList()[1] == (State)(-128));
            Check(StateEnumVerseExtensions.ToNamesList()[2] == "old-ready");
            """);
    }

    [Fact]
    public void PropertyRegistration_PreservesObsoleteMetadataMembers()
    {
        var external = CompileExternal("""
            using System;

            namespace Vendor;

            public enum State : ulong
            {
                Ready,

                [Obsolete("Use Ready", true)]
                Legacy = ulong.MaxValue
            }
            """);
        Execute("""
            public class OrderDto
            {
                [EnumVerse]
                public Vendor.State Status { get; set; }
            }
            """, """
            Check(Vendor.StateEnumVerseExtensions.ToState("Legacy") == (Vendor.State)ulong.MaxValue);
            Check(Vendor.StateEnumVerseExtensions.ToStr((Vendor.State)ulong.MaxValue) == "Legacy");
            Check(Vendor.StateEnumVerseExtensions.ToNamesList()[1] == "Legacy");
            """, external);
    }

    [Fact]
    public void RuntimeAssembly_ContainsOnlyAttributesAndNoCompilerDependencies()
    {
        var assembly = typeof(EnumVerseAttribute).Assembly;
        Assert.All(assembly.GetExportedTypes(), type => Assert.True(typeof(Attribute).IsAssignableFrom(type)));
        Assert.DoesNotContain(assembly.GetReferencedAssemblies(), reference =>
            reference.Name!.StartsWith("Microsoft.CodeAnalysis", StringComparison.Ordinal));
        Assert.DoesNotContain(assembly.GetTypes(), type => type.Name == nameof(EnumGenerator));
    }

    [Fact]
    public void IgnoreCase_RejectsDistinctValuesButAllowsAliases()
    {
        Execute("""
            [EnumVerse(Alias = "State")]
            internal enum Status
            {
                Ready = 1,
                READY = 2,
                Done = 3,
                DONE = Done
            }
            """, """
            Check("Ready".ToState() == Status.Ready);
            Check("READY".ToState() == Status.READY);
            Check(!"Ready".TryToState(out var value, ignoreCase: true) && value == default);
            Throws<FormatException>(() => "ready".ToState(ignoreCase: true));
            Check("done".ToState(ignoreCase: true) == Status.Done);
            Check(Status.DONE.ToStr() == "Done");
            """);
    }

    [Fact]
    public void Flags_HandleCanonicalCombinationsAndInvalidTokens()
    {
        Execute("""
            [Flags, EnumVerse]
            public enum Access : sbyte
            {
                None = 0,
                Read = 1,
                ReadAlias = Read,
                Write = 2,
                Both = Read | Write,
                Execute = 4,
                High = -128
            }
            [Flags, EnumVerse]
            public enum NoZero
            {
                Bit = 1
            }
            """, """
            Check(Access.None.ToStr() == "None");
            Check(Access.Both.ToStr() == "Both");
            Check((Access.Read | Access.Execute).ToStr() == "Read, Execute");
            Check((Access.Read | Access.High).ToStr() == "Read, High");
            Check("Read, Write".ToAccess() == Access.Both);
            Check(" ReadAlias , EXECUTE , Read ".ToAccess(true) == (Access.Read | Access.Execute));
            Check("High, Read".ToAccess() == (Access.High | Access.Read));
            foreach (var text in new[] { "", " ", ",Read", "Read,", "Read,,Write", "Read,Unknown", "1", "read,Write" })
            {
                Check(!text.TryToAccess(out var value) && value == default);
                Throws<FormatException>(() => text.ToAccess());
            }

            Check(!((Access)8).TryToStr(out var failed) && failed == "");
            Check(!((NoZero)0).TryToStr(out failed) && failed == "");
            Check(AccessEnumVerseExtensions.ToValuesList().Count == 7);
            """);
    }

    [Fact]
    public void Flags_RejectAmbiguousCaseOnEveryToken()
    {
        Execute("""
            [Flags, EnumVerse]
            public enum Bits
            {
                A = 1,
                a = 2,
                B = 4
            }
            """, """
            Check("A,B".ToBits() == (Bits.A | Bits.B));
            Check(!"A,B".TryToBits(out var value, true) && value == default);
            Check(!"B,a".TryToBits(out value, true) && value == default);
            """);
    }

    [Theory]
    [InlineData("sbyte", "-128")]
    [InlineData("byte", "128")]
    [InlineData("short", "-32768")]
    [InlineData("ushort", "32768")]
    [InlineData("int", "-2147483648")]
    [InlineData("uint", "2147483648U")]
    [InlineData("long", "long.MinValue")]
    [InlineData("ulong", "9223372036854775808UL")]
    public void Flags_SupportAllUnderlyingTypesAndHighBits(string underlying, string high)
    {
        Execute($$"""
            [Flags, EnumVerse]
            public enum Bits : {{underlying}}
            {
                Low = 1,
                High = {{high}}
            }
            """, """
            var value = Bits.Low | Bits.High;
            Check(value.ToStr() == "Low, High");
            Check("High, Low".ToBits() == value);
            Check(Bits.High.ToStr() == "High");
            """);
    }

    [Fact]
    public void NestedEnumsAndKeywords_CompileWithEffectiveAccessibility()
    {
        Execute("""
            namespace Models
            {
                internal class Container
                {
                    [EnumVerse]
                    public enum @event
                    {
                        @class
                    }
                }
            }
            """, """
            Check(Models.eventEnumVerseExtensions.Toevent("class") == Models.Container.@event.@class);
            Check(Models.eventEnumVerseExtensions.ToStr(Models.Container.@event.@class) == "class");
            """);
    }

    [Fact]
    public void EmptyEnum_ReturnsFailureAndEmptyLists()
    {
        var (driver, compilation, _) = Generate("[EnumVerse] public enum Empty { }");
        driver.RunGeneratorsAndUpdateCompilation(compilation, out var generated, out _, TestContext.Current.CancellationToken);
        Assert.DoesNotContain(generated.GetDiagnostics(TestContext.Current.CancellationToken), diagnostic => diagnostic.Id == "CS1522");

        Execute("[EnumVerse] public enum Empty { }", """
            Check(!"".TryToEmpty(out var value) && value == default);
            Check(!((Empty)0).TryToStr(out var text) && text == "");
            Check(EmptyEnumVerseExtensions.ToList().Count == 0);
            Throws<NotSupportedException>(() => ((IList<EmptyEnumVerseExtensions.Entry>)EmptyEnumVerseExtensions.ToList()).Clear());
            Throws<NotSupportedException>(() => ((IList<Empty>)EmptyEnumVerseExtensions.ToValuesList()).Add(default));
            Throws<NotSupportedException>(() => ((IList<string>)EmptyEnumVerseExtensions.ToNamesList()).Add("new"));
            """);
    }

    [Theory]
    [InlineData("[EnumVerse] public class Holder { }")]
    [InlineData("public class Holder { [EnumVerse] public E Value; } public enum E { A }")]
    [InlineData("[EnumVerseName(\"value\")] public class Holder { }")]
    [InlineData("public class Holder { [EnumVerseName(\"value\")] public E Value { get; set; } } public enum E { A }")]
    [InlineData("[EnumVerseName(\"value\")] public enum E { A }")]
    public void AttributeTargets_RejectInvalidDeclarationsWithCompilerError(string source)
    {
        var (_, compilation, _) = Generate(source);
        Assert.Contains(compilation.GetDiagnostics(TestContext.Current.CancellationToken), diagnostic =>
            diagnostic.Id == "CS0592" && diagnostic.Severity == DiagnosticSeverity.Error);
    }

    [Theory]
    [InlineData("public class Holder { [EnumVerseName(\"value\")] public E Value; } public enum E { A }")]
    [InlineData("public struct Holder { [EnumVerseName(\"value\")] public int Value; }")]
    [InlineData("public class Holder { [EnumVerseName(\"value\")] public const int Value = 1; }")]
    [InlineData("public class Holder { [EnumVerseName(\"value\")] public E First, Second; } public enum E { A }")]
    [InlineData("public class Holder { [field: EnumVerseName(\"value\")] public E Value { get; set; } } public enum E { A }")]
    [InlineData("using Rename = UtilityVerse.Enum.EnumVerseNameAttribute; public class Holder { [Rename(\"value\")] public int Value; }")]
    public void NameAttribute_RejectsFieldsOutsideEnums(string source)
    {
        var (_, _, result) = Generate(source);
        Assert.NotEmpty(result.Diagnostics);
        Assert.All(result.Diagnostics, diagnostic =>
        {
            Assert.Equal("UVE003", diagnostic.Id);
            Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
            Assert.True(diagnostic.Location.IsInSource);
        });
        Assert.Empty(result.GeneratedTrees);
    }

    [Theory]
    [InlineData("[EnumVerse] public enum E { [EnumVerseName(\"same\")] A, [EnumVerseName(\"same\")] B }", "UVE001")]
    [InlineData("[Flags, EnumVerse] public enum E { [EnumVerseName(\"a,b\")] A }", "UVE001")]
    [InlineData("[Flags, EnumVerse] public enum E { [EnumVerseName(\" a\")] A }", "UVE001")]
    [InlineData("[Flags, EnumVerse] public enum E { [EnumVerseName(\"\")] A }", "UVE001")]
    [InlineData("[EnumVerse] public enum E { [EnumVerseName(null)] A }", "UVE001")]
    [InlineData("[EnumVerse(Alias = \"not-valid\")] public enum E { A }", "UVE001")]
    [InlineData("[EnumVerse(Alias = \"@State\")] public enum E { A }", "UVE001")]
    [InlineData("[EnumVerse(Alias = null)] public enum E { A }", "UVE001")]
    [InlineData("public class Owner<T> { [EnumVerse] public enum E { A } }", "UVE001")]
    [InlineData("public class Owner { [EnumVerse] private enum E { A } }", "UVE001")]
    [InlineData("[EnumVerse] file enum E { A }", "UVE001")]
    [InlineData("file class Owner { [EnumVerse] public enum E { A } }", "UVE001")]
    [InlineData("[EnumVerse] public enum E { A } public class EEnumVerseExtensions { }", "UVE002")]
    [InlineData("[EnumVerse] public enum E { A } public static class Other { public static string ToStr(this E value) => \"\"; }", "UVE002")]
    [InlineData("[EnumVerse] public enum E { A } public static class Other { public static string ToStr(this E? value) => \"\"; }", "UVE002")]
    [InlineData("[EnumVerse] public enum E { A } public static class Other { public static bool TryToStr(this E? value, out string text) { text = \"\"; return false; } }", "UVE002")]
    [InlineData("[EnumVerse] public enum E { A } public static class Other { public static bool TryToStr(this E value, out string text) { text = \"\"; return false; } }", "UVE002")]
    [InlineData("[EnumVerse] public enum E { A } public static class Other { public static E ToE(this string value, bool ignoreCase = false) => default; }", "UVE002")]
    [InlineData("[EnumVerse] public enum E { A } public static class Other { public static bool TryToE(this string value, out E result, bool ignoreCase = false) { result = default; return false; } }", "UVE002")]
    [InlineData("public class A { [EnumVerse] public enum E { A } } public class B { [EnumVerse] public enum E { A } }", "UVE002")]
    [InlineData("[EnumVerse(Alias = \"Same\")] public enum E { A } [EnumVerse(Alias = \"Same\")] public enum F { A }", "UVE002")]
    [InlineData("[EnumVerse(Alias = \"Lower\")] public enum E { A }", "UVE002")]
    [InlineData("[EnumVerse(Alias = \"State\")] public enum E { A } public static class Other { public static E ToState(this string value, bool ignoreCase = false) => default; }", "UVE002")]
    [InlineData("""
        [EnumVerse(Alias = "State")]
        public enum E
        {
            A
        }

        public static class Other
        {
            public static bool TryToState(this string value, out E result, bool ignoreCase = false)
            {
                result = default;
                return false;
            }
        }
        """, "UVE002")]
    public void InvalidModels_ReportDiagnosticAndSkipSource(string source, string id)
    {
        var (_, _, result) = Generate(source);
        Assert.Contains(result.Diagnostics, diagnostic => diagnostic.Id == id && diagnostic.Location.IsInSource);
        Assert.Empty(result.GeneratedTrees);
    }

    [Fact]
    public void AliasesWithSameStringAndUnrelatedOverloads_AreValid()
    {
        Execute("""
            [EnumVerse]
            public enum E
            {
                [EnumVerseName("same")]
                A,
                [EnumVerseName("same")]
                B = A
            }
            public static class Other
            {
                public static string ToStr<T>(this E value) => "";

                public static string ToStr(this ref E value) => "";

                public static string ToStr(this E value, int option) => "";
            }
            """, """
            Check(EEnumVerseExtensions.ToE("same") == E.A);
            Check(EEnumVerseExtensions.ToStr(E.B) == "same");
            """);
    }

    [Fact]
    public void IncrementalGeneration_ReusesUnchangedOutputAndRegeneratesRenames()
    {
        const string source = "[EnumVerse] public enum E { A, [EnumVerseName(\"stable\")] B }";
        var (driver, compilation, result) = Generate(source);
        var original = result.GeneratedTrees.Single().ToString();
        var unrelated = compilation.AddSyntaxTrees(CSharpSyntaxTree.ParseText("public class Unrelated { }", ParseOptions, cancellationToken: TestContext.Current.CancellationToken));
        driver = driver.RunGenerators(unrelated, TestContext.Current.CancellationToken);
        var unchanged = driver.GetRunResult();
        Assert.Equal(original, unchanged.GeneratedTrees.Single().ToString());
        Assert.All(unchanged.Results.Single().TrackedSteps["EnumSources"].SelectMany(step => step.Outputs),
            output => Assert.Contains(output.Reason, new[] { IncrementalStepRunReason.Cached, IncrementalStepRunReason.Unchanged }));

        var renamed = compilation.ReplaceSyntaxTree(compilation.SyntaxTrees.Single(),
            CSharpSyntaxTree.ParseText(Prefix + source.Replace("{ A,", "{ Renamed,").Replace("] B", "] Changed"), ParseOptions, cancellationToken: TestContext.Current.CancellationToken));
        var changed = driver.RunGenerators(renamed, TestContext.Current.CancellationToken).GetRunResult().GeneratedTrees.Single().ToString();
        Assert.Contains("E.@Renamed", changed);
        Assert.Contains("nameof(global::E.@Renamed)", changed);
        Assert.Contains("E.@Changed", changed);
        Assert.Contains("\"stable\"", changed);
        Assert.DoesNotContain("E.@A", changed);
    }

    [Fact]
    public void IncrementalGeneration_UpdatesConfigurationAndCollisions()
    {
        const string source = "[EnumVerse] public enum E { A }";
        var (driver, compilation, _) = Generate(source);
        var configured = compilation.ReplaceSyntaxTree(compilation.SyntaxTrees.Single(),
            CSharpSyntaxTree.ParseText(Prefix + source.Replace("[EnumVerse]", "[EnumVerse(Alias = \"State\")]"),
                ParseOptions, cancellationToken: TestContext.Current.CancellationToken));
        driver = driver.RunGenerators(configured, TestContext.Current.CancellationToken);
        Assert.Contains("class StateEnumVerseExtensions", driver.GetRunResult().GeneratedTrees.Single().ToString());
        Assert.Contains("ToState(", driver.GetRunResult().GeneratedTrees.Single().ToString());
        Assert.DoesNotContain("ToE(", driver.GetRunResult().GeneratedTrees.Single().ToString());

        var conflicting = configured.AddSyntaxTrees(CSharpSyntaxTree.ParseText("public class StateEnumVerseExtensions { }",
            ParseOptions, cancellationToken: TestContext.Current.CancellationToken));
        driver = driver.RunGenerators(conflicting, TestContext.Current.CancellationToken);
        Assert.Empty(driver.GetRunResult().GeneratedTrees);
        Assert.Contains(driver.GetRunResult().Diagnostics, diagnostic => diagnostic.Id == "UVE002");

        driver = driver.RunGenerators(configured, TestContext.Current.CancellationToken);
        Assert.Empty(driver.GetRunResult().Diagnostics);
        Assert.Single(driver.GetRunResult().GeneratedTrees);
    }

    [Fact]
    public void DeclaredFormatting_DoesNotAllocateAfterInitialization()
    {
        Execute("[EnumVerse] public enum E { A, B }", """
            _ = EEnumVerseExtensions.ToValuesList();
            var checksum = 0;
            for (var index = 0; index < 10000; index++)
            {
                checksum += ((E)(index & 1)).ToStr().Length;
            }

            var before = GC.GetAllocatedBytesForCurrentThread();
            for (var index = 0; index < 10000; index++)
            {
                checksum += ((E)(index & 1)).ToStr().Length;
            }

            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Check(checksum == 20000);
            Check(allocated == 0);
            """);
    }

    [Fact]
    public void Declarations_AllowExistingExtensionsClassWithEnumVerseSuffix()
    {
        Execute("""
            [EnumVerse]
            public enum OrderStatus
            {
                Ready
            }

            public static class OrderStatusExtensions
            {
            }
            """, """
            Check(OrderStatusEnumVerseExtensions.ToStr(OrderStatus.Ready) == "Ready");
            Check(OrderStatusEnumVerseExtensions.ToList().Count == 1);
            """);
    }

    [Fact]
    public void Declarations_AllowGenericClassNamesAndExplicitDistinctStems()
    {
        Execute("""
            public class EEnumVerseExtensions<T>
            {
            }

            namespace First
            {
                [EnumVerse(Alias = "FirstE")]
                public enum E
                {
                    A
                }
            }

            namespace Second
            {
                [EnumVerse(Alias = "SecondE")]
                public enum E
                {
                    A
                }
            }
            """, """
            Check(First.FirstEEnumVerseExtensions.ToFirstE("A") == First.E.A);
            Check(Second.SecondEEnumVerseExtensions.ToSecondE("A") == Second.E.A);
            """);

        var (_, _, result) = Generate("[EnumVerse] public enum E { A } public class EEnumVerseExtensions<T> { }");
        Assert.Empty(result.Diagnostics);
        Assert.Single(result.GeneratedTrees);
    }

    [Fact]
    public void ClassAliases_ResolveNestedEnumClassCollisions()
    {
        Execute("""
            public class Sales
            {
                [EnumVerse(Alias = "SalesStatus")]
                public enum Status
                {
                    Ready
                }
            }

            public class Shipping
            {
                [EnumVerse(Alias = "ShippingStatus")]
                public enum Status
                {
                    Sent
                }
            }

            public class StatusEnumVerseExtensions
            {
            }
            """, """
            Check(SalesStatusEnumVerseExtensions.ToSalesStatus("Ready") == Sales.Status.Ready);
            Check(ShippingStatusEnumVerseExtensions.ToShippingStatus("Sent") == Shipping.Status.Sent);
            Check(ShippingStatusEnumVerseExtensions.TryToShippingStatus("Sent", out var status));
            Check(status == Shipping.Status.Sent);
            Check(Sales.Status.Ready.ToStr() == "Ready");
            Check(Shipping.Status.Sent.ToStr() == "Sent");
            """);
    }

    [Fact]
    public void Flags_DoNotDecomposeMultibitMembersAndAllowEmptyEnums()
    {
        Execute("""
            [Flags, EnumVerse]
            public enum Bits
            {
                Pair = 3,
                High = 4
            }

            [Flags, EnumVerse]
            public enum Empty
            {
            }
            """, """
            Check(Bits.Pair.ToStr() == "Pair");
            Check("Pair, High".ToBits() == (Bits.Pair | Bits.High));
            Check(!(Bits.Pair | Bits.High).TryToStr(out var text) && text == "");
            Check(!((Empty)0).TryToStr(out text));
            Check(!"".TryToEmpty(out var value) && value == default);
            """);
    }

    [Fact]
    public void OrdinaryEnums_PreserveExplicitWhitespace()
    {
        Execute("""
            [EnumVerse]
            public enum E
            {
                [EnumVerseName(" A ")]
                A
            }
            """, """
            Check(E.A.ToStr() == " A ");
            Check(" A ".ToE() == E.A);
            Check(!"A".TryToE(out var value) && value == default);
            """);
    }

    [Fact]
    public void ParsingStems_AllowSameNamesAcrossNamespaces()
    {
        var (_, _, result) = Generate("""
            namespace First
            {
                [EnumVerse]
                public enum E
                {
                    A
                }
            }

            namespace Second
            {
                [EnumVerse]
                public enum E
                {
                    A
                }
            }
            """);
        Assert.Equal(2, result.GeneratedTrees.Length);
        Assert.Empty(result.Diagnostics);
    }

    [Theory]
    [InlineData("State")]
    [InlineData("State?")]
    [InlineData("System.Nullable<State>")]
    public void PropertyRegistration_GeneratesConversionsWithConfiguredClass(string propertyType)
    {
        Execute($$"""
            public enum State
            {
                [EnumVerseName("in-progress")]
                Active,
                Done
            }

            public class OrderDto
            {
                [EnumVerse(Alias = "OrderState")]
                public {{propertyType}} Status { get; set; }
            }
            """, """
            var dto = new OrderDto { Status = "in-progress".ToOrderState() };
            Check(dto.Status == State.Active);
            Check(dto.Status.ToStr() == "in-progress");
            Check(OrderStateEnumVerseExtensions.ToList().Count == 2);
            """);
    }

    [Theory]
    [InlineData("int")]
    [InlineData("string")]
    [InlineData("int?")]
    [InlineData("E[]")]
    [InlineData("List<E>")]
    public void PropertyRegistration_RejectsNonEnumTypes(string propertyType)
    {
        var (_, _, result) = Generate($$"""
            public enum E
            {
                A
            }

            public class Holder
            {
                [EnumVerse]
                public {{propertyType}} Value { get; set; }
            }
            """);
        Assert.Contains(result.Diagnostics, diagnostic => diagnostic.Id == "UVE001" && diagnostic.Location.IsInSource);
        Assert.Empty(result.GeneratedTrees);
    }

    [Theory]
    [InlineData("State")]
    [InlineData("State?")]
    public void PropertyRegistration_SupportsPositionalRecordProperties(string propertyType)
    {
        Execute($$"""
            public enum State
            {
                Ready
            }

            public record OrderDto([property: EnumVerse] {{propertyType}} Status);
            """, """
            Check(new OrderDto("Ready".ToState()).Status.ToStr() == "Ready");
            """);
    }

    [Fact]
    public void PropertyRegistration_ReportsInvalidMetadataNamesAtRegistration()
    {
        var external = CompileExternal("""
            using UtilityVerse.Enum;

            namespace Vendor;
            public enum State
            {
                [EnumVerseName("same")]
                First,
                [EnumVerseName("same")]
                Second
            }
            """);
        var (_, _, result) = Generate("""
            public class OrderDto
            {
                [EnumVerse]
                public Vendor.State Status { get; set; }
            }
            """, MetadataReference.CreateFromImage(external));
        Assert.Contains(result.Diagnostics, diagnostic => diagnostic.Id == "UVE001" && diagnostic.Location.IsInSource);
        Assert.Empty(result.GeneratedTrees);
    }

    [Fact]
    public void PropertyRegistration_RejectsExtensionsAlreadyShippedByDependency()
    {
        var external = CompileExternal("""
            namespace Vendor;
            public enum State
            {
                Ready
            }

            public static class StateEnumVerseExtensions
            {
            }
            """);
        var (_, _, result) = Generate("""
            public class OrderDto
            {
                [EnumVerse]
                public Vendor.State Status { get; set; }
            }
            """, MetadataReference.CreateFromImage(external));
        Assert.Contains(result.Diagnostics, diagnostic => diagnostic.Id == "UVE002" && diagnostic.Location.IsInSource);
        Assert.Empty(result.GeneratedTrees);
    }

    [Theory]
    [InlineData("public enum E { A } public class Holder { [EnumVerse] public E First { get; set; } [EnumVerse] public E? Second { get; set; } }")]
    [InlineData("""
        [EnumVerse]
        public enum E
        {
            A
        }

        public class First
        {
            [EnumVerse]
            public E Value { get; set; }
        }
        """)]
    [InlineData("""
        public enum E
        {
            A
        }

        public class First
        {
            [EnumVerse]
            public E Value { get; set; }
        }

        public class Second
        {
            [EnumVerse]
            public E Value { get; set; }
        }
        """)]
    [InlineData("""
        public enum E
        {
            A
        }

        public class First
        {
            [EnumVerse]
            public E A { get; set; }

            [EnumVerse(Alias = "Other")]
            public E B { get; set; }
        }
        """)]
    public void PropertyRegistration_RejectsDuplicateRegistrations(string source)
    {
        var (_, _, result) = Generate(source);
        Assert.Equal(2, result.Diagnostics.Count(diagnostic => diagnostic.Id == "UVE004"));
        Assert.All(result.Diagnostics, diagnostic => Assert.True(diagnostic.Location.IsInSource));
        Assert.Empty(result.GeneratedTrees);
    }

    [Fact]
    public void PropertyRegistration_SupportsMetadataEnumsAliasesAndSignedFlags()
    {
        var external = CompileExternal("""
            using System;
            using UtilityVerse.Enum;

            namespace Vendor;

            [EnumVerse]
            public enum State
            {
                [EnumVerseName("in-progress")]
                Active = 1,
                Legacy = Active,
                Done = 2
            }

            [Flags]
            public enum Access : long
            {
                None = 0,
                Read = 1,
                High = long.MinValue
            }
            """);
        Execute("""
            public class OrderDto
            {
                [EnumVerse(Alias = "OrderState")]
                public Vendor.State Status { get; set; }

                [EnumVerse]
                public Vendor.Access Permissions { get; set; }
            }
            """, """
            Check(Vendor.OrderStateEnumVerseExtensions.ToOrderState("Legacy") == Vendor.State.Active);
            Check(Vendor.OrderStateEnumVerseExtensions.ToStr(Vendor.State.Legacy) == "in-progress");
            Check(Vendor.OrderStateEnumVerseExtensions.ToList().Count == 3);
            var permissions = Vendor.Access.Read | Vendor.Access.High;
            Check(Vendor.AccessEnumVerseExtensions.ToStr(permissions) == "Read, High");
            Check(Vendor.AccessEnumVerseExtensions.ToAccess("High, Read") == permissions);
            Check(typeof(Vendor.OrderStateEnumVerseExtensions).Assembly == typeof(OrderDto).Assembly);
            Check(typeof(Vendor.State).Assembly != typeof(OrderDto).Assembly);
            """, external);
    }

    [Fact]
    public void PropertyRegistration_AliasDistinguishesSameNamedEnumsFromDifferentAssemblies()
    {
        Execute("""
            using System.Threading;
            using System.Diagnostics;

            public class ThreadSnapshot
            {
                [EnumVerse(Alias = "ManagedThreadState")]
                public System.Threading.ThreadState Managed { get; set; }

                [EnumVerse(Alias = "ProcessThreadState")]
                public System.Diagnostics.ThreadState Process { get; set; }
            }
            """, """
            Check(typeof(System.Threading.ThreadState).Assembly != typeof(System.Diagnostics.ThreadState).Assembly);
            Check("Running".ToManagedThreadState() == System.Threading.ThreadState.Running);
            Check("Running".TryToManagedThreadState(out var managed) && managed == System.Threading.ThreadState.Running);
            Check("Wait".ToProcessThreadState() == System.Diagnostics.ThreadState.Wait);
            Check("Wait".TryToProcessThreadState(out var process) && process == System.Diagnostics.ThreadState.Wait);
            Check(System.Threading.ManagedThreadStateEnumVerseExtensions.ToStr(System.Threading.ThreadState.Running) == "Running");
            Check(System.Diagnostics.ProcessThreadStateEnumVerseExtensions.ToStr(System.Diagnostics.ThreadState.Wait) == "Wait");
            """);
    }

    [Fact]
    public void PropertyRegistration_RejectsDuplicateMetadataRegistrations()
    {
        var external = CompileExternal("""
            namespace Vendor;

            public enum State
            {
                Ready
            }
            """);
        var (_, _, result) = Generate("""
            public class OrderDto
            {
                [EnumVerse]
                public Vendor.State First { get; set; }

                [EnumVerse]
                public Vendor.State Second { get; set; }
            }
            """, MetadataReference.CreateFromImage(external));
        Assert.Equal(2, result.Diagnostics.Count(diagnostic => diagnostic.Id == "UVE004"));
        Assert.Empty(result.GeneratedTrees);
    }

    [Fact]
    public void PropertyRegistration_RejectsExistingConsumerClassForMetadataEnum()
    {
        var external = CompileExternal("""
            namespace Vendor;

            public enum State
            {
                Ready
            }
            """);
        var (_, _, result) = Generate("""
            public class OrderDto
            {
                [EnumVerse]
                public Vendor.State Status { get; set; }
            }

            namespace Vendor
            {
                public class StateEnumVerseExtensions
                {
                }
            }
            """, MetadataReference.CreateFromImage(external));
        Assert.Contains(result.Diagnostics, diagnostic => diagnostic.Id == "UVE002" && diagnostic.Location.IsInSource);
        Assert.Empty(result.GeneratedTrees);
    }

    [Fact]
    public void NullablePropertyRegistration_ReusesUnderlyingEnumOutput()
    {
        const string source = "public enum E { A } public class Holder { [EnumVerse] public E Value { get; set; } }";
        var (driver, compilation, result) = Generate(source);
        var original = result.GeneratedTrees.Single().ToString();
        var nullable = compilation.ReplaceSyntaxTree(compilation.SyntaxTrees.Single(),
            CSharpSyntaxTree.ParseText(Prefix + source.Replace("public E Value", "public E? Value"),
                ParseOptions, cancellationToken: TestContext.Current.CancellationToken));
        driver = driver.RunGenerators(nullable, TestContext.Current.CancellationToken);
        Assert.Empty(driver.GetRunResult().Diagnostics);
        Assert.Equal(original, driver.GetRunResult().GeneratedTrees.Single().ToString());
        Assert.All(driver.GetRunResult().Results.Single().TrackedSteps["EnumSources"].SelectMany(step => step.Outputs),
            output => Assert.Contains(output.Reason, new[] { IncrementalStepRunReason.Cached, IncrementalStepRunReason.Unchanged }));
    }

    [Fact]
    public void PropertyRegistration_UpdatesIncrementallyAfterTypeAndDuplicateChanges()
    {
        const string source = """
            public enum E
            {
                A
            }

            public enum F
            {
                B
            }

            public class Holder
            {
                [EnumVerse]
                public E Value { get; set; }
            }
            """;
        var (driver, compilation, _) = Generate(source);
        var unrelated = compilation.AddSyntaxTrees(CSharpSyntaxTree.ParseText("""
            public class Unrelated
            {
            }
            """, ParseOptions, cancellationToken: TestContext.Current.CancellationToken));
        driver = driver.RunGenerators(unrelated, TestContext.Current.CancellationToken);
        Assert.All(driver.GetRunResult().Results.Single().TrackedSteps["EnumSources"].SelectMany(step => step.Outputs),
            output => Assert.Contains(output.Reason, new[] { IncrementalStepRunReason.Cached, IncrementalStepRunReason.Unchanged }));

        var changed = compilation.ReplaceSyntaxTree(compilation.SyntaxTrees.Single(),
            CSharpSyntaxTree.ParseText(Prefix + source.Replace("public E Value", "public F Value"), ParseOptions, cancellationToken: TestContext.Current.CancellationToken));
        driver = driver.RunGenerators(changed, TestContext.Current.CancellationToken);
        Assert.Contains("FEnumVerseExtensions", driver.GetRunResult().GeneratedTrees.Single().ToString());

        var duplicate = changed.AddSyntaxTrees(CSharpSyntaxTree.ParseText(
            """
            public class Other
            {
                [UtilityVerse.Enum.EnumVerse]
                public F Value { get; set; }
            }
            """, ParseOptions, cancellationToken: TestContext.Current.CancellationToken));
        driver = driver.RunGenerators(duplicate, TestContext.Current.CancellationToken);
        Assert.Empty(driver.GetRunResult().GeneratedTrees);
        Assert.Contains(driver.GetRunResult().Diagnostics, diagnostic => diagnostic.Id == "UVE004");

        driver = driver.RunGenerators(changed, TestContext.Current.CancellationToken);
        Assert.Single(driver.GetRunResult().GeneratedTrees);
        Assert.Empty(driver.GetRunResult().Diagnostics);
    }

    private static byte[] CompileExternal(string source)
    {
        var compilation = CSharpCompilation.Create("VendorEnums",
            [CSharpSyntaxTree.ParseText(source, ParseOptions, cancellationToken: TestContext.Current.CancellationToken)], References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using var stream = new MemoryStream();
        var emit = compilation.Emit(stream, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(emit.Success, string.Join("\n", emit.Diagnostics));
        return stream.ToArray();
    }

    private const string Prefix = "using System; using System.Collections.Generic; using UtilityVerse.Enum;\n";

    private static (GeneratorDriver Driver, CSharpCompilation Compilation, GeneratorDriverRunResult Result) Generate(string source, MetadataReference? externalReference = null)
    {
        var compilation = CSharpCompilation.Create("EnumTests_" + Guid.NewGuid().ToString("N"),
            [CSharpSyntaxTree.ParseText(Prefix + source, ParseOptions, cancellationToken: TestContext.Current.CancellationToken)],
            externalReference == null ? References : References.Append(externalReference),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
                checkOverflow: true, nullableContextOptions: NullableContextOptions.Enable));
        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            [new EnumGenerator().AsSourceGenerator()], parseOptions: ParseOptions,
            driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));
        driver = driver.RunGenerators(compilation, TestContext.Current.CancellationToken);
        return (driver, compilation, driver.GetRunResult());
    }

    private static void Execute(string models, string checks, byte[]? externalAssembly = null)
    {
        var source = models + "\n" + $$"""
            public static class TestEntry
            {
                public static void Run()
                {
                    {{checks}}
                }

                private static void Check(bool condition)
                {
                    if (!condition)
                    {
                        throw new Exception("Runtime assertion failed.");
                    }
                }

                private static void Throws<T>(Action action) where T : Exception
                {
                    try
                    {
                        action();
                    }
                    catch (T)
                    {
                        return;
                    }

                    throw new Exception("Expected " + typeof(T).Name);
                }
            }
            """;
        var (driver, compilation, result) = Generate(source,
            externalAssembly == null ? null : MetadataReference.CreateFromImage(externalAssembly));
        Assert.Empty(result.Diagnostics);
        driver.RunGeneratorsAndUpdateCompilation(compilation, out var generated, out var diagnostics, TestContext.Current.CancellationToken);
        Assert.Empty(diagnostics);
        using var stream = new MemoryStream();
        var emit = generated.Emit(stream, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(emit.Success, string.Join("\n", emit.Diagnostics));
        var context = new AssemblyLoadContext("EnumTests", isCollectible: true);
        try
        {
            if (externalAssembly != null)
            {
                using var externalStream = new MemoryStream(externalAssembly);
                context.LoadFromStream(externalStream);
            }

            stream.Position = 0;
            var assembly = context.LoadFromStream(stream);
            assembly.GetType("TestEntry")!.GetMethod("Run")!.Invoke(null, null);
        }
        finally
        {
            context.Unload();
        }
    }
}
