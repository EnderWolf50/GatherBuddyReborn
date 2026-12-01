#nullable enable
using System;
using System.Text;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using Dalamud.Plugin;
using GatherBuddy.Gui;
using UmbralWeatherType = GatherBuddy.Data.UmbralNodes.UmbralWeatherType;

namespace GatherBuddy;

internal static class Loc
{
    private static IDalamudPluginInterface? pluginInterface;
    private static IReadOnlyDictionary<string, string>? catalog;
    private static volatile bool active;
    private static readonly ConcurrentDictionary<string, byte[]> Utf8 = new();
    private static readonly ConcurrentDictionary<string, (string Template, object?[] Args)> Deferred = new();

    public static void Init(IDalamudPluginInterface pluginInterface)
    {
        Dispose();
        var assembly = typeof(Loc).Assembly;
        var resource = assembly.GetManifestResourceNames()
            .SingleOrDefault(name => name.EndsWith("Localization.zh-TW.json", StringComparison.Ordinal));
        if (resource is not null)
        {
            using var stream = assembly.GetManifestResourceStream(resource)!;
            catalog = JsonSerializer.Deserialize<Dictionary<string, string>>(stream);
        }

        Loc.pluginInterface = pluginInterface;
        pluginInterface.LanguageChanged += OnLanguageChanged;
        OnLanguageChanged(pluginInterface.UiLanguage);
    }

    public static void Dispose()
    {
        if (pluginInterface is not null)
            pluginInterface.LanguageChanged -= OnLanguageChanged;
        pluginInterface = null;
        active = false;
        catalog = null;
    }

    public static string T(string english)
    {
        var translations = catalog;
        if (!active || translations is null)
            return english;

        var suffix = english.IndexOf("##", StringComparison.Ordinal);
        var key = suffix < 0 ? english : english[..suffix];
        if (key.Contains('\r'))
            key = key.Replace("\r\n", "\n").Replace('\r', '\n');
        if (key.Length == 0)
            return english;
        if (!translations.TryGetValue(key, out var translated))
        {
            if (!Deferred.TryGetValue(key, out var deferred) || !translations.TryGetValue(deferred.Template, out var template))
                return english;
            var args = deferred.Args;
            if (Array.Exists(args, static arg => arg is UmbralWeatherType))
                args = Array.ConvertAll(args, static arg => arg is UmbralWeatherType weather ? GameDataText.UmbralWeatherName(weather) : arg);

            translated = string.Format(CultureInfo.CurrentCulture, template, args);
        }

        return suffix < 0 ? translated : translated + english[suffix..];
    }

    // For a consumer that takes only ReadOnlySpan<byte> (a u8 literal's type): the translation as UTF-8.
    public static byte[] U8(string english) => Utf8.GetOrAdd(T(english), static text => Encoding.UTF8.GetBytes(text));

    public static string F(string englishTemplate, params object?[] args) =>
        string.Format(CultureInfo.CurrentCulture, T(englishTemplate), args);

    // For an interpolated text kept in English (the auto-gather status is also an IPC value) and drawn later
    // through T: returns the English exactly as the interpolated string gave it and remembers the template,
    // so T translates it where it is drawn. The cache only needs the recent values, so it is bounded.
    public static string FDeferred(string englishTemplate, params object?[] args)
    {
        var english = string.Format(CultureInfo.CurrentCulture, englishTemplate, args);
        if (Deferred.Count >= 256)
            Deferred.Clear();
        Deferred.TryAdd(english, (englishTemplate, args));
        return english;
    }

    public static bool IsActive => active;

    // For a label that is also an ImGui ID (window, tab, popup, combo item, header): the English stays
    // exactly as it was; the translation keeps the English as its ID, so it stays stable while the language is tw.
    public static string Label(string english)
    {
        var translated = T(english);
        return ReferenceEquals(translated, english) || translated == english ? english : translated + "###" + english;
    }

    // For a combo item whose text comes from a function that already translates: unchanged in English,
    // and with tw an ID that does not depend on the translation.
    public static string WithId(string shown, string id) => active ? shown + "###" + id : shown;

    private static void OnLanguageChanged(string language) => active = language == "tw";
}
