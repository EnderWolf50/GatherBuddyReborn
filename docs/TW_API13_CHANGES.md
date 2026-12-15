# GatherBuddyReborn Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/FFXIV-CombatReborn/GatherBuddyReborn> (remote `upstream`, default branch `main`). The fork is remote `origin`. GatherBuddyReborn automates MIN and BTN gathering, fishing, resource queues, and route movement through vnavmesh, with optional integrations such as AutoHook.
- Base: `f77e7a4442f76fa60ef30ac87aa201e81bf8f158`, committed 2025-12-15 ("Merge pull request #470 from FFXIV-CombatReborn/TeleportFixing"), two commits after tag `7.3.8.14`.
- Last API 13 revision: `git log f77e7a44..upstream/main -G'Dalamud.NET.Sdk|DalamudApiLevel'` first finds `8e8b489a` "Update for 7.4" (2025-12-18), which moves `Dalamud.NET.Sdk` from 13.1.0 to 14.0.0. `8e8b489a` is the next first-parent commit after the base.
- Compared against: none. The branch continues the official history and uses no third-party fork as its base.

## Changes

- `GatherBuddy/AutoGather/Lists/AutoGatherList.cs`: `Config.FromBase64` accepts auto-gather list share strings of version 6, which newer GatherBuddy Reborn writes (`Config.CurrentVersion` 6 on upstream `main`). Version 6 keeps every version 5 field under the same name and adds `RemoveCompletedItems` and `CreatedByCraftingIpc`, which Newtonsoft skips here. Its preferred locations may carry the companion-source flag `0x40000000` (`GatherableSources.ToLocationKey`); such an id matches no node of the item, so `FromConfig` drops that preference and the item gathers from any node, as for a stale id. Before, the clipboard import rejected the string without a message. Lists this branch exports stay version 5.
- Fish Records TSV exports the English `None` and `Unknown` fallbacks for missing fish and spots. The bait and aetheryte columns sort by the displayed text and accept both English and Traditional Chinese fallbacks in `tw`. Diadem statuses display the Taiwan weather names in `tw` and keep the original enum names for IPC.

Ten commits on top of the base (`git log f77e7a44..HEAD`), all pushed to `origin/api13`. Commits are listed oldest first where a path has several.

- `Directory.Build.props`, `GatherBuddy/GatherBuddy.csproj`, `GatherBuddy.GameData/GatherBuddy.GameData.csproj`, `GatherBuddy.Levenshtein/GatherBuddy.Levenshtein.csproj`, `GatherBuddy/packages.lock.json`: no net change. `18ebe661` switched to `Dalamud.CN.NET.Sdk/13.1.0` with `Use_Dalamud_CN`. `bd1ce703` restored the official `Dalamud.NET.Sdk`, which builds against the Taiwan API 13 Dalamud without a CN SDK.
- `GatherBuddy.GameData/Utility/MultiString.cs`: loads Traditional Chinese item names (`18ebe661`). When a regional client lacks an optional language sheet, it catches only the expected Lumina sheet exceptions and caches the miss, so it probes each missing sheet once instead of once per item (`ad0a3bee`). An unknown `ClientLanguage` still fails fast. `e1006437` switched it to `ClientLanguage.TraditionalChinese`.
- `GatherBuddy/Plugin/Identificator.cs`: builds name dictionaries for an explicit language list that includes `ClientLanguage.TraditionalChinese` instead of rotating through four languages, and skips empty names (`18ebe661`, `ad0a3bee`). `e1006437` switched it to `TraditionalChinese`.
- `GatherBuddy.GameData/GameData.cs`: reads the `IKDRoute` sheet in the client language instead of forcing English, which a regional client may not ship (`18ebe661`). Also keeps every `FishingSpot` row from 10017 up whatever its `TerritoryType`, ported from upstream `aac9d6a9` (2026-05-02, after API 14). The base kept only rows 10017–10025 without a territory, so it dropped every Cosmic Exploration spot: in the Taiwan sheet rows 10031–10093 all have `TerritoryType` 0 and get their territory from `FishingSpotTerritoryHacks`. `FishingParser` then had no "<place> (<mission>)" name to match, and casting during a mission logged `Began fishing at unknown fishing spot: "砷海 (00483)".` (mission 483 檢驗釣場的多樣性 maps to row 10075, `PlaceName` 5211 砷海). Rows that still have no territory after the hacks (10040–10042, 10097–10107) are dropped by the later `Territory.Id != 0` filter.
- `GatherBuddy.GameData/Data/Fish/Data4.0.cs`, `GatherBuddy.GameData/Data/Fish/Data7.3.cs`: bait ID fixes from the same upstream `aac9d6a9`. Miounnefish moochs from 20614, and the mission 980 and 991 fish use baits 47689 (淡水萬能機械臂) and 47693 (宇宙紅蛆); in the Taiwan `Item` sheet the old 47589 does not exist and the old 47593 is a different bait (宇宙探索用的月凝膠). The `SeAddressBase` sig change in that commit targets 7.4 and is not ported.
- `GatherBuddy/FishTimer/FishRecorder.Record.cs`: uses the language-independent `BaseParam` row IDs 72 (Gathering) and 73 (Perception) as constants instead of looking them up in an English sheet (`18ebe661`).
- `GatherBuddy/FishTimer/Parser/FishingParser.Regexes.cs`: `505942a6` stopped `TraditionalChinese` from blocking parser initialization, with a fallback until Taiwan samples existed. `7912b735` added the full Traditional Chinese parser from real Taiwan client messages. Patterns, all with `RegexOptions.Compiled | RegexOptions.NonBacktracking | RegexOptions.ExplicitCapture`:
	- Cast, with spot name: `在(?<FishingSpot>.+)甩出了魚線開始釣魚。`
	- Undiscovered spot: `未發現的釣場`
	- Mooch: `開始利用上鉤的.+嘗試以小釣大`
	- New spot discovered, with spot name: `將新釣場「(?<FishingSpot>.+)」記錄到了釣魚筆記中！`
- `GatherBuddy/AutoGather/AutoGather.FishingCollectable.cs`: adds `收藏價值` to `CollectablePatterns` (`d983fe07`). Upstream matched only the English, Japanese, German, and French collectability text, so it ignored the Traditional Chinese `SelectYesno` dialog at the first step. Taiwan client sample:

	```text
	確定要將下列道具收為收藏品嗎？
	收藏價值：581

	收藏品無法交易，也無法在市場上出售。

	靈岩之劍
	```

	The existing flow then runs unchanged. It requires `AutoCollectablesFishing`, waits for a ready `SelectYesno`, reads the item name from `AtkValues[15]` without SeIcon characters, finds the collectable in the Lumina `Item` sheet, and parses the first number in the text (581 above). It presses Yes when that value meets `CollectablesShopRefine.LowCollectability` and No otherwise. Without a `CollectablesShopItem`, it accepts aetherial-reducible fish and `WKSItemInfo` cosmic exploration fish.
- `GatherBuddy/AutoGather/FishingBaitPolicy.cs`: new `ShouldLetGatherBuddySelectBait(bool useAutoHook, bool autoHookAvailable, uint currentBait)`, true when AutoHook is unused, AutoHook is unavailable, or the current bait ID is 0 (`d983fe07`). Upstream picked bait from `target.Fish.InitialBait`, tried the Versatile Lure (item `29717`) when that bait was missing, and called `CurrentBait.ChangeBait()` even with an active AutoHook preset. That overrode the bait the user's preset wanted.

	| Uses AutoHook | AutoHook available | Current bait | GatherBuddy |
	| --- | --- | --- | --- |
	| Yes | Yes | Not 0 | Skips its own bait choice and `ChangeBait()`. AutoHook owns the bait. |
	| Yes | Yes | 0 | Runs its fallback so the line is never baitless. |
	| No | Any | Any | Keeps its built-in bait choice. |
	| Yes | No | Any | Keeps its built-in bait choice. |

- `GatherBuddy/AutoGather/AutoGather.Actions.cs`: applies the bait policy on the ready-to-cast path at `FishingState.None` or `FishingState.PoleReady` (`d983fe07`). When the fallback finds no bait, it now returns right after `AbortAutoGather()` instead of continuing that AutoHook start.
- `GatherBuddy/Plugin/Executor.cs`: applies the bait policy on the gear change after teleport arrival, which had the same override (`d983fe07`).
- `GatherBuddy/AutoHookIntegration/AutoHookPresetLookup.cs` (new, `2400ac34`): finds a preset by name in AutoHook's config JSON, in `HookPresets.CustomPresets` for fishing and in `AutoGigConfig.Presets` for spearfishing. GatherBuddy used to search only `HookPresets.CustomPresets` and use the fishing `SetPreset` and `DeleteSelectedPreset` IPC. So with an AutoGig preset named after the fish's item ID, it still created a new temporary preset each time and could not delete it afterward.
- `GatherBuddy/AutoGather/AutoGather.AutoHook.cs` (`2400ac34`): looks presets up through `AutoHookPresetLookup`. For spearfishing it selects an existing or generated preset with `AutoHook.SetPresetAutogig` and deletes a generated one with `AutoHook.DeleteSelectedAutogigPreset`. A user's own preset is selected and never deleted. It sets `_autoHookSetupComplete` when it re-enables an existing preset.
- `GatherBuddy/AutoGather/AutoGather.cs` (`2400ac34`): no longer resets `_autoHookSetupComplete` right after the first successful AutoHook setup, which re-sent the AutoGig enable IPC every second.
- `GatherBuddy/Plugin/IpcSubscribers.cs` (`2400ac34`): subscribes `AutoHook.SetPresetAutogig(string)` and `AutoHook.DeleteSelectedAutogigPreset()`. The matching AutoHook build must expose both.
- `AGENTS.md`, `docs/TW_API13_CHANGES.md`: this record (`d983fe07`, rewritten in `2400ac34`). `docs/TRADITIONAL_CHINESE_LOCALIZATION_INVENTORY.md` (`2400ac34`) is a separate static inventory of user-visible hard-coded strings that could move to Traditional Chinese resources. See [the localization inventory](TRADITIONAL_CHINESE_LOCALIZATION_INVENTORY.md).
- Traditional Chinese (Taiwan) interface: `GatherBuddy/Loc.cs` (new) and `GatherBuddy/Localization/zh-TW.json` (856 entries, embedded in `GatherBuddy/GatherBuddy.csproj`). `GatherBuddy/GatherBuddy.cs` calls `Loc.Init` right after `Dalamud.Initialize` and `Loc.Dispose` on dispose. The catalog applies only while Dalamud's `UiLanguage` is `tw`; any other language keeps the English text. The P0 and P1 strings are wrapped in `Loc.T`/`Loc.F` across 41 source files: chat messages and errors, notifications, command help, the settings tab, the colors, the main window tabs (Gatherables, Fish, Weather, Alarms, Gather Groups, Gather Window, Auto-Gather, Config Presets, Locations, Fish Records, Fishing Spots Stats), the header, the gather window, the fish timer, the spearfishing helper and the in-game context menu entries. Strings in `GatherBuddy.GameData` (patch names, hook set, spearfish size and speed names, uptime and duration texts) stay English, because that assembly cannot reference `Loc`. So do the debug tab (P2), the `ReadOnlySpan<byte>` sort-mode name in `AutoGather/Lists/AutoGatherListsManager.cs`, the copied fish report text in `Gui/Interface.StatsPage.cs`, and `AutoStatus`, which `Plugin/GatherBuddyIpc.cs` returns over IPC. The Chinese text is hard-coded in place where the code needs a compile-time constant: `ChatInformationString` in `Gui/Interface.ConfigTab.cs`, the `const` locals in `Gui/UiHelpers.cs` (`noPreferred`, `text`), `FishTimer/FishTimerWindow.cs` (`text`) and `Spearfishing/SpearfishingHelper.cs` (`unknown`), and `description` and `punchline` in `GatherBuddy/GatherBuddyReborn.yaml`. These show Chinese in every language. The string audit is `docs/zh-TW-inventory.tsv`.
- Traditional Chinese gap round (2026-12-01). Enum values drawn with `ToString()` go through `GatherBuddy/Gui/EnumLabels.cs` (gathering type, node type, tug, item sorting method), used by the item, location and record tables and the preferred-job and sorting combos in `Interface.ConfigTab.cs`; config values stay the enum members. The auto-gather status text is translated where it is drawn (`AutoGather/AutoGather.Ui.cs`, `GatherHelper/GatherWindow.Ui.cs`), so the IPC `GatherBuddyIpc.AutoGatherStatusText` still returns English; status texts built with a value stay English. The hookset, spearfish size and speed names from `GatherBuddy.GameData` (`ToName()`) are wrapped where drawn (`Interface.RecordTab.cs`, `Interface.FishTab.ExtendedFish.cs`, `Spearfishing/SpearfishingHelper.Ui.cs`); `Average` is 一般 for sizes and speeds alike (one catalog key). `Loc.U8` (from the home repo's template) translates the `ManualOrderSortMode` name and description, whose consumer takes only UTF-8 bytes. The catalog has 939 entries. Patch titles, umbral node names and the uptime strings in `GatherBuddy.GameData` stay English.
- Cross-vendor review fixes (2026-12-01). The six short auto-gather statuses (`Idle...`, `Gathering...`, `Teleporting...`, `Repairing...`, `Fishing...`, `Dismounting...`) are translated rows, and the seven interpolated ones in `AutoGather/AutoGather.cs` go through `Loc.FDeferred`, which keeps the English status the IPC returns and lets `Loc.T(AutoStatus)` translate it where drawn (its cache is bounded). The preferred-job and item-sorting combo items keep an English ID with tw (`Loc.Label`, `Loc.WithId`). The spearfishing entry of a fish's bait list keeps its English name and is translated where drawn (`Gui/Interface.FishTab.ExtendedFish.cs`). The legendary tug has its own key `Legendary tug` (魚王竿) while English still shows `Legendary`, so the legendary node keeps 傳說; `Unknown` renders 不明 throughout; Stellar 華麗, Large 大 (with Small 小, Average 一般), GP kept as the client writes it.
- GameData text round (2026-12-01). `GatherBuddy/Gui/GameDataText.cs` (new) translates the English that `GatherBuddy.GameData` builds, where the GatherBuddy project draws it, and returns exactly the GameData text while the language is not `tw`; `GatherBuddy.GameData` is unchanged. Patch names (`ToPatchName`) in the Fish tab's Patch column filter and tooltip (`Gui/Interface.FishTab.cs`; the filter items keep the English label as ID through `Loc.WithId`); uptime hours (`BitfieldUptime`/`RepeatingInterval.PrintHours`) in the Fish tab's uptime column and the Gather Groups node tooltip; durations and `Always`/`Never`/`Unknown` (`TimeInterval.DurationString`, `ToTimeString`) in the item and fish uptime columns and tooltip (`Gui/UiHelpers.cs`), the gather window, the alarm list and the chat lines in `Plugin/Communicator.cs`; the `Unknown` bait in the Records tab's Bait column (drawn only; filter, sort and the TSV export keep the name) and the Fishing Spots Stats legend. Patch titles come from the Taiwan client data (expansions as 新生之章 … 黃金之章, minor titles from Quest/Achievement/ContentFinderCondition names; The Legend Returns is Item 27307's 英雄歸來海報 without 海報); Defenders Of Eorzea, Before The Fall, The Gears Of Change and Soul Surrender come from the EX poster items 41117, 41119, 41121 and 41123 (艾奧傑亞的守護者, 希望的燈火, 命運的齒輪, 靈魂繼承者), found by the cross-vendor review. Not translated: the short durations (`1d`, `2h`, `3:04m`), the copied fish report, the debug tab, and `UmbralNodes.NodeNames` and `Weather.Invalid`, which are never drawn.
- Kept-English decisions (the user's sheet), catalog only (`docs/zh-TW-inventory.tsv`, `GatherBuddy/Localization/zh-TW.json`): the expansion titles take the user's renderings, A Realm Reborn 新生艾奧傑亞, Heavensward 蒼天伊修加爾德, Stormblood 紅蓮解放者, Shadowbringers 漆黑反叛者, Endwalker 曉月之終途, Dawntrail 黃金遺產, in the Fish tab Patch column through `GameDataText.PatchName` and in the item tab's expansion list (the game's own 漆黑之章, 曉月之章 and 黃金之章 rejected with `!`); the minor patch titles already matched; Death Unto Dawn stays English (its row is `preserve`, so `GameDataText.PatchName` finds no key). Always is 總是 in the uptime text and the extended gatherable view; AutoGather inside four translations is 自動採集, GatherClippy is 採集硬直, the glv radio button is 採集等級, the context menu entry is quoted as 「採集」, the Default preset is quoted as 「預設」 (the preset itself keeps its saved name `Default`), and the home world warning says 原始伺服器.

## Build and package

The plugin is `GatherBuddy/GatherBuddy.csproj`. The other projects are `GatherBuddy.GameData/` (Lumina game data and localized names), `GatherBuddy.Models/` (shared models), `GatherBuddy.Levenshtein/` (string matching), and the bundled `OtterGui/` and `ECommons/`. `$DALAMUD_HOME` must point at the Taiwan Dalamud API 13.

Build command, run from the repository root:

```bash
dotnet restore GatherBuddy/GatherBuddy.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build GatherBuddy/GatherBuddy.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `2400ac34d`:

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 7.2.2.4.
- Package: `GatherBuddy/bin/Release/GatherBuddyReborn/latest.zip`.
- `latest.zip` SHA-256: `9563d21439d4970d67ec9444933cc9963c7bac133fecfe1e4b0e606801b447bc`.

The manifest must stay at API 13 on this branch. This build supersedes the earlier build record dated 2026-08-03.

Deploy: copy the Release output to `<deployRoot>/GatherBuddyReborn` without the `Release/GatherBuddyReborn` package folder, which would nest a duplicate, and verify every file by SHA-256. An earlier deploy (date not recorded) verified 18 files; none was made on 2026-11-27. `<deployRoot>` is the machine's plugin collection folder, recorded in the home repo's gitignored `.local/dalamud.json`.

## Runtime verification

- Pending in-game check: In Fish Records, export a row with no catch, spot or bait and check for `None`, `Unknown` and `Unknown` in the TSV under `tw` and English. With `tw`, filter unknown bait using `Unknown` or `不明`. In the Item, Fish and Locations tabs, filter missing aetherytes using `None` or `無`. Sort those columns under both languages and check that they use the displayed text. While targeting or approaching an umbral node, check the weather labels in the Auto-Gather tab and gathering window. Expect the Taiwan Weather names in `tw` and the enum names in English and through IPC.

Confirmed in game:

- With `ClientLanguage.ChineseTraditional`, startup failed with `Unsupported client language: TraditionalChinese`, because the Taiwan API 13 runtime passes `ClientLanguage.TraditionalChinese` (date not recorded).
- The Traditional Chinese chat patterns and the collectable dialog sample come from the Taiwan client (date not recorded). Whether the patched code then parsed them in game is not recorded.

Pending for the gap round: with Dalamud's language `tw`, check the Job and Type columns of the Items tab, the Job column of the Locations tab, the Tug and Hook columns of the Records tab, the Preferred Job and Item Sorting Method combos, the auto-gather status line and the toggle in the gather window while auto-gather runs, the spearfishing helper's size and speed, and the Manual Order sort mode of the auto-gather lists; with English, the same places show English and `/gbr` IPC callers still get English status text.

Pending:

- Collectables: `AtkValues[15]` reliably carries the Traditional Chinese item name (for example 靈岩之劍). A value that meets the threshold presses Yes. A value below it presses No.
- Bait: with an AutoHook preset whose bait differs from GatherBuddy's `InitialBait`, check that GatherBuddy keeps the preset's bait when the current bait is not 0. Check that it runs its fallback once when the current bait is 0. Check that it uses its own bait when AutoHook is unavailable. Check for extra bait-change races during mooching, spot changes, and target fish changes.
- AutoGig: an existing preset is reused, a generated preset is deleted at the end, and changing the target fish never deletes a user preset.
- Cosmic Exploration: casting during a fishing mission (for example 483 at 砷海) identifies the spot instead of logging `Began fishing at unknown fishing spot`, and the Fish tab lists the mission spots without errors.
- At least one in-game collectable confirmation and one AutoHook bait test before committing.
- Traditional Chinese interface: with Dalamud language `tw`, `/gbr` opens the main window with its tabs, the settings tab, colors and header in Traditional Chinese; `/gbc` without an argument, `/gather` without an item and a clipboard export print Chinese chat lines; the gather window, fish timer, spearfishing helper and the right-click "手動採集" entry show Chinese. After switching Dalamud to English, the same windows and messages show English, except the hard-coded strings listed under Changes. Table column headers and window titles set once at construction switch only after a plugin reload.

Pending for the review fixes: with Dalamud's language `tw`, run auto-gather and watch the status line and the gather window toggle (idle, teleporting, Diadem umbral and node distance statuses), check the Records tab's tug column shows 魚王竿 for a legendary tug and the node type shows 傳說, open a spearfish in the Fish tab, then switch Dalamud to English without restarting and check the same places and the status the IPC `AutoGatherStatusText` returns are English.

Pending for the GameData text round: with Dalamud's language `tw`, check the Fish tab's Patch column tooltip and its filter list (patch names, 2.3, 2.5, 3.2 and 3.4 in English), the Fish tab's uptime column (`艾奧傑亞時間 …`), the item and fish uptime columns (`… 分鐘`, `一直`, `永不`), the gather window's timer and tooltip, the alarm list, a Gather Groups node tooltip, `/gather` or an alarm chat line with a duration, and a record with an unknown bait; then switch Dalamud to English and check the same places show the English text as before.

Pending for the kept-English decisions: with Dalamud's language `tw`, check the Fish tab Patch column and tooltip and the item tab's expansion filter (新生艾奧傑亞 … 黃金遺產, Death Unto Dawn in English), an uptime that is always up (總是), the AutoGather collectable settings, the GatherClippy hide option, the preset item level radio buttons (採集等級), the preset help marker, and the home world warning; switch to English and check they are English again.

## Rebase policy

Keep regional patches small and easy to rebase onto a future official API 14 branch. Take upstream updates only from `upstream`. Before committing, rerun `git -c core.whitespace=cr-at-eol diff --check` and the Release build.
