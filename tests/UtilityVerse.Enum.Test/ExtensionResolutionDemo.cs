// ---------------------------------------------------------------
// Copyright (c) Pritom Purkayasta All rights reserved.
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using EnumVerseNamingDemo.Sales;
using EnumVerseNamingDemo.Shipping;

namespace EnumVerseNamingDemo.BothImported
{

    internal static class ExtensionResolutionDemo
    {
        public static void Run()
        {
            var a = Sales.Status.Ready.ToStr();
            var b = Shipping.Status.Ready.ToStr();
        }
    }
}
