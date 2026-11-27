using System;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace GatherBuddy.AutoHookIntegration;

internal static class AutoHookPresetLookup
{
    internal static string? FindPresetName(JObject config, string presetName, bool isSpearfishing)
    {
        var presets = isSpearfishing
            ? config["AutoGigConfig"]?["Presets"] as JArray
            : config["HookPresets"]?["CustomPresets"] as JArray;

        return presets?
            .Select(preset => preset?["PresetName"]?.ToString())
            .FirstOrDefault(name => name != null && name.Equals(presetName, StringComparison.Ordinal));
    }
}
