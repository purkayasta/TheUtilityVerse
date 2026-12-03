// ---------------------------------------------------------------
// Copyright (c) Pritom Purkayasta All rights reserved.
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace UtilityVerse.Enum;

/// <summary>Generates concrete enum conversions without reflection or boxing.</summary>
[Generator]
public sealed class EnumGenerator : IIncrementalGenerator
{
    private static readonly DiagnosticDescriptor Invalid = new(
        "UVE001", "Unsupported enum conversion", "Cannot generate conversions for '{0}': {1}",
        "UtilityVerse.Enum", DiagnosticSeverity.Error, true,
        helpLinkUri: "https://github.com/purkayasta/TheUtilityVerse/blob/development/src/Enum/UtilityVerse.Enum/README.md#uve001");

    private static readonly DiagnosticDescriptor Collision = new(
        "UVE002", "Conflicting enum conversion", "Cannot generate conversions for '{0}': '{1}' conflicts with a generated declaration or signature; rename the conflicting declaration or use a distinct class Alias",
        "UtilityVerse.Enum", DiagnosticSeverity.Error, true,
        helpLinkUri: "https://github.com/purkayasta/TheUtilityVerse/blob/development/src/Enum/UtilityVerse.Enum/README.md#uve002");

    private static readonly DiagnosticDescriptor InvalidNameTarget = new(
        "UVE003", "Invalid enum name attribute target", "Apply EnumVerseName only to an enum member",
        "UtilityVerse.Enum", DiagnosticSeverity.Error, true,
        helpLinkUri: "https://github.com/purkayasta/TheUtilityVerse/blob/development/src/Enum/UtilityVerse.Enum/README.md#uve003");

    private static readonly DiagnosticDescriptor DuplicateRegistration = new(
        "UVE004", "Duplicate enum registration", "Register enum '{0}' only once per assembly, on its declaration or one property",
        "UtilityVerse.Enum", DiagnosticSeverity.Error, true,
        helpLinkUri: "https://github.com/purkayasta/TheUtilityVerse/blob/development/src/Enum/UtilityVerse.Enum/README.md#uve004");

    /// <summary>Registers enum discovery, validation, and source emission.</summary>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        // Inspect attributes directly to include field-targeted auto-properties.
        var invalidNameTargets = context.SyntaxProvider.CreateSyntaxProvider(
                static (node, _) => node is AttributeSyntax && node.Parent?.Parent is not EnumMemberDeclarationSyntax,
                static (syntax, cancellationToken) =>
                {
                    var constructor = syntax.SemanticModel.GetSymbolInfo(syntax.Node, cancellationToken).Symbol as IMethodSymbol;
                    return constructor?.ContainingType.ToDisplayString() == "UtilityVerse.Enum.EnumVerseNameAttribute"
                        ? (AttributeSyntax)syntax.Node
                        : null;
                })
            .Where(static attribute => attribute != null);

        context.RegisterSourceOutput(invalidNameTargets, static (output, attribute) =>
            output.ReportDiagnostic(Diagnostic.Create(InvalidNameTarget, attribute!.GetLocation())));

        // Include property-targeted attributes on positional record parameters.
        var registrations = context.SyntaxProvider.CreateSyntaxProvider(
                static (node, _) => node is AttributeSyntax &&
                    node.Parent?.Parent is BaseTypeDeclarationSyntax or BasePropertyDeclarationSyntax or ParameterSyntax,
                static (syntax, cancellationToken) =>
                {
                    var constructor = syntax.SemanticModel.GetSymbolInfo(syntax.Node, cancellationToken).Symbol as IMethodSymbol;
                    if (constructor?.ContainingType.ToDisplayString() != "UtilityVerse.Enum.EnumVerseAttribute")
                    {
                        return (Registration?)null;
                    }

                    var target = syntax.SemanticModel.GetDeclaredSymbol(syntax.Node.Parent!.Parent!, cancellationToken);
                    if (target is IParameterSymbol parameter)
                    {
                        target = parameter.ContainingType.GetMembers(parameter.Name).OfType<IPropertySymbol>().FirstOrDefault();
                    }

                    var attribute = target?.GetAttributes().FirstOrDefault(item =>
                        item.AttributeClass?.ToDisplayString() == "UtilityVerse.Enum.EnumVerseAttribute");
                    return attribute?.ApplicationSyntaxReference?.SyntaxTree == syntax.Node.SyntaxTree &&
                        attribute.ApplicationSyntaxReference.Span == syntax.Node.Span
                        ? new Registration(target!, attribute)
                        : (Registration?)null;
                })
            .Where(static registration => registration.HasValue)
            .Select(static (registration, _) => registration!.Value)
            .Collect();

        var results = registrations.Combine(context.CompilationProvider)
            .SelectMany(static (input, cancellationToken) =>
            {
                var results = ImmutableArray.CreateBuilder<Generation>();
                foreach (var registration in input.Left)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    results.Add(Generate(registration, input.Left, input.Right));
                }

                return results.ToImmutable();
            });

        context.RegisterSourceOutput(results, static (output, result) =>
        {
            foreach (var diagnostic in result.Diagnostics)
            {
                output.ReportDiagnostic(diagnostic);
            }
        });

        var sources = results.Where(static result => result.Text != null)
            .Select(static (result, _) => (result.HintName, Text: result.Text!))
            .WithTrackingName("EnumSources");

        context.RegisterSourceOutput(sources, static (output, source) =>
            output.AddSource(source.HintName, SourceText.From(source.Text, Encoding.UTF8)));
    }

    private static Generation Generate(Registration registration, ImmutableArray<Registration> registrations, Compilation compilation)
    {
        var diagnostics = new List<Diagnostic>();
        var symbol = registration.EnumType;
        if (symbol == null)
        {
            diagnostics.Add(Diagnostic.Create(Invalid, registration.Target.Locations.FirstOrDefault(), registration.Target.Name,
                "apply EnumVerse to an enum declaration or a property whose type is an enum or nullable enum"));
            return new Generation(string.Empty, null, diagnostics);
        }

        Location? SourceLocation(ISymbol target) => target.Locations.FirstOrDefault(location => location.IsInSource)
            ?? registration.Target.Locations.FirstOrDefault();
        void Reject(ISymbol location, string reason) => diagnostics.Add(
            Diagnostic.Create(Invalid, SourceLocation(location), symbol.Name, reason));

        var isPublic = true;
        for (var owner = symbol; owner != null; owner = owner.ContainingType)
        {
            if (owner.IsFileLocal || owner.Arity != 0 ||
                (owner.DeclaredAccessibility != Accessibility.Public &&
                 owner.DeclaredAccessibility != Accessibility.Internal &&
                 owner.DeclaredAccessibility != Accessibility.ProtectedOrInternal))
            {
                Reject(owner, "use a public or internal enum accessible outside non-generic containing types");
            }

            isPublic &= owner.DeclaredAccessibility == Accessibility.Public;
        }

        if (!compilation.IsSymbolAccessibleWithin(symbol, compilation.Assembly))
        {
            Reject(symbol, "the enum must be accessible from the consuming assembly");
        }

        var stem = symbol.Name;
        var classStem = GetClassStem(registration);
        if (!SyntaxFacts.IsValidIdentifier(classStem) || classStem.StartsWith("@", StringComparison.Ordinal))
        {
            Reject(symbol, "Alias must be a nonempty C# identifier");
        }

        var flags = symbol.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.FlagsAttribute");
        var members = new List<EnumMember>();
        foreach (var field in symbol.GetMembers().OfType<IFieldSymbol>().Where(field => field.HasConstantValue))
        {
            var attribute = field.GetAttributes().FirstOrDefault(item =>
                item.AttributeClass?.ToDisplayString() == "UtilityVerse.Enum.EnumVerseNameAttribute");
            var name = attribute == null ? field.Name : attribute.ConstructorArguments.FirstOrDefault().Value as string;
            if (name == null || (flags && (name.Contains(",") || name.Trim() != name || name.Length == 0)))
            {
                Reject(field, "use a non-null string; flags names must be nonempty, have no commas, and have no surrounding whitespace");
                continue;
            }

            var bits = GetBits(field.ConstantValue!);
            if (members.Any(member => member.Text == name && member.Bits != bits))
            {
                Reject(field, "conversion strings must be unique across distinct values");
            }

            var obsolete = field.GetAttributes().Any(item =>
                item.AttributeClass?.ToDisplayString() == "System.ObsoleteAttribute");
            members.Add(new EnumMember(field.Name, name, bits, attribute != null, obsolete));
        }

        var className = classStem + "EnumVerseExtensions";
        void Conflict(ISymbol other) => diagnostics.Add(Diagnostic.Create(
            Collision, SourceLocation(other), symbol.Name, other.ToDisplayString()));

        for (var owner = compilation.GetSpecialType(SpecialType.System_String); owner != null; owner = owner.BaseType)
        {
            foreach (var method in owner.GetMembers("To" + stem).OfType<IMethodSymbol>())
            {
                if (!method.IsStatic && method.Arity == 0 &&
                    method.DeclaredAccessibility == Accessibility.Public &&
                    method.Parameters.All(parameter => parameter.IsOptional || parameter.IsParams))
                {
                    Conflict(method);
                }
            }
        }

        foreach (var other in compilation.GetCompilationNamespace(symbol.ContainingNamespace)!.GetMembers(className))
        {
            if (other is not INamedTypeSymbol namedType || (namedType.Arity == 0 && !namedType.IsFileLocal))
            {
                Conflict(other);
            }
        }

        foreach (var other in registrations)
        {
            if (other.EnumType == null || SymbolEqualityComparer.Default.Equals(other.Target, registration.Target))
            {
                continue;
            }

            if (SymbolEqualityComparer.Default.Equals(other.EnumType, symbol))
            {
                diagnostics.Add(Diagnostic.Create(DuplicateRegistration, SourceLocation(registration.Target), symbol.ToDisplayString()));
                return new Generation(string.Empty, null, diagnostics);
            }

            var sameNamespace = other.EnumType.ContainingNamespace.ToDisplayString() == symbol.ContainingNamespace.ToDisplayString();
            if (sameNamespace && GetClassStem(other) == classStem)
            {
                Conflict(other.Target);
            }
        }

        foreach (var method in compilation.GetSymbolsWithName(
            name => name == "ToStr" || name == "TryToStr" || name == "To" + stem || name == "TryTo" + stem,
            SymbolFilter.Member).OfType<IMethodSymbol>())
        {
            if (method.IsExtensionMethod && method.Arity == 0 && Conflicts(method, symbol, stem))
            {
                Conflict(method);
            }
        }

        var hint = symbol.ToDisplayString().Replace("@", string.Empty) + "EnumVerseExtensions.g.cs";
        // Roslyn 4.11 has no CSharp14 enum member; newer compiler hosts expose its numeric value.
        // Extension members cannot have the same name as their receiver type.
        var useExtensionBlocks = (int)((CSharpCompilation)compilation).LanguageVersion >= 1400 &&
            symbol.Name is not ("ToList" or "ToValuesList" or "ToNamesList" or "ToStr" or "TryToStr");
        return new Generation(hint, diagnostics.Count == 0
            ? EnumEmitter.Emit(symbol, members, stem, className, flags, isPublic, useExtensionBlocks)
            : null, diagnostics);
    }

    private static bool Conflicts(IMethodSymbol method, INamedTypeSymbol symbol, string stem)
    {
        var parameters = method.Parameters;
        if (parameters.Length == 0 || parameters[0].RefKind != RefKind.None)
        {
            return false;
        }

        bool Is(int index, SpecialType type, RefKind refKind = RefKind.None) =>
            parameters.Length > index && parameters[index].Type.SpecialType == type && parameters[index].RefKind == refKind;

        if (SymbolEqualityComparer.Default.Equals(GetEnumType(parameters[0].Type), symbol))
        {
            return (method.Name == "ToStr" && parameters.Length == 1) ||
                (method.Name == "TryToStr" && parameters.Length == 2 && Is(1, SpecialType.System_String, RefKind.Out));
        }

        if (!Is(0, SpecialType.System_String))
        {
            return false;
        }

        return (method.Name == "To" + stem && parameters.Length == 2 && Is(1, SpecialType.System_Boolean)) ||
            (method.Name == "TryTo" + stem && parameters.Length == 3 &&
             SymbolEqualityComparer.Default.Equals(parameters[1].Type, symbol) && parameters[1].RefKind == RefKind.Out &&
             Is(2, SpecialType.System_Boolean));
    }

    private static string GetClassStem(Registration registration)
    {
        var option = registration.Attribute.NamedArguments.FirstOrDefault(pair => pair.Key == "Alias");
        return option.Key == null ? registration.EnumType!.Name : option.Value.Value as string ?? "";
    }

    private static INamedTypeSymbol? GetEnumType(ITypeSymbol? type)
    {
        if (type is INamedTypeSymbol namedType &&
            namedType.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T)
        {
            type = namedType.TypeArguments[0];
        }

        return type?.TypeKind == TypeKind.Enum ? (INamedTypeSymbol)type : null;
    }

    private static ulong GetBits(object value) => value switch
    {
        sbyte number => unchecked((byte)number),
        short number => unchecked((ushort)number),
        int number => unchecked((uint)number),
        long number => unchecked((ulong)number),
        _ => Convert.ToUInt64(value, CultureInfo.InvariantCulture),
    };

    private readonly struct Registration
    {
        public Registration(ISymbol target, AttributeData attribute)
        {
            Target = target;
            Attribute = attribute;
            var type = target is IPropertySymbol property ? property.Type : target as INamedTypeSymbol;
            EnumType = GetEnumType(type);
        }

        public ISymbol Target { get; }

        public AttributeData Attribute { get; }

        public INamedTypeSymbol? EnumType { get; }
    }

    private sealed class Generation
    {
        public Generation(string hintName, string? text, List<Diagnostic> diagnostics)
        {
            HintName = hintName;
            Text = text;
            Diagnostics = diagnostics;
        }

        public string HintName { get; }

        public string? Text { get; }

        public List<Diagnostic> Diagnostics { get; }
    }
}

internal sealed class EnumMember
{
    public EnumMember(string name, string text, ulong bits, bool customName, bool obsolete)
    {
        Name = name;
        Text = text;
        Bits = bits;
        CustomName = customName;
        Obsolete = obsolete;
    }

    public string Name { get; }

    public string Text { get; }

    public ulong Bits { get; }

    public bool CustomName { get; }

    public bool Obsolete { get; }
}
