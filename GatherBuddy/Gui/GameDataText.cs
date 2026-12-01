using System;
using System.Globalization;
using System.Linq;
using GatherBuddy.Data;
using GatherBuddy.Enums;
using GatherBuddy.Structs;
using GatherBuddy.Time;

namespace GatherBuddy.Gui;

// GatherBuddy.GameData cannot reference Loc, so the English text it builds is translated here, where it is drawn.
// Each method returns exactly what the GameData method returns while the language is not tw.
internal static class GameDataText
{
    public static string PatchName(Patch patch)
        => Loc.T(patch.ToPatchName());

    public static string UmbralWeatherName(UmbralNodes.UmbralWeatherType weather) => weather switch
    {
        UmbralNodes.UmbralWeatherType.UmbralFlare => Loc.T("Umbral Flare"),
        UmbralNodes.UmbralWeatherType.UmbralDuststorms => Loc.T("Umbral Duststorms"),
        UmbralNodes.UmbralWeatherType.UmbralLevin => Loc.T("Umbral Levin"),
        UmbralNodes.UmbralWeatherType.UmbralTempest => Loc.T("Umbral Tempest"),
        _ => weather.ToString(),
    };

    // Bait.Unknown and a bait read from item row 0 carry the English "Unknown".
    public static string BaitName(Bait bait)
        => bait.Id == 0 ? Loc.T(bait.Name) : bait.Name;

    // TimeInterval.DurationString with translated long forms; the short forms are unchanged.
    public static string Duration(TimeStamp a, TimeStamp b, bool shortString)
    {
        if (shortString)
            return TimeInterval.DurationString(a, b, true);

        (a, b) = a < b ? (a, b) : (b, a);
        var tmp = new TimeStamp(b - a).RoundToSecond();
        return tmp.Time switch
        {
            > RealTime.MillisecondsPerDay => Loc.F("{0} Days",
                ((float)tmp.Time / RealTime.MillisecondsPerDay).ToString("F2", CultureInfo.InvariantCulture)),
            > RealTime.MillisecondsPerHour => Loc.F("{0:D2}:{1:D2} Hours",   tmp.TotalHours,   tmp.CurrentMinute),
            _                              => Loc.F("{0:D2}:{1:D2} Minutes", tmp.TotalMinutes, tmp.CurrentSecond),
        };
    }

    public static string Duration(TimeInterval interval)
        => Duration(interval.Start, interval.End, false);

    // TimeInterval.ToTimeString with translated text.
    public static bool ToTimeString(TimeInterval interval, TimeStamp now, bool shortString, out string timeString)
    {
        var active = interval.ToTimeString(now, shortString, out timeString);
        if (interval == TimeInterval.Always || interval == TimeInterval.Never || interval == TimeInterval.Invalid)
            timeString = Loc.T(timeString);
        else if (interval.Start < now)
            timeString = interval.End < now ? Loc.T(timeString) : Duration(interval.End, now, shortString);
        else
            timeString = Duration(interval.Start, now, shortString);
        return active;
    }

    // BitfieldUptime.PrintHours(): the simple form carries the same hours without English.
    public static string Hours(BitfieldUptime uptime)
    {
        var simple = uptime.PrintHours(true, "|");
        if (simple.Length == 0)
            return simple;

        var ranges = simple.Split('|').Select(range =>
        {
            var hours = range.Split('-');
            return Loc.F("{0:D2}:00 - {1:D2}:00 ET", int.Parse(hours[0], CultureInfo.InvariantCulture),
                int.Parse(hours[1], CultureInfo.InvariantCulture));
        }).ToArray();
        return ranges.Length == 1
            ? ranges[0]
            : string.Join(", ", ranges[..^1]) + Loc.T(" and ") + ranges[^1];
    }

    // RepeatingInterval.PrintHours(): the simple form is "HH:MM-HH:MM".
    public static string Hours(RepeatingInterval interval)
    {
        var times = interval.PrintHours(true).Split('-');
        return Loc.F("{0} - {1} ET", times[0], times[1]);
    }
}
