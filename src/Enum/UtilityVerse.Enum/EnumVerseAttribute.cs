// ---------------------------------------------------------------
// Copyright (c) Pritom Purkayasta All rights reserved.
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System;

namespace UtilityVerse.Enum;

/// <summary>Generates conversions for an enum declaration or the enum type of a property.</summary>
[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Property, Inherited = false)]
public sealed class EnumVerseAttribute : Attribute
{
    /// <summary>Gets or sets the generated class and parsing method name prefix. Defaults to the enum's simple name.</summary>
    /// <remarks>
    /// For example, Alias = "SalesStatus" generates SalesStatusEnumVerseExtensions.
    /// Parsing methods use the same alias, such as ToSalesStatus and TryToSalesStatus.
    /// The alias does not change the enum type, member strings, or formatting methods.
    /// </remarks>
    public string? Alias { get; set; }
}

/// <summary>Replaces an enum member's conversion string.</summary>
[AttributeUsage(AttributeTargets.Field, Inherited = false)]
public sealed class EnumVerseNameAttribute : Attribute
{
    /// <summary>Creates a conversion name override.</summary>
    public EnumVerseNameAttribute(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    /// <summary>Gets the configured conversion string.</summary>
    public string Name { get; }
}
