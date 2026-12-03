// ---------------------------------------------------------------
// Copyright (c) Pritom Purkayasta All rights reserved.
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using UtilityVerse.Enum;

// Namespace imports make generated extension methods available alongside enum aliases.
namespace EnumVerseNamingDemo.Sales
{
    [EnumVerse(Alias = "SalesStatus")]
    internal enum Status
    {
        Ready
    }
}


namespace EnumVerseNamingDemo.Shipping
{
    [EnumVerse]
    internal enum Status
    {
        Ready
    }
}
