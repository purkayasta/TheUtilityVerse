// ---------------------------------------------------------------
// Copyright (c) Pritom Purkayasta All rights reserved.
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using UtilityVerse.Enum;

EnumVerseNamingDemo.BothImported.ExtensionResolutionDemo.Run();

var status = "in-progress".ToOrderStatus();
if (status != OrderStatus.Active || status.ToStr() != "in-progress" ||
    !"DONE".TryToOrderStatus(out var done, ignoreCase: true) || done != OrderStatus.Done)
{
    throw new Exception("Enum conversion failed.");
}

var access = Access.Read | Access.Execute;
if (access.ToStr() != "Read, Execute" || "Read, Execute".ToAccess() != access)
{
    throw new Exception("Flags conversion failed.");
}

var schedule = new ScheduleDto { Day = "Friday".ToDayOfWeek() };
if (schedule.Day != DayOfWeek.Friday || schedule.Day.ToStr() != "Friday")
{
    throw new Exception("Property enum registration failed.");
}

OrderStatus? optionalStatus = null;
var missingSchedule = new ScheduleDto();
if (optionalStatus.ToStr() is not null || optionalStatus.TryToStr(out var optionalText) ||
    optionalText != string.Empty || missingSchedule.Day.ToStr() is not null ||
    missingSchedule.Day.TryToStr(out optionalText) || optionalText != string.Empty)
{
    throw new Exception("Nullable enum formatting must preserve null.");
}

optionalStatus = OrderStatus.Active;
Access? optionalAccess = access;
if (optionalStatus.ToStr() != "in-progress" ||
    !optionalStatus.TryToStr(out optionalText) || optionalText != "in-progress" ||
    optionalAccess.ToStr() != "Read, Execute")
{
    throw new Exception("Present nullable values must use the existing formatting rules.");
}

Console.WriteLine(schedule.Day.ToStr());
Console.WriteLine(status.ToStr());
Console.WriteLine(access.ToStr());
var entries = OrderStatus.ToList();
var values = OrderStatus.ToValuesList();
var names = OrderStatus.ToNamesList();
if (entries.Count != 3 || entries[1].Value != OrderStatus.Active || entries[1].Name != "in-progress" ||
    values[1] != OrderStatus.Active || names[1] != "in-progress")
{
    throw new Exception("Static enum extensions failed.");
}

ExpectReadOnly(entries);
ExpectReadOnly(values);
ExpectReadOnly(names);
if (!ReferenceEquals(entries, OrderStatus.ToList()) ||
    !ReferenceEquals(values, OrderStatus.ToValuesList()) ||
    !ReferenceEquals(names, OrderStatus.ToNamesList()) ||
    !ReferenceEquals(entries, OrderStatusEnumVerseExtensions.ToList()))
{
    throw new Exception("Read-only lists must be cached.");
}

if (Empty.ToList().Count != 0 || Aliased.ToList().Count != 2 ||
    Aliased.ToNamesList()[1] != "Alias" || Aliased.ToValuesList()[1] != Aliased.First ||
    NamedLikeMethodsEnumVerseExtensions.ToList().Count != 3 ||
    ToListEnumVerseExtensions.ToList().Count != 1)
{
    throw new Exception("Empty enums, aliases, or member-name collisions failed.");
}

foreach (var entry in OrderStatus.ToList())
{
    Console.WriteLine(entry.Name);
}

static void ExpectReadOnly<T>(IReadOnlyList<T> list)
{
    if (list is T[] || !((ICollection<T>)list).IsReadOnly)
    {
        throw new Exception("A mutable backing collection was exposed.");
    }

    try
    {
        ((IList<T>)list).Clear();
    }
    catch (NotSupportedException)
    {
        return;
    }

    throw new Exception("List mutation must be rejected.");
}

[EnumVerse]
public enum OrderStatus
{
    Pending,
    [EnumVerseName("in-progress")]
    Active,
    Done
}

[Flags, EnumVerse]
public enum Access
{
    None = 0,
    Read = 1,
    Write = 2,
    Execute = 4
}

[EnumVerse]
public enum Empty
{
}

[EnumVerse]
public enum Aliased
{
    First,
    Alias = First
}

[EnumVerse]
public enum NamedLikeMethods
{
    ToList,
    ToValuesList,
    ToNamesList
}

[EnumVerse]
public enum ToList
{
    First
}

public class ScheduleDto
{
    [EnumVerse(Alias = "Weekday")]
    public DayOfWeek? Day { get; set; }
}
