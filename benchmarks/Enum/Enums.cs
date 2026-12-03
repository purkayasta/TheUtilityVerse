// ---------------------------------------------------------------
// Copyright (c) Pritom Purkayasta All rights reserved.
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using UtilityVerse.Enum;

namespace UtilityVerse.Enum.Benchmarks;

[EnumVerse]
public enum OrderStatus
{
    Pending,
    Processing,
    Completed,
    Cancelled
}

[Flags, EnumVerse]
public enum Access
{
    None = 0,
    Read = 1,
    Write = 2,
    Execute = 4
}
