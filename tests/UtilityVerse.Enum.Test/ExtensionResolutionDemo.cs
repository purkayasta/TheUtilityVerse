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

            var sales = "Ready".ToSalesStatus();
            var shipping = "Ready".ToStatus();

            if (sales != Sales.Status.Ready || shipping != Shipping.Status.Ready ||
                !"Ready".TryToSalesStatus(out var parsedSales) || parsedSales != sales ||
                !"Ready".TryToStatus(out var parsedShipping) || parsedShipping != shipping)
            {
                throw new InvalidOperationException("Same-named enum parsing failed.");
            }
        }
    }
}
