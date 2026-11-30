using System;

namespace GatherBuddy.Config;

public enum ColorId
{
    AvailableItem,
    UpcomingItem,
    DependentAvailableFish,
    DependentUpcomingFish,
    DisabledText,
    WarningBg,
    ChangedLocationBg,
    HighlightText,
    AvailableBait,
    CustomFishData,

    FishTimerWeakTug,
    FishTimerStrongTug,
    FishTimerLegendaryTugPrecision,
    FishTimerLegendaryTugPowerful,
    FishTimerWeakTugUncaught,
    FishTimerStrongTugUncaught,
    FishTimerLegendaryTugPrecisionUncaught,
    FishTimerLegendaryTugPowerfulUncaught,
    FishTimerUnknown,
    FishTimerUnavailable,
    FishTimerBackground,
    FishTimerProgress,
    FishTimerMarkersBait,
    FishTimerMarkersAll,
    FishTimerText,
    FishTimerLureNoCatch,

    HeaderEorzeaTime,
    HeaderNextHour,
    HeaderWeather,

    WeatherTabCurrent,
    WeatherTabLast,
    WeatherTabHeaderCurrent,
    WeatherTabHeaderLast,

    SpearfishHelperBackgroundFish,
    SpearfishHelperBackgroundList,
    SpearfishHelperCenterLine,
    SpearfishHelperTextFish,

    GatherWindowBackground,
    GatherWindowText,
    GatherWindowAvailable,
    GatherWindowUpcoming,
}

public static class ColorIdExtensions
{
    // @formatter:off
    public static (uint DefaultColor, string Name, string Description) Data(this ColorId color)
        => color switch
        {
            ColorId.AvailableItem                          => (0xFF20B020, Loc.T("Interface Available Items"),                                      Loc.T("Items that are always or currently available.")),
            ColorId.UpcomingItem                           => (0xFF20B0A0, Loc.T("Interface Upcoming Items"),                                       Loc.T("Items that are not currently available.")),
            ColorId.DependentAvailableFish                 => (0xFFFF3030, Loc.T("Interface Dependent Available Fish"),                             Loc.T("Fish that are currently available based on their own conditions, but require intuition or mooches that have other requirements.")),
            ColorId.DependentUpcomingFish                  => (0xFFA020A0, Loc.T("Interface Dependent Upcoming Fish"),                              Loc.T("Fish that are not currently available based on their own conditions, but also require intuition or mooches that have other requirements.")),
            ColorId.DisabledText                           => (0xFF606060, Loc.T("Interface Disabled Text"),                                        Loc.T("Text for disabled objects in selectors.")),
            ColorId.WarningBg                              => (0xA00000A0, Loc.T("Warning Background"),                                             Loc.T("The background color of warning badges in the user interface.")),
            ColorId.ChangedLocationBg                      => (0x80009000, Loc.T("Custom Location Data Background"),                                Loc.T("The background of customly set aetherytes or coordinates for specific locations.")),
            ColorId.HighlightText                          => (0xFF00A0FF, Loc.T("Highlight Text"),                                                 Loc.T("Color used to highlight text under specific circumstances.")),
            ColorId.AvailableBait                          => (0xFFB0E0FF, Loc.T("Available Bait"),                                                 Loc.T("Color used to highlight bait in the fish window if you carry the bait in your inventory.")),
            ColorId.CustomFishData                         => (0xFFFFFFA0, Loc.T("Custom Fish Data"),                                               Loc.T("Color used to highlight fish with custom overriden data in the fish table.")),
                                                                                                                                            
            ColorId.FishTimerWeakTug                       => (0x8000A000, Loc.T("Fish Timer Window Weak Tug"),                                     Loc.T("Fish that bite with a weak tug (!).")),
            ColorId.FishTimerStrongTug                     => (0x8000A0A0, Loc.T("Fish Timer Window Strong Tug"),                                   Loc.T("Fish that bite with a strong tug (!!).")),
            ColorId.FishTimerLegendaryTugPrecision         => (0x8000A080, Loc.T("Fish Timer Window Legendary Tug (Precision Hookset)"),            Loc.T("Fish that bite with a legendary tug (!!!) and require Precision Hookset if in Patience.")),
            ColorId.FishTimerLegendaryTugPowerful          => (0x800080A0, Loc.T("Fish Timer Window Legendary Tug (Powerful Hookset)"),             Loc.T("Fish that bite with a legendary tug (!!!) and require Powerful Hookset if in Patience.")),
            ColorId.FishTimerWeakTugUncaught               => (0x4000A000, Loc.T("Fish Timer Window Weak Tug (Uncaught)"),                          Loc.T("Fish that bite with a weak tug (!), but that were not caught with the current bait yet.")),
            ColorId.FishTimerStrongTugUncaught             => (0x4000A0A0, Loc.T("Fish Timer Window Strong Tug (Uncaught)"),                        Loc.T("Fish that bite with a strong tug (!!), but that were not caught with the current bait yet.")),
            ColorId.FishTimerLegendaryTugPrecisionUncaught => (0x4000A080, Loc.T("Fish Timer Window Legendary Tug (Precision Hookset, Uncaught)"),  Loc.T("Fish that bite with a legendary tug (!!!) and require Precision Hookset if in Patience, but that were not caught with the current bait yet.")),
            ColorId.FishTimerLegendaryTugPowerfulUncaught  => (0x400080A0, Loc.T("Fish Timer Window Legendary Tug (Powerful Hookset, Uncaught)"),   Loc.T("Fish that bite with a legendary tug (!!!) and require Powerful Hookset if in Patience, but that were not caught with the current bait yet.")),
            ColorId.FishTimerUnknown                       => (0x80404040, Loc.T("Fish Timer Window Unknown Tug"),                                  Loc.T("Fish that bite with an unknown tug.")),
            ColorId.FishTimerUnavailable                   => (0x800000A0, Loc.T("Fish Timer Window Unavailable Fish"),                             Loc.T("Fish that are currently unavailable due to their conditions.")),
            ColorId.FishTimerProgress                      => (0xFF000000, Loc.T("Fish Timer Window Progress Bar"),                                 Loc.T("The straight line that indicates current time progress.")),
            ColorId.FishTimerMarkersBait                   => (0xFF0000C0, Loc.T("Fish Timer Window Bite time Highlight Markers (Bait)"),           Loc.T("The two lines that indicate the beginning and end of the recorded bite window for a specific fish over your current bait.")),
            ColorId.FishTimerMarkersAll                    => (0xFFE00000, Loc.T("Fish Timer Window Bite time Highlight Markers (Overall)"),        Loc.T("The two lines that indicate the beginning and end of the recorded bite window for a specific fish over all baits.")),
            ColorId.FishTimerText                          => (0xFFFFFFFF, Loc.T("Fish Timer Window Text"),                                         Loc.T("Text in the fish timer window.")),
            ColorId.FishTimerBackground                    => (0x80000000, Loc.T("Fish Timer Window Background"),                                   Loc.T("The background of the fish timer window.")),
            ColorId.FishTimerLureNoCatch                   => (0xFF300030, Loc.T("Fish Timer Window Lure Dead Zone Hatching"),                      Loc.T("Hatched block indicating time when fish may not be caught due to lure cooldown.")),
                                                                                                                                            
            ColorId.HeaderEorzeaTime                       => (0xFF008080, Loc.T("Header Eorzea Time Background"),                                  Loc.T("The background of the Eorzea Time field in the main interface header.")),
            ColorId.HeaderNextHour                         => (0xFF404040, Loc.T("Header Next Eorzea Hour Background"),                             Loc.T("The background of the Time to Next Eorzea Hour field in the main interface header.")),
            ColorId.HeaderWeather                          => (0xFFA0A000, Loc.T("Header Next Eorzea Background"),                                  Loc.T("The background of the Time to Next Weather field in the main interface header.")),
                                                                                                                                    
            ColorId.WeatherTabCurrent                      => (0x1000FF00, Loc.T("Weather Tab Current Weather Column"),                             Loc.T("The background color of the cells depicting the current weather in the weather tab.")),
            ColorId.WeatherTabLast                         => (0x100000FF, Loc.T("Weather Tab Last Weather Column"),                                Loc.T("The background color of the cells depicting the last weather in the weather tab.")),
            ColorId.WeatherTabHeaderCurrent                => (0xFF008000, Loc.T("Weather Tab Current Weather Header"),                             Loc.T("The background color of header cell depicting the starting time of the current weather in the weather tab.")),
            ColorId.WeatherTabHeaderLast                   => (0xFF000080, Loc.T("Weather Tab Last Weather Header"),                                Loc.T("The background color of header cell depicting the starting time of the last weather in the weather tab.")),
                                                                                                                                    
            ColorId.SpearfishHelperBackgroundFish          => (0x40000000, Loc.T("Spearfish Helper Fish Background"),                               Loc.T("The background color of each fish name overlayed onto the moving fish in the spearfish helper.")),
            ColorId.SpearfishHelperBackgroundList          => (0x80000000, Loc.T("Spearfish Helper List Background"),                               Loc.T("The background color of the list of available fish in the spearfish helper.")),
            ColorId.SpearfishHelperCenterLine              => (0xFF0000C0, Loc.T("Spearfish Helper Center Line"),                                   Loc.T("The color of the line straight up from the center of the spear.")),
            ColorId.SpearfishHelperTextFish                => (0xFFFFFFFF, Loc.T("Spearfish Helper Fish Text"),                                     Loc.T("The text color of each fish name overlayed onto the moving fish in the spearfish helper.")),

            ColorId.GatherWindowBackground                 => (0x80000000, Loc.T("Gather Window Background"),                                       Loc.T("The background of the gather window.")),
            ColorId.GatherWindowText                       => (0xFFFFFFFF, Loc.T("Gather Window Text"),                                             Loc.T("Color of always available items in the gather window.")),
            ColorId.GatherWindowAvailable                  => (0xFF20B020, Loc.T("Gather Window Available Item"),                                   Loc.T("Color of currently but not always available items in the gather window.")),
            ColorId.GatherWindowUpcoming                   => (0xFF20B0A0, Loc.T("Gather Window Upcoming Item"),                                    Loc.T("Color of currently unavailable items in the gather window.")),

            _                                              => throw new ArgumentOutOfRangeException(nameof(color), color, null),
        };
    // @formatter:on

    public static uint Value(this ColorId color)
        => GatherBuddy.Config.Colors.TryGetValue(color, out var value) ? value : color.Data().DefaultColor;
}
