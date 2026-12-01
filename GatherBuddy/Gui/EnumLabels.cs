using GatherBuddy.AutoGather;
using GatherBuddy.Enums;

namespace GatherBuddy.Gui;

// Display names for enum values drawn in the interface; the enum members stay the config values.
internal static class EnumLabels
{
    public static string Name(GatheringType value) => value switch
    {
        GatheringType.Mining       => Loc.T("Mining"),
        GatheringType.Quarrying    => Loc.T("Quarrying"),
        GatheringType.Logging      => Loc.T("Logging"),
        GatheringType.Harvesting   => Loc.T("Harvesting"),
        GatheringType.Spearfishing => Loc.T("Spearfishing"),
        GatheringType.Botanist     => Loc.T("Botanist"),
        GatheringType.Miner        => Loc.T("Miner"),
        GatheringType.Fisher       => Loc.T("Fisher"),
        GatheringType.Multiple     => Loc.T("Multiple"),
        GatheringType.Unknown      => Loc.T("Unknown"),
        _                          => value.ToString(),
    };

    public static string Name(NodeType value) => value switch
    {
        NodeType.Regular   => Loc.T("Regular"),
        NodeType.Unspoiled => Loc.T("Unspoiled"),
        NodeType.Ephemeral => Loc.T("Ephemeral"),
        NodeType.Legendary => Loc.T("Legendary"),
        NodeType.Unknown   => Loc.T("Unknown"),
        _                  => value.ToString(),
    };

    public static string Name(BiteType value) => value switch
    {
        BiteType.Weak      => Loc.T("Weak"),
        BiteType.Strong    => Loc.T("Strong"),
        BiteType.Legendary => Loc.IsActive ? Loc.T("Legendary tug") : "Legendary",
        BiteType.None      => Loc.T("None"),
        BiteType.Unknown   => Loc.T("Unknown"),
        _                  => value.ToString(),
    };

    public static string Name(AutoGatherConfig.SortingType value) => value switch
    {
        AutoGatherConfig.SortingType.None     => Loc.T("None"),
        AutoGatherConfig.SortingType.Location => Loc.T("Location"),
        _                                     => value.ToString(),
    };
}
