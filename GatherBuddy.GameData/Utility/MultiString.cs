using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Dalamud.Game;
using Dalamud.Plugin.Services;
using Lumina.Excel;
using Lumina.Excel.Exceptions;
using Lumina.Excel.Sheets;
using Lumina.Text.ReadOnly;

namespace GatherBuddy.Utility;

public readonly struct MultiString(string en, string de, string fr, string jp, string zhTw)
{
    private const char WordSeparator = '|';

    private static readonly ClientLanguage[] ItemLanguages =
    [
        ClientLanguage.English,
        ClientLanguage.German,
        ClientLanguage.French,
        ClientLanguage.Japanese,
        ClientLanguage.TraditionalChinese,
    ];

    private static readonly ConditionalWeakTable<IDataManager, ItemNameSheets> ItemSheetCache = new();

    public readonly string English            = en;
    public readonly string German             = de;
    public readonly string French             = fr;
    public readonly string Japanese           = jp;
    public readonly string ChineseTraditional = zhTw;

    public static implicit operator MultiString(string text)
        => new(text, text, text, text, text);

    public override string ToString()
        => English;

    public string Whole()
        => $"{English}|{German}|{French}|{Japanese}|{ChineseTraditional}";

    public static MultiString FromItem(IDataManager gameData, uint id)
    {
        var sheets = ItemSheetCache.GetValue(gameData, static manager => new ItemNameSheets(manager));
        return new MultiString(
            sheets.GetName(id, ClientLanguage.English),
            sheets.GetName(id, ClientLanguage.German),
            sheets.GetName(id, ClientLanguage.French),
            sheets.GetName(id, ClientLanguage.Japanese),
            sheets.GetName(id, ClientLanguage.TraditionalChinese));
    }

    public string this[ClientLanguage language]
        => language switch
        {
            ClientLanguage.English            => English,
            ClientLanguage.German             => German,
            ClientLanguage.Japanese           => Japanese,
            ClientLanguage.French             => French,
            ClientLanguage.TraditionalChinese => string.IsNullOrEmpty(ChineseTraditional) ? English : ChineseTraditional,
            _                                 => throw new ArgumentException($"Unsupported client language: {language}.", nameof(language)),
        };

    public static readonly MultiString Empty = new(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

    public bool Equals(string? other)
        => other != null && Whole().Split(WordSeparator).Any(s => s.Equals(other, StringComparison.InvariantCultureIgnoreCase));

    public bool Contains(string other)
        => Whole().Split(WordSeparator).Any(s => s.Contains(other, StringComparison.InvariantCultureIgnoreCase));

    public bool StartsWith(string other)
        => Whole().Split(WordSeparator).Any(s => s.StartsWith(other, StringComparison.InvariantCultureIgnoreCase));

    public bool EndsWith(string other)
        => Whole().Split(WordSeparator).Any(s => s.EndsWith(other, StringComparison.InvariantCultureIgnoreCase));

    public static string ParseSeStringLumina(ReadOnlySeString? luminaString)
        => luminaString?.ExtractText() ?? string.Empty;

    private sealed class ItemNameSheets
    {
        private readonly Dictionary<ClientLanguage, ExcelSheet<Item>> _sheets = [];

        public ItemNameSheets(IDataManager gameData)
        {
            foreach (var language in ItemLanguages)
            {
                try
                {
                    _sheets.Add(language, gameData.GetExcelSheet<Item>(language));
                }
                catch (SheetNotFoundException)
                {
                    // Regional clients do not necessarily ship every optional language sheet.
                }
                catch (UnsupportedLanguageException)
                {
                    // The regional Dalamud build may not expose every global client language.
                }
            }
        }

        public string GetName(uint id, ClientLanguage language)
            => _sheets.TryGetValue(language, out var sheet)
                ? ParseSeStringLumina(sheet.GetRowOrDefault(id)?.Name)
                : string.Empty;
    }
}
