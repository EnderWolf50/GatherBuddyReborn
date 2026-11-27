# GatherBuddyReborn 繁體中文化字串盤點
這是第一輪靜態盤點，用來找出插件內可改造成繁體中文資源的使用者可見硬編碼字串。它不是翻譯稿，也尚未修改任何 UI 字串。
## 結論摘要
- Repository 目前沒有找到 `.resx`、PO、JSON translation catalog、`IStringLocalizer`、`ResourceManager` 或其他集中式本地化架構。
- 多數 UI 標籤、tooltip、對話文字及聊天錯誤訊息直接寫在 C# 呼叫參數中。
- 第一輪得到 **671 個直接候選位置**；第二、三輪補出間接 UI、狀態、命令、notification、manifest、OtterGui 與 formatter；第四輪用 repository 差分掃描補齊 Color 設定、預設群組、右鍵選單及少量執行期句型。
- `Interface.DebugTab.cs` 與 `AutoGather.Ui.cs` 被列為 P2；可以最後處理，不應阻塞一般玩家介面的繁中化。
- Lumina 提供的物品、魚類、釣場、地區、天氣與傳送點名稱不是此清單的翻譯目標；應繼續使用 `Name[GatherBuddy.Language]` 或遊戲 sheet。
- 釣魚聊天 regex 與 `收藏價值` 等遊戲訊息 matcher 是解析規則，不是 UI 翻譯資源；維護方式見 `docs/TW_API13_CHANGES.md`。
## 掃描方法與限制
本清單抽取直接傳入 ImGui／ImUtf8／ImRaii、tooltip helper、`Communicator.Print` 與 Dalamud chat 輸出的同一行 C# 字串 literal，並排除明顯的 logger、`Contains`、`Replace`、addon 名稱與 popup ID。

因此它刻意偏向『高訊號候選』，仍有以下限制：
- 多行組裝、先存入變數再顯示、enum `ToString()`、第三方 library 內的 UI 文字可能漏列。
- 某些 ImGui internal ID、格式片段、匯出欄位名稱或開發工具文字仍可能被列入，實作前需要人工確認。
- 同一顯示字串若在多個位置出現，會保留各出現位置，方便之後改造成共用 key。
- 插值字串保留 `{...}` placeholder；翻譯資源必須保留 placeholder 的語意與型別。
## 建議優先順序
| 優先級 | 候選位置 | 建議 |
|---|---:|---|
| P0：遊戲內訊息／執行期錯誤 | 37 | 先處理：玩家會在聊天欄看到錯誤、狀態及中止原因。 |
| P0：主要操作 UI | 236 | 先處理：主視窗、Auto-Gather、Config、header 與清單操作。 |
| P1：功能頁面 UI | 207 | 第二階段：各資料表、警報、記錄、地點與 context menu。 |
| P2：除錯／開發者 UI | 191 | 最後處理：debug、節點偏移與開發者診斷畫面。 |

## 主要頁籤名稱（第一批可翻譯 key）
| 原文 | 建議繁中（待確認） |
|---|---|
| `Gatherables` | 採集物 |
| `Fish` | 魚類 |
| `Weather` | 天氣 |
| `Alarms` | 鬧鐘 |
| `Gather Groups` | 採集群組 |
| `Gather Window` | 採集視窗 |
| `Auto-Gather` | 自動採集 |
| `Config` | 設定 |
| `Config Presets` | 設定預設組 |
| `Locations` | 地點 |
| `Fish Records` | 釣魚紀錄 |
| `Fishing Spots Stats` | 釣場統計 |
| `Debug` | 除錯 |

## 候選來源檔案總覽
| 檔案 | 候選位置數 |
|---|---:|
| `GatherBuddy/Gui/Interface.ConfigTab.cs` | 185 |
| `GatherBuddy/Gui/Interface.DebugTab.cs` | 170 |
| `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs` | 57 |
| `GatherBuddy/Gui/Interface.AutoGatherTab.cs` | 29 |
| `GatherBuddy/Gui/Interface.GatherGroupTab.cs` | 26 |
| `GatherBuddy/AutoGather/AutoGather.Ui.cs` | 21 |
| `GatherBuddy/Gui/Interface.AlarmTab.cs` | 19 |
| `GatherBuddy/Gui/Interface.RecordTab.cs` | 19 |
| `GatherBuddy/Gui/Interface.StatsPage.cs` | 19 |
| `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs` | 13 |
| `GatherBuddy/Gui/UiHelpers.cs` | 13 |
| `GatherBuddy/Gui/Interface.ContextMenus.cs` | 12 |
| `GatherBuddy/Gui/Interface.GatherWindowTab.cs` | 10 |
| `GatherBuddy/Plugin/Executor.cs` | 10 |
| `GatherBuddy/Gui/Interface.LocationsTab.cs` | 9 |
| `GatherBuddy/Gui/Interface.FishTab.cs` | 7 |
| `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs` | 6 |
| `GatherBuddy/Gui/Interface.ItemTab.cs` | 6 |
| `GatherBuddy/Plugin/Communicator.cs` | 6 |
| `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs` | 5 |
| `GatherBuddy/Gui/Interface.Header.cs` | 5 |
| `GatherBuddy/AutoGather/AutoGather.cs` | 4 |
| `GatherBuddy/Gui/Interface.WeatherTab.cs` | 4 |
| `GatherBuddy/AutoGather/AutoGather.Actions.cs` | 3 |
| `GatherBuddy/GatherHelper/GatherWindow.Ui.cs` | 3 |
| `GatherBuddy/AutoGather/AutoGather.Movement.cs` | 2 |
| `GatherBuddy/AutoGather/AutoGather.Repair.cs` | 2 |
| `GatherBuddy/AutoGather/AutoGather.Spiritbond.cs` | 1 |
| `GatherBuddy/AutoGather/Helpers/Reflection.cs` | 1 |
| `GatherBuddy/AutoGather/Lists/AutoGatherListsManager.cs` | 1 |
| `GatherBuddy/Gui/Interface.cs` | 1 |
| `GatherBuddy/SeFunctions/Teleporter.cs` | 1 |
| `GatherBuddy/Spearfishing/SpearfishingHelper.Ui.cs` | 1 |

## 完整候選清單
> 下列是原始英文／格式字串與來源位置，不代表最終繁中譯文。含有 `↵`／`⇥` 者分別代表字串中的換行／Tab。

### P0：遊戲內訊息／執行期錯誤

#### `GatherBuddy/AutoGather/AutoGather.Actions.cs`（3）
| 原始候選字串 | 位置 |
|---|---:|
| <code>No bait found in inventory. Auto-fishing cannot continue.</code> | `GatherBuddy/AutoGather/AutoGather.Actions.cs:242` |
| <code>Action used:</code> | `GatherBuddy/AutoGather/AutoGather.Actions.cs:511` |
| <code>Action used:</code> | `GatherBuddy/AutoGather/AutoGather.Actions.cs:521` |

#### `GatherBuddy/AutoGather/AutoGather.Movement.cs`（2）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Insufficient Perception to gather this item. Required: {targetItem.GatheringData.PerceptionReq}, current: {DiscipleOfLand.Perception}</code> | `GatherBuddy/AutoGather/AutoGather.Movement.cs:135` |
| <code>Couldn&#x27;t find an attuned aetheryte to teleport to.</code> | `GatherBuddy/AutoGather/AutoGather.Movement.cs:419` |

#### `GatherBuddy/AutoGather/AutoGather.Repair.cs`（2）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Your gear is almost broken. Repair it before enabling Auto-Gather.</code> | `GatherBuddy/AutoGather/AutoGather.Repair.cs:79` |
| <code>Your gear is almost broken. Repair it before enabling Auto-Gather.</code> | `GatherBuddy/AutoGather/AutoGather.Repair.cs:136` |

#### `GatherBuddy/AutoGather/AutoGather.Spiritbond.cs`（1）
| 原始候選字串 | 位置 |
|---|---:|
| <code>[GatherBuddy Reborn] Materia Extraction enabled but relevant quest not complete yet. Feature disabled.</code> | `GatherBuddy/AutoGather/AutoGather.Spiritbond.cs:46` |

#### `GatherBuddy/AutoGather/AutoGather.cs`（4）
| 原始候選字串 | 位置 |
|---|---:|
| <code>You are not on your home world, some items will not be gatherable.</code> | `GatherBuddy/AutoGather/AutoGather.cs:403` |
| <code>You&#x27;ve put a collectable on the gathering list, but your level is not high enough to gather it.</code> | `GatherBuddy/AutoGather/AutoGather.cs:2086` |
| <code>You&#x27;ve put a collectable on the gathering list, but you haven&#x27;t unlocked the collectables.</code> | `GatherBuddy/AutoGather/AutoGather.cs:2099` |
| <code>No gear set for {job} configured.</code> | `GatherBuddy/AutoGather/AutoGather.cs:2152` |

#### `GatherBuddy/AutoGather/Helpers/Reflection.cs`（1）
| 原始候選字串 | 位置 |
|---|---:|
| <code>List &#x27;{listKvp.Value}&#x27; imported successfully!</code> | `GatherBuddy/AutoGather/Helpers/Reflection.cs:95` |

#### `GatherBuddy/AutoGather/Lists/AutoGatherListsManager.cs`（1）
| 原始候選字串 | 位置 |
|---|---:|
| <code>[GatherBuddy Reborn] Auto gather lists failed to load and have been reset.</code> | `GatherBuddy/AutoGather/Lists/AutoGatherListsManager.cs:281` |

#### `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs`（6）
| 原始候選字串 | 位置 |
|---|---:|
| <code>: &quot;&quot;)}</code> | `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs:279` |
| <code>Double Hook for {_fish.MultiHookLower} fish{(_fish.Points &gt; 0 ? $</code> | `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs:279` |
| <code>: &quot;&quot;)}</code> | `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs:280` |
| <code>Triple Hook for {2 * _fish.MultiHookLower - 1} fish{(_fish.Points &gt; 0 ? $</code> | `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs:280` |
| <code>Double Hook for {_fish.MultiHookLower}-{_fish.MutliHookUpper} fish</code> | `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs:287` |
| <code>Triple Hook for {2 * _fish.MultiHookLower - 1}-{2 * _fish.MutliHookUpper - 1} fish</code> | `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs:289` |

#### `GatherBuddy/Plugin/Communicator.cs`（6）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Could not save {objectType}</code> | `GatherBuddy/Plugin/Communicator.cs:115` |
| <code>to Clipboard.</code> | `GatherBuddy/Plugin/Communicator.cs:115` |
| <code>Please supply a (partial) {itemType} name,</code> | `GatherBuddy/Plugin/Communicator.cs:218` |
| <code>Bait</code> | `GatherBuddy/Plugin/Communicator.cs:229` |
| <code>The gather group</code> | `GatherBuddy/Plugin/Communicator.cs:235` |
| <code>does not exist.</code> | `GatherBuddy/Plugin/Communicator.cs:235` |

#### `GatherBuddy/Plugin/Executor.cs`（10）
| 原始候選字串 | 位置 |
|---|---:|
| <code>No previous gather command registered.</code> | `GatherBuddy/Plugin/Executor.cs:110` |
| <code>Umbral item {item.Name[GatherBuddy.Language]} will be gathered during {umbralInfo.Value.Weather} weather in Diadem.</code> | `GatherBuddy/Plugin/Executor.cs:160` |
| <code>No job type associated with location</code> | `GatherBuddy/Plugin/Executor.cs:231` |
| <code>No gear set for</code> | `GatherBuddy/Plugin/Executor.cs:237` |
| <code>Auto-gathering disabled.</code> | `GatherBuddy/Plugin/Executor.cs:367` |
| <code>Auto-gathering enabled.</code> | `GatherBuddy/Plugin/Executor.cs:367` |
| <code>Auto-gathering enabled.</code> | `GatherBuddy/Plugin/Executor.cs:371` |
| <code>Auto-gathering disabled.</code> | `GatherBuddy/Plugin/Executor.cs:375` |
| <code>has no valid aetheryte.</code> | `GatherBuddy/Plugin/Executor.cs:453` |
| <code>Not attuned to any aetheryte in</code> | `GatherBuddy/Plugin/Executor.cs:460` |

#### `GatherBuddy/SeFunctions/Teleporter.cs`（1）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Could not teleport to</code> | `GatherBuddy/SeFunctions/Teleporter.cs:39` |

### P0：主要操作 UI

#### `GatherBuddy/GatherHelper/GatherWindow.Ui.cs`（3）
| 原始候選字串 | 位置 |
|---|---:|
| <code>{item.Name[GatherBuddy.Language]}{quantityText}</code> | `GatherBuddy/GatherHelper/GatherWindow.Ui.cs:188` |
| <code>Auto-Gather: {GatherBuddy.AutoGather.AutoStatus}</code> | `GatherBuddy/GatherHelper/GatherWindow.Ui.cs:372` |
| <code>Click to enable/disable auto-gather. Right click to toggle interface</code> | `GatherBuddy/GatherHelper/GatherWindow.Ui.cs:381` |

#### `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs`（13）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Create a new auto-gather list.</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:93` |
| <code>Import an auto-gather list from clipboard.</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:107` |
| <code>Move Up</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:125` |
| <code>Move Down</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:131` |
| <code>Delete List</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:137` |
| <code>Duplicate List</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:143` |
| <code>Disable</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:154` |
| <code>Enable</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:154` |
| <code>Export to Clipboard</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:160` |
| <code>Auto-gather list</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:167` |
| <code>Auto-gather list</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:171` |
| <code>Create Subfolder</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:179` |
| <code>Delete Folder</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:194` |

#### `GatherBuddy/Gui/Interface.AutoGatherTab.cs`（29）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Copy current auto-gather list to clipboard.</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:140` |
| <code>Auto-gather list</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:148` |
| <code>Auto-gather list</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:152` |
| <code>Import From Artisan</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:158` |
| <code>artisanImport</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:165` |
| <code>ArtisanListsChild</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:176` |
| <code>{kvp.Value}</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:180` |
| <code>Importing &#x27;{kvp.Value}&#x27; from Artisan...</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:182` |
| <code>{kvp.Value} ({kvp.Key})↵(Click to import to new auto-gather list)</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:186` |
| <code>Import from TeamCraft</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:195` |
| <code>Populate list from clipboard contents (TeamCraft format)</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:195` |
| <code>Error importing auto-gather list</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:253` |
| <code>Enabled</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:284` |
| <code>Fallback</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:288` |
| <code>{list.Items.Count} Items in List</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:294` |
| <code>Delete this item from the list</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:311` |
| <code>Inventory:</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:328` |
| <code>{invTotal} /</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:330` |
| <code>{invTotal} /</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:331` |
| <code>AutoGatherListItem</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:348` |
| <code>AutoGatherListItem</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:356` |
| <code>Add this item at the end of the list</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:370` |
| <code>Disable</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:380` |
| <code>Enable</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:380` |
| <code>all items in the list</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:380` |
| <code>AutoGatherLists</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:392` |
| <code>Auto-Gather</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:393` |
| <code>AutoGatherListSelector</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:404` |
| <code>List Details</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:422` |

#### `GatherBuddy/Gui/Interface.ConfigTab.cs`（185）
| 原始候選字串 | 位置 |
|---|---:|
| <code>{jobName} Set</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:41` |
| <code>Set the name of your {jobName.ToLowerInvariant()} set. Can also be the numerical id instead.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:47` |
| <code>Enable Gathering Window Interaction (DISABLING THIS IS UNSUPPORTED)</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:65` |
| <code>Go home when done</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:71` |
| <code>Uses the &#x27;/li auto&#x27; command to take you home when done gathering</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:71` |
| <code>Go home when idle</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:75` |
| <code>Uses the &#x27;/li auto&#x27; command to take you home when waiting for timed nodes</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:75` |
| <code>Use skills for fallback items</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:82` |
| <code>Use skills when gathering items from fallback presets</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:82` |
| <code>Abandon nodes without needed items</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:87` |
| <code>Check Retainer Inventories</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:94` |
| <code>Use Allagan Tools to check retainer inventories when doing inventory calculations</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:94` |
| <code>Playback Volume</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:104` |
| <code>Play a sound when auto-gathering shuts down because your list is complete</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:119` |
| <code>Play a sound when done gathering</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:119` |
| <code>Repair gear when it is almost broken</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:123` |
| <code>Repair gear when needed</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:123` |
| <code>Repair Threshold</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:130` |
| <code>The percentage of durability at which you will repair your gear.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:136` |
| <code>Max Fishing Spot Minutes</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:143` |
| <code>The maximum number of minutes you will fish at a fishing spot.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:149` |
| <code>Pause GBR automatically when AutoRetainer has retainers to process during Multi-mode</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:154` |
| <code>Wait for AutoRetainer Multi-mode</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:154` |
| <code>AutoRetainer Threshold (Seconds)</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:164` |
| <code>How many seconds before a retainer venture completes GBR should pause and wait for MultiMode.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:170` |
| <code>Delay AutoRetainer for timed nodes</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:174` |
| <code>Lifestream Command</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:183` |
| <code>Opt-in to fishing data collection</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:196` |
| <code>Enable materia extraction</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:204` |
| <code>Enable Aetherial Reduction</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:210` |
| <code>Disable map marker navigation</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:216` |
| <code>Whether or not to navigate using map markers (timed nodes only)</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:216` |
| <code>Far Node Filter Distance</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:223` |
| <code>Timed Node Precognition (Seconds)</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:237` |
| <code>How far in advance of the node actually being up GBR should consider the node to be up</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:243` |
| <code>Execution delay (Milliseconds)</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:250` |
| <code>Delay executing each action by the specified amount.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:256` |
| <code>Gather any crystals when The Giving Land is off cooldown</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:260` |
| <code>Mount Up Distance</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:269` |
| <code>The distance at which you will mount up to move to a node.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:275` |
| <code>Move while mounting up</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:279` |
| <code>Anti-Stuck Cooldown</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:288` |
| <code>The time in seconds before the navigation system will reset if you are stuck.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:294` |
| <code>Force Walking</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:298` |
| <code>Force walking to nodes instead of using mounts.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:298` |
| <code>Use vnavmesh Navigation</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:302` |
| <code>Use vnavmesh Navigation to move your character automatically</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:302` |
| <code>Stuck Threshold</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:309` |
| <code>The time in seconds before the navigation system will consider you stuck.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:315` |
| <code>Item Sorting Method</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:323` |
| <code>What method to use when sorting items internally</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:324` |
| <code>Open Config UI On Start</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:343` |
| <code>Lock Config UI Movement</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:348` |
| <code>Lock Config UI Size</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:357` |
| <code>Escape Closes Main Window</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:366` |
| <code>Enable Gear Change</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:375` |
| <code>Enable Teleport</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:380` |
| <code>Open Map With Location</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:385` |
| <code>Place Flag Marker on Map</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:390` |
| <code>Print Map Location</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:395` |
| <code>Place Custom Waymarks</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:400` |
| <code>Print Node Uptimes On Gather</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:405` |
| <code>Skip Nearby Teleports</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:410` |
| <code>Show Status Line</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:415` |
| <code>Hide GatherClippy Button</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:420` |
| <code>Add In-Game Context Menus</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:441` |
| <code>Preferred Job</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:457` |
| <code>No Preference</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:465` |
| <code>Print Clipboard Information</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:485` |
| <code>Show Names in Weather Tab</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:491` |
| <code>Enable Alarms</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:497` |
| <code>Toggle all alarms on or off.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:497` |
| <code>Enable Alarms in Duty</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:509` |
| <code>Set whether alarms should trigger while you are bound by a duty.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:509` |
| <code>Enable Alarms Only In-Game</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:513` |
| <code>Set whether alarms should trigger while you are not logged into any character.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:513` |
| <code>Show Fish Timer</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:535` |
| <code>Edit Fish Timer</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:540` |
| <code>Enable Fish Timer Clickthrough</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:545` |
| <code>Hide Uncaught Fish in Fish Timer</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:550` |
| <code>Hide Unavailable Fish in Fish Timer</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:555` |
| <code>Show Uptimes in Fish Timer</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:560` |
| <code>Keep Fish Records</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:565` |
| <code>Use Local Time in Records</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:570` |
| <code>Fish Timer Bite Time Scale</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:578` |
| <code>The fishing timer window bite times are scaled to this value.↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:582` |
| <code>Fish Timer Interval Separators</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:601` |
| <code>The fishing timer window can show a number of interval lines and corresponding seconds between 0 and 16.↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:602` |
| <code>Fish Timer Interval Rounding</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:619` |
| <code>Round the displayed second value to this number of digits past the decimal. ↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:620` |
| <code>Hide Catch Popup</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:634` |
| <code>Show Collectable Hints</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:639` |
| <code>Show Multi Hook Hints</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:644` |
| <code>Enable Fish Stats</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:651` |
| <code>Copy Time Stats when reporting.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:655` |
| <code>Copy Sizes Stats when reporting.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:659` |
| <code>Copy Multi Hook Stats when reporting.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:663` |
| <code>Enable Graphs.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:667` |
| <code>Show Spearfishing Helper</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:673` |
| <code>Show Fish Name Overlay</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:678` |
| <code>Show List of Available Fish</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:683` |
| <code>Show Speed of Fish in Overlay</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:688` |
| <code>Show Center Line</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:693` |
| <code>Show Speed and Size as Text</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:698` |
| <code>Show Fish Names in Fixed Position</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:703` |
| <code>%i%%</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:714` |
| <code>Fish Name Position Percentage</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:714` |
| <code>Show Gather Window</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:727` |
| <code>Anchor Gather Window to Bottom Left</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:732` |
| <code>Show Gather Window Timers</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:737` |
| <code>Show Active Alarms in Gather Window</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:742` |
| <code>Sort Gather Window by Uptime</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:751` |
| <code>Show Only Available Items</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:756` |
| <code>Hide Completed Items</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:761` |
| <code>Hide Gather Window in Duty</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:766` |
| <code>Only Show Gather Window if Holding Key</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:772` |
| <code>Lock Gather Window Position</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:786` |
| <code>Prefer Cheaper Aetherytes</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:821` |
| <code>Prefer Less Travel Time</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:825` |
| <code>Always gather maps when available</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:853` |
| <code>GBR will always grab maps first if it sees one in a node</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:853` |
| <code>Use existing AutoHook presets</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:858` |
| <code>Enable automatic Surface Slap</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:871` |
| <code>Use Surface Slap when GP is Above</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:882` |
| <code>Below</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:889` |
| <code>GP Threshold</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:897` |
| <code>Surface Slap will be used when your GP is above/below this threshold.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:902` |
| <code>Enable automatic Identical Cast</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:910` |
| <code>Use Identical Cast when GP is Above</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:921` |
| <code>Below</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:928` |
| <code>GP Threshold</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:936` |
| <code>Identical Cast will be used when your GP is above/below this threshold.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:941` |
| <code>Use Hook Timers in AutoHook Presets</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:949` |
| <code>Auto Collectables</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:958` |
| <code>Diadem Auto-Aethercannon</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:964` |
| <code>Turn in collectables when AutoGather stops</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:971` |
| <code>Re-enable AutoGather after turning in</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:977` |
| <code>Buy scrip shop items after each turn-in</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:983` |
| <code>Items in purchase queue:</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:993` |
| <code>No items in queue. Add items below.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:998` |
| <code>{purchaseItem.Name}</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1006` |
| <code>{purchaseItem.Name}</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1015` |
| <code>{currentInventory}</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1022` |
| <code>Remove</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1038` |
| <code>Add Item:</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1054` |
| <code>No scrip shop items available. Data may not be loaded.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1058` |
| <code>Select item...</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1062` |
| <code>Search...</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1065` |
| <code>AddItem_{item.Name}</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1073` |
| <code>Manual Preset Generator</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1105` |
| <code>Select Target Fish:</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1110` |
| <code>None</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1113` |
| <code>Search...</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1116` |
| <code>{fish.ItemId}</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1129` |
| <code>Preset Name:</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1146` |
| <code>The preset name should match the fish&#x27;s Item ID for GBR to use it automatically.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1149` |
| <code>Generate Preset</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1152` |
| <code>[GatherBuddy] Generated preset &#x27;{presetName}&#x27; for {fish.Name[GatherBuddy.Language]}</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1168` |
| <code>[GatherBuddy] Failed to generate preset for {fish.Name[GatherBuddy.Language]}</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1172` |
| <code>Config</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1180` |
| <code>Config</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1181` |
| <code>Set up your very own GatherBuddy to your meticulous specifications.↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1182` |
| <code>ConfigTab</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1188` |
| <code>Auto-Gather</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1192` |
| <code>General</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1194` |
| <code>Fishing</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1213` |
| <code>Advanced</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1226` |
| <code>Collectable</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1255` |
| <code>Scrip Shop Purchase List</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1265` |
| <code>General</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1274` |
| <code>Gather Command</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1276` |
| <code>Set Names</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1290` |
| <code>Alarms</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1298` |
| <code>Messages</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1308` |
| <code>Interface</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1323` |
| <code>Config Window</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1325` |
| <code>Fish Timer</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1339` |
| <code>Fish Stats [Testing]</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1358` |
| <code>Gather Window</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1368` |
| <code>Spearfishing Helper</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1385` |
| <code>Colors</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1401` |
| <code>Names in Chat</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1413` |
| <code>Commands in Chat</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1416` |
| <code>Arguments in Chat</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1419` |
| <code>Alarm Message in Chat</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1422` |

#### `GatherBuddy/Gui/Interface.Header.cs`（5）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Click to /gather this alarm.</code> | `GatherBuddy/Gui/Interface.Header.cs:85` |
| <code>If this does not correspond to your in-game Eorzea Time, verify that your windows system time is accurate.</code> | `GatherBuddy/Gui/Interface.Header.cs:129` |
| <code>Next Aldenard Ocean Route: {OceanUptime.NextOceanRoute(OceanArea.Aldenard, TimeStamp.UtcNow)}</code> | `GatherBuddy/Gui/Interface.Header.cs:130` |
| <code>Next Othard Ocean Route: {OceanUptime.NextOceanRoute(OceanArea.Othard,     TimeStamp.UtcNow)}</code> | `GatherBuddy/Gui/Interface.Header.cs:131` |
| <code>{weather.Name} ({weather.Id})</code> | `GatherBuddy/Gui/Interface.Header.cs:143` |

#### `GatherBuddy/Gui/Interface.cs`（1）
| 原始候選字串 | 位置 |
|---|---:|
| <code>ConfigTabs</code> | `GatherBuddy/Gui/Interface.cs:54` |

### P1：功能頁面 UI

#### `GatherBuddy/Gui/Interface.AlarmTab.cs`（19）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Delete this Alarm...</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:173` |
| <code>Names are optional and can be used in the alarm message that is printed to chat.</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:180` |
| <code>Enable this Alarm.</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:185` |
| <code>Trigger this alarm this many seconds before the item in question is next available.</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:205` |
| <code>Print a chat message when this alarm is triggered.</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:211` |
| <code>Play this sound effect when this alarm is triggered.</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:221` |
| <code>Currently Triggered</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:234` |
| <code>Enabled</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:247` |
| <code>Enable all disabled alarms, or disable all alarms.</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:260` |
| <code>Add new Alarm...</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:287` |
| <code>Copy current Alarm Group to clipboard.</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:320` |
| <code>Alarm Group</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:328` |
| <code>Alarm Group</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:333` |
| <code>Create Preset</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:337` |
| <code>Create a new Gather Window Preset from this alarm group.</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:337` |
| <code>Alarms</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:352` |
| <code>Alarms</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:353` |
| <code>Do you often find yourself late for a very important date with no time to say hello or goodbye?↵</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:354` |
| <code>Alarm Group Details</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:362` |

#### `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs`（57）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Config Presets</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:292` |
| <code>Configure what actions to use with Auto-Gather.</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:294` |
| <code>Preset Details</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:302` |
| <code>Export</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:308` |
| <code>Check</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:322` |
| <code>Check what presets are used for items from the auto-gather list</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:327` |
| <code>Config Presets Checker</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:330` |
| <code>Items</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:335` |
| <code>Gather List</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:337` |
| <code>Item</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:338` |
| <code>Config Preset</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:339` |
| <code>Close</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:383` |
| <code>Close</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:387` |
| <code>Enabled</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:414` |
| <code>Minimum and maximum item</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:467` |
| <code>level</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:470` |
| <code>Level as shown in the gathering log and the gathering window.</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:472` |
| <code>glv</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:474` |
| <code>Gathering level (hidden stat). Use it to distinguish between different tiers of legendary nodes.</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:476` |
| <code>Node types:</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:512` |
| <code>Regular</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:514` |
| <code>Crystals</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:516` |
| <code>Regular</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:516` |
| <code>Unspoiled</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:517` |
| <code>Collectables</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:519` |
| <code>Unspoiled</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:519` |
| <code>Legendary</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:520` |
| <code>Ephemeral</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:523` |
| <code>Item types:</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:526` |
| <code>Item types:</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:527` |
| <code>Node types:</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:527` |
| <code>Crystals</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:528` |
| <code>Collectables</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:531` |
| <code>Other</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:534` |
| <code>Fish</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:537` |
| <code>ConfigPresetSettings</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:541` |
| <code>General Settings</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:545` |
| <code>Minimum GP for gathering regular items or crystals</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:552` |
| <code>Minimum GP for collecting collectables</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:561` |
| <code>Minimum GP for using actions on collectables</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:567` |
| <code>Always use {ConcatNames(Actions.SolidAge)}</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:573` |
| <code>Manually set collectability scores</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:579` |
| <code>Target collectability score to reach before collecting</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:589` |
| <code>Automatically decide what actions to use</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:605` |
| <code>Hold off spending GP until a node with the best bonuses</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:616` |
| <code>Gathering Actions</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:632` |
| <code>Collectable Actions</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:652` |
| <code>Consumables</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:664` |
| <code>Enabled</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:691` |
| <code>Use only if no items have been gathered from the node yet</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:698` |
| <code>Use only on first step</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:698` |
| <code>Minimum and maximum GP</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:739` |
| <code>Minimum and maximum boon chance</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:781` |
| <code>Minimum initial node integrity</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:788` |
| <code>Minimum yield bonus</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:798` |
| <code>Minimum total yield</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:808` |
| <code>Select {name.ToLower()}</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:830` |

#### `GatherBuddy/Gui/Interface.ContextMenus.cs`（12）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Add to Alarm Preset</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:35` |
| <code>Add to Gather Group</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:62` |
| <code>Add to Gather Window Preset</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:78` |
| <code>Open in GarlandTools</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:123` |
| <code>Open in TeamCraft (Browser)</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:141` |
| <code>Open in TeamCraft (App)</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:144` |
| <code>Open in TeamCraft (Browser)</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:188` |
| <code>Open in TeamCraft (App)</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:191` |
| <code>Create Link</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:208` |
| <code>Add to Auto-Gather List</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:220` |
| <code>Create Link</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:256` |
| <code>Create Link</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:274` |

#### `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs`（5）
| 原始候選字串 | 位置 |
|---|---:|
| <code>No Weather Restrictions</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:333` |
| <code>Unknown Weather Restrictions</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:339` |
| <code>Unknown Catch Method</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:398` |
| <code>Worth {fish.Data.Points} Points</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:538` |
| <code>Item ID: {Data.ItemId}</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:548` |

#### `GatherBuddy/Gui/Interface.FishTab.cs`（7）
| 原始候選字串 | 位置 |
|---|---:|
| <code>None</code> | `GatherBuddy/Gui/Interface.FishTab.cs:319` |
| <code>{item.Data.ItemId}</code> | `GatherBuddy/Gui/Interface.FishTab.cs:557` |
| <code>: string.Empty)}</code> | `GatherBuddy/Gui/Interface.FishTab.cs:569` |
| <code>{item.Data.FishId}{(item.Data.IsSpearFish ?</code> | `GatherBuddy/Gui/Interface.FishTab.cs:569` |
| <code>Fish</code> | `GatherBuddy/Gui/Interface.FishTab.cs:602` |
| <code>Fish</code> | `GatherBuddy/Gui/Interface.FishTab.cs:603` |
| <code>There are plenty of fish in the sea. And the air. And the sand. And the lava. And space, for some reason.↵</code> | `GatherBuddy/Gui/Interface.FishTab.cs:604` |

#### `GatherBuddy/Gui/Interface.GatherGroupTab.cs`（26）
| 原始候選字串 | 位置 |
|---|---:|
| <code>%02d</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:181` |
| <code>%02d</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:187` |
| <code>from</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:202` |
| <code>to</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:206` |
| <code>Eorzea Time</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:210` |
| <code>Delete this item.</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:238` |
| <code>{length} minutes</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:268` |
| <code>{length - minutes} minutes are overwritten by overlap with earlier items.</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:271` |
| <code>Annotation...</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:293` |
| <code>Not all minutes have a corresponding item.</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:304` |
| <code>Add new item...</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:322` |
| <code>Name can not be empty.</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:365` |
| <code>Name is already in use.</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:371` |
| <code>Copy current Gather Group to clipboard.</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:402` |
| <code>Gather Group</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:410` |
| <code>Gather Group</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:414` |
| <code>Create Auto-Gather List</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:418` |
| <code>Create a new Auto-Gather List from this gather group.</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:418` |
| <code>Create Window Preset</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:425` |
| <code>Create a new Gather Window Preset from this gather group.</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:425` |
| <code>Create Alarms</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:432` |
| <code>Create a new Alarm Group from this gather group.</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:432` |
| <code>Restore Default Groups</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:441` |
| <code>Gather Groups</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:459` |
| <code>Gather Groups</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:460` |
| <code>Group Details</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:472` |

#### `GatherBuddy/Gui/Interface.GatherWindowTab.cs`（10）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Copy current gather window preset to clipboard.</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:118` |
| <code>Gather window preset</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:126` |
| <code>Gather window preset</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:130` |
| <code>Create Alarms</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:134` |
| <code>Create a new Alarm Group from this gather window preset.</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:134` |
| <code>Enabled</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:158` |
| <code>Delete this item from the preset...</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:172` |
| <code>GatherWindow</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:200` |
| <code>Gather Window</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:201` |
| <code>Preset Details</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:213` |

#### `GatherBuddy/Gui/Interface.ItemTab.cs`（6）
| 原始候選字串 | 位置 |
|---|---:|
| <code>None</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:179` |
| <code>{item.Data.ItemId}</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:383` |
| <code>{item.Data.GatheringId}</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:395` |
| <code>Gatherables</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:429` |
| <code>Gatherables</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:430` |
| <code>Breaking rocks with a pickaxe or felling trees counts as gathering, why do you ask?↵</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:431` |

#### `GatherBuddy/Gui/Interface.LocationsTab.cs`（9）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Right-click to restore default. ({location.DefaultAetheryte?.Name ??</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:199` |
| <code>%.2f</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:220` |
| <code>Right-click to restore default. ({location.DefaultXCoord / 100f:0.00})</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:224` |
| <code>%.2f</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:248` |
| <code>Right-click to restore default. ({location.DefaultYCoord / 100f:0.00})</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:252` |
| <code>Right-click to restore default. ({location.DefaultRadius})</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:280` |
| <code>Locations</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:382` |
| <code>Locations</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:383` |
| <code>Default locations getting you down?↵</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:384` |

#### `GatherBuddy/Gui/Interface.RecordTab.cs`（19）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Hold Control and right-click to delete...</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:191` |
| <code>Fish Records</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:621` |
| <code>Fish Records</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:622` |
| <code>The records of my fishing prowess have been greatly exaggerated.↵</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:623` |
| <code>{_recordTable.CurrentItems}</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:632` |
| <code>{_recordTable.CurrentItems}</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:635` |
| <code>Cleanup</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:637` |
| <code>Delete all entries that were marked as invalid for some reason,↵</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:643` |
| <code>Copy to Clipboard</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:651` |
| <code>Export all fish records to your clipboard, to share them with other people. This may be a lot</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:653` |
| <code>Import from Clipboard</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:663` |
| <code>Import a set of fish records shared with you from your clipboard. Should automatically skip duplicates.</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:665` |
| <code>Export JSON</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:675` |
| <code>Given a path, export all records as a single JSON file.</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:681` |
| <code>Export TSV</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:691` |
| <code>Given a path, export all records as a single TSV file.</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:697` |
| <code>Copy Caught Fish JSON</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:707` |
| <code>List of</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:711` |
| <code>{ids.Length}/{logFish.Length} caught fish</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:711` |

#### `GatherBuddy/Gui/Interface.StatsPage.cs`（19）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Copy Fish Stats for {CosmicHandler(_selectedSpot)}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:72` |
| <code>Coordinates: ({_selectedSpot.IntegralXCoord}, {_selectedSpot.IntegralYCoord})</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:255` |
| <code>Territory: {_selectedSpot.Territory.Name}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:256` |
| <code>Closest Aetheryte: {_selectedSpot.ClosestAetheryte.Name}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:260` |
| <code>No Aetheryte found nearby.</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:262` |
| <code>Available Fish:</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:267` |
| <code>No fish available.</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:273` |
| <code>Bait: {bait?.Name ??</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:311` |
| <code>{yVal}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:391` |
| <code>{yVal}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:392` |
| <code>Count</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:434` |
| <code>Caught: {count} times</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:461` |
| <code>Percent of baited catches: {percentage:F2}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:467` |
| <code>{c}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:697` |
| <code>{c}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:700` |
| <code>Count</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:718` |
| <code>Fishing Spots Stats</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:769` |
| <code>Fishing Spots Stats</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:770` |
| <code>Aggregator of Fish Record data in a presentable format</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:771` |

#### `GatherBuddy/Gui/Interface.WeatherTab.cs`（4）
| 原始候選字串 | 位置 |
|---|---:|
| <code>{weather.Name} ({weather.Id})</code> | `GatherBuddy/Gui/Interface.WeatherTab.cs:161` |
| <code>Weather</code> | `GatherBuddy/Gui/Interface.WeatherTab.cs:169` |
| <code>Weather</code> | `GatherBuddy/Gui/Interface.WeatherTab.cs:170` |
| <code>Yes, &#x27;Gloom&#x27; is weather.↵</code> | `GatherBuddy/Gui/Interface.WeatherTab.cs:171` |

#### `GatherBuddy/Gui/UiHelpers.cs`（13）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Uptime Dependency</code> | `GatherBuddy/Gui/UiHelpers.cs:84` |
| <code>{uptime.Start}↵{uptime.End}↵{uptime.DurationString()}</code> | `GatherBuddy/Gui/UiHelpers.cs:87` |
| <code>Default</code> | `GatherBuddy/Gui/UiHelpers.cs:122` |
| <code>{table.CurrentItems} / {table.TotalItems} {name} Visible</code> | `GatherBuddy/Gui/UiHelpers.cs:141` |
| <code>{table.TotalColumns - table.VisibleColumns} Columns Hidden</code> | `GatherBuddy/Gui/UiHelpers.cs:145` |
| <code>Reimport Fish Overrides</code> | `GatherBuddy/Gui/UiHelpers.cs:153` |
| <code>Move to Backup</code> | `GatherBuddy/Gui/UiHelpers.cs:164` |
| <code>{GatherBuddy.GameData.OverriddenFish} Fish Overridden</code> | `GatherBuddy/Gui/UiHelpers.cs:179` |
| <code>Click for some help navigating this table.↵</code> | `GatherBuddy/Gui/UiHelpers.cs:210` |
| <code>Button filters like \&quot;Next Uptime\&quot;, \&quot;Node Type\&quot; or \&quot;Fish Type\&quot; allow you to filter specific types on click.</code> | `GatherBuddy/Gui/UiHelpers.cs:227` |
| <code>Those filters are stored across sessions. For columns with active filters, the filter buttons are tinted red.</code> | `GatherBuddy/Gui/UiHelpers.cs:228` |
| <code>You can also re-order the tabs themselves, though that is not stored across sessions.</code> | `GatherBuddy/Gui/UiHelpers.cs:241` |
| <code>Understood</code> | `GatherBuddy/Gui/UiHelpers.cs:244` |

#### `GatherBuddy/Spearfishing/SpearfishingHelper.Ui.cs`（1）
| 原始候選字串 | 位置 |
|---|---:|
| <code>{i.Name[GatherBuddy.Language]} ({i.Size.ToName()} and {i.Speed.ToName()})</code> | `GatherBuddy/Spearfishing/SpearfishingHelper.Ui.cs:143` |

### P2：除錯／開發者 UI

#### `GatherBuddy/AutoGather/AutoGather.Ui.cs`（21）
| 原始候選字串 | 位置 |
|---|---:|
| <code>Enabled</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:32` |
| <code>Status: {GatherBuddy.AutoGather.AutoStatus}</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:37` |
| <code>Navigation: {lastNavString}</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:43` |
| <code>Import Node Offsets from Clipboard</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:49` |
| <code>Export Node Offsets to Clipboard</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:63` |
| <code>Name</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:73` |
| <code>Targetable</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:74` |
| <code>NodeId</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:75` |
| <code>Position</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:76` |
| <code>Distance</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:77` |
| <code>Action</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:78` |
| <code>Unblacklist</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:106` |
| <code>Blacklist</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:119` |
| <code>Navigate</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:132` |
| <code>[GatherBuddyReborn] Auto-Gather is enabled! Unable to navigate.</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:136` |
| <code>Remove Offset</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:146` |
| <code>Navigate to Offset</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:152` |
| <code>[GatherBuddyReborn] Auto-Gather is enabled! Unable to navigate.</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:156` |
| <code>Add Offset</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:166` |
| <code>Select Mount</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:187` |
| <code>Mount Roulette</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:189` |

#### `GatherBuddy/Gui/Interface.DebugTab.cs`（170）
| 原始候選字串 | 位置 |
|---|---:|
| <code>{a.XCoord}-{a.YCoord}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:56` |
| <code>{a.XStream}-{a.YStream}-{a.Plane}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:57` |
| <code>{r.Weather.Name} ({r.Weather.Id})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:66` |
| <code>{n.Territory.Name} ({n.Territory.Id})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:91` |
| <code>{n.IntegralXCoord}-{n.IntegralYCoord}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:92` |
| <code>Unknown</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:93` |
| <code>: &quot;&quot;)}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:111` |
| <code>{f.FishId}{(f.IsSpearFish ?</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:111` |
| <code>: &quot;&quot;)}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:151` |
| <code>{s.Id}{(s.Spearfishing ?</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:151` |
| <code>{s.Territory.Name} ({s.Territory.Id})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:155` |
| <code>Unknown</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:156` |
| <code>{s.IntegralXCoord / 100f:00.00}-{s.IntegralYCoord / 100f:00.00}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:157` |
| <code>{s.SpearfishingSpotData?.IsShadowNode ?? false}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:158` |
| <code>Debug</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:184` |
| <code>Set Weather Dirty</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:186` |
| <code>Set Locations Dirty</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:188` |
| <code>Populate Diadem List</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:190` |
| <code>Test Enhanced Weather</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:207` |
| <code>Time</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:240` |
| <code>Framework Timestamp</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:248` |
| <code>NULL</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:249` |
| <code>Framework Eorzea</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:250` |
| <code>NULL</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:251` |
| <code>Framework Func</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:252` |
| <code>DateTimeOffset</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:254` |
| <code>GatherBuddy TimeStamp</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:256` |
| <code>GatherBuddy EorzeaTime</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:258` |
| <code>Current Computed Weather</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:260` |
| <code>Current True Weather</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:264` |
| <code>Enhanced Weather (ClientStructs)</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:269` |
| <code>Fishing State</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:279` |
| <code>Remote Task State (Upload): {_plugin.FishRecorder.RemoteRecordsUploadTask.Status}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:282` |
| <code>Force Cancellation</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:283` |
| <code>Current Save Changes</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:292` |
| <code>Next Timed Save</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:294` |
| <code>UiState Address</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:298` |
| <code>{(IntPtr)FFXIVClientStructs.FFXIV.Client.Game.UI.UIState.Instance():X}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:299` |
| <code>Event Framework Address</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:300` |
| <code>Fishing Manager Address</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:302` |
| <code>0x{(nint)GatherBuddy.EventFramework.FishingManager:X}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:303` |
| <code>Fishing State</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:304` |
| <code>Num SwimBait</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:306` |
| <code>Selected SwimBait</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:308` |
| <code>NULL</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:309` |
| <code>SwimBait 1</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:310` |
| <code>NULL</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:311` |
| <code>SwimBait 2</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:312` |
| <code>NULL</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:313` |
| <code>SwimBait 3</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:314` |
| <code>NULL</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:315` |
| <code>Bite Type Address</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:316` |
| <code>Bite Type</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:318` |
| <code>Last Fishing State</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:322` |
| <code>Current Step</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:324` |
| <code>Gathering</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:326` |
| <code>Perception</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:328` |
| <code>Start Time</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:330` |
| <code>Current Spot</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:332` |
| <code>{record.FishingSpot?.Name ??</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:333` |
| <code>} ({record.FishingSpot?.Id ?? 0})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:333` |
| <code>Current Mission</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:339` |
| <code>{row.Name.ExtractText()} ({id})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:340` |
| <code>Selected Bait</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:344` |
| <code>{GatherBuddy.GameData.Bait.GetValueOrDefault(baitId, Bait.Unknown).Name} ({baitId})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:346` |
| <code>Current Bait</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:347` |
| <code>{record.Bait.Name} ({record.Bait.Id})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:348` |
| <code>Duration</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:349` |
| <code>BiteType</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:351` |
| <code>HookSet</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:353` |
| <code>Last Catch</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:355` |
| <code>Current Catch</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:358` |
| <code>Fishing Times</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:370` |
| <code>Overall</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:380` |
| <code>Uptimes ({GatherBuddy.GameData.TimedGatherables})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:402` |
| <code>Invalid</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:423` |
| <code>Never</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:428` |
| <code>Always</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:439` |
| <code>Invalid</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:458` |
| <code>Never</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:463` |
| <code>Always</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:474` |
| <code>Alarms</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:482` |
| <code>Enabled</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:495` |
| <code>Dirty</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:497` |
| <code>Next Change (Absolute)</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:499` |
| <code>Next Change (Relative)</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:501` |
| <code>#Alarm Groups</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:503` |
| <code>#Enabled Alarms</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:505` |
| <code>{state} ({TimeInterval.DurationString(state, GatherBuddy.Time.ServerTime, false)})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:510` |
| <code>Waymarks</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:526` |
| <code>Waymark Manager: 0x{GatherBuddy.WaymarkManager.Address:X}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:529` |
| <code>Clear</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:541` |
| <code>Set</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:544` |
| <code>Ocean Routes</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:558` |
| <code>Cosmic Exploration Fishing Missions</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:599` |
| <code>{mission.Id}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:607` |
| <code>Debug</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:615` |
| <code>Debug</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:616` |
| <code>I really hope there is a good reason for you seeing this.</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:617` |
| <code>GatheringTree</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:655` |
| <code>FishingTree</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:662` |
| <code>IPC</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:669` |
| <code>int {GatherBuddy.InternalName}.Version()</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:683` |
| <code>uint {GatherBuddy.InternalName}.Identify(string)</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:690` |
| <code>{_lastItemIdentified,-6}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:693` |
| <code>Identify...</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:696` |
| <code>bool {GatherBuddy.InternalName}.IsAutoGatherEnabled()</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:703` |
| <code>bool {GatherBuddy.InternalName}.IsAutoGatherWaiting()</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:710` |
| <code>string {GatherBuddy.InternalName}.GetAutoGatherStatusText()</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:717` |
| <code>void {GatherBuddy.InternalName}.SetAutoGatherEnabled(bool)</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:724` |
| <code>Toggle</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:726` |
| <code>Subscribe to {GatherBuddy.InternalName}.AutoGatherWaiting</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:734` |
| <code>{(secondsSinceWaiting &gt;= 0 ? $</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:754` |
| <code>Subscribe to {GatherBuddy.InternalName}.AutoGatherEnabledChanged(bool)</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:759` |
| <code>{(secondsSinceEnabled &gt;= 0 ? $</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:784` |
| <code>World Objects</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:788` |
| <code>Gatherables within 200 yalms</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:791` |
| <code>{obj.GameObjectId}: {obj.Name ??</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:797` |
| <code>} - DataId: {obj.DataId}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:797` |
| <code>NavTo</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:799` |
| <code>Saved World Objects</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:808` |
| <code>Saved Gatherables</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:811` |
| <code>{kvp.Key}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:815` |
| <code>{loc}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:819` |
| <code>AutoGather</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:829` |
| <code>Clear Timed Node Memory</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:832` |
| <code>Enabled: {GatherBuddy.AutoGather.Enabled}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:838` |
| <code>Status: {GatherBuddy.AutoGather.AutoStatus}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:839` |
| <code>Navigation: {GatherBuddy.AutoGather.LastNavigationResult}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:840` |
| <code>Current Destination: {GatherBuddy.AutoGather.CurrentDestination}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:841` |
| <code>IsGathering: {GatherBuddy.AutoGather.IsGathering}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:842` |
| <code>IsPathing: {GatherBuddy.AutoGather.IsPathing}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:843` |
| <code>IsPathGenerating: {GatherBuddy.AutoGather.IsPathGenerating}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:844` |
| <code>NavReady: {GatherBuddy.AutoGather.NavReady}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:845` |
| <code>CanAct: {GatherBuddy.AutoGather.CanAct}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:846` |
| <code>BlacklistedNodes: {GatherBuddy.Config.AutoGatherConfig.BlacklistedNodesByTerritoryId.Count}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:847` |
| <code>ItemsToGatherInZone: {GatherBuddy.AutoGather.ItemsToGatherInZone.Count()}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:848` |
| <code>ItemsToGather: {GatherBuddy.AutoGather.ItemsToGather.Count()}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:849` |
| <code>ShouldUseFlag: {GatherBuddy.AutoGather.ShouldUseFlag}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:850` |
| <code>LastIntegrity: {GatherBuddy.AutoGather.LastIntegrity}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:851` |
| <code>LastCollectScore: {GatherBuddy.AutoGather.LastCollectability}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:852` |
| <code>IsCordialOnCooldown: {GatherBuddy.AutoGather.IsCordialOnCooldown}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:853` |
| <code>IsFoodBuffUp: {GatherBuddy.AutoGather.GetIsFoodBuffUp()}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:854` |
| <code>IsPotionBuffUp: {GatherBuddy.AutoGather.GetIsPotionBuffUp()}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:855` |
| <code>IsManualBuffUp: {GatherBuddy.AutoGather.IsManualBuffUp}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:856` |
| <code>IsSquadronManualBuffUp: {GatherBuddy.AutoGather.GetIsSquadronManualBuffUp()}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:857` |
| <code>IsSquadronPassBuffUp: {GatherBuddy.AutoGather.GetIsSquadronPassBuffUp()}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:858` |
| <code>SortingMethodType: {GatherBuddy.Config.AutoGatherConfig.SortingMethod.ToString()}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:859` |
| <code>Min collectability: {addon-&gt;GetComponentByNodeId(13)-&gt;GetTextNodeById(3)-&gt;GetAsAtkTextNode()-&gt;NodeText} {addon-&gt;AtkUnitBase.GetNodeById(13)-&gt;IsVisible()}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:866` |
| <code>Med collectability: {addon-&gt;GetComponentByNodeId(14)-&gt;GetTextNodeById(3)-&gt;GetAsAtkTextNode()-&gt;NodeText} {addon-&gt;AtkUnitBase.GetNodeById(14)-&gt;IsVisible()}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:867` |
| <code>Max collectability: {addon-&gt;GetComponentByNodeId(15)-&gt;GetTextNodeById(3)-&gt;GetAsAtkTextNode()-&gt;NodeText} {addon-&gt;AtkUnitBase.GetNodeById(15)-&gt;IsVisible()}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:868` |
| <code>Timed Node Memory</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:872` |
| <code>, CultureInfo.InvariantCulture)} ET</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:876` |
| <code>{location.Name} {time.End.ConvertToEorzea().DateTime.ToString(</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:876` |
| <code>Visited Nodes</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:880` |
| <code>{pos}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:884` |
| <code>Far Nodes Seen So Far</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:888` |
| <code>{pos}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:892` |
| <code>Items to Gather</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:896` |
| <code>, CultureInfo.InvariantCulture))} ET; Quantity: {x.Quantity}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:900` |
| <code>: x.Time.End.ConvertToEorzea().DateTime.ToString(</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:900` |
| <code>Item: {x.Item.Name}; Location: {x.Node.Name}; Valid until: {(x.Time == TimeInterval.Always ?</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:900` |
| <code>Mark Visited</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:904` |
| <code>Gather Window Reader</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:910` |
| <code>Reflection</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:955` |
| <code>Artisan Assembly Enabled: {exporter.ArtisanAssemblyEnabled}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:959` |
| <code>Artisan Instance: {exporter.ArtisanAssemblyInstance}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:962` |
| <code>Start ID: {GatherBuddy.GameData.FishingSpots.GetValueOrDefault(_startId)?.Name}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:971` |
| <code>End ID: {GatherBuddy.GameData.FishingSpots.GetValueOrDefault(_endId)?.Name}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:972` |
| <code>Copy Most Recent Unknown Fish Data</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:975` |

## 第二輪深入盤點
第一輪只抓取直接傳入顯示／聊天 API 的同一行 literal。第二輪再追查間接 UI literal、`AutoStatus`、command help、SeString 組裝片段、顯示 converter、預設聊天格式及 UI 直接使用的 enum `ToString()`。

### 第二輪新增來源統計
| 類型 | 候選位置 | 為何第一輪容易漏掉 |
|---|---:|---|
| 間接 UI literal | 699 | 先指派給變數、constructor、table header、filter 或匯出器，再由其他方法顯示。 |
| AutoGather 狀態文字 | 72 | 寫入 `AutoStatus`，由 status line／Gather Window 間接顯示。 |
| CommandInfo help fragment | 9 | `HelpMessage` 可跨多行並由 Dalamud command help 顯示。 |
| SeString 組裝片段 | 44 | 多個 `AddText`／`Print` 片段在執行期才組成一句話。 |
| 顯示 converter／預設格式 | 88 | `ToName()`、patch name、spearfish size/speed、chat format 等間接輸出。 |

> 各類別可能重疊，因此不能把這些數字與第一輪 671 筆直接相加視為唯一字串總數。第二輪的價值是補足來源類型，而不是產生虛假的精確總數。

### 動態 enum `ToString()` 暴露點
以下沒有固定 string literal 可抽取，但會把英文 enum member 名稱直接顯示給玩家，實作本地化時必須改成 converter／localization key：
| 動態來源 | 主要位置 | 目前可能顯示 |
|---|---|---|
| `AutoGatherConfig.SortingType.ToString()` | `Interface.ConfigTab.cs:323,328,334` | `Location`、`None` |
| `GatheringType.ToString()` | `Interface.ConfigTab.cs:455,471,477`; `Interface.ItemTab.cs:225`; `Interface.LocationsTab.cs:101`; chat errors | `Miner`、`Botanist`、`Multiple` 等 |
| `NodeType.ToString()` | `Interface.ItemTab.cs:255` | 節點類型 enum member |
| `FishRestrictions` flags | `Interface.FishTab.cs:110` | flags 的英文 member 名稱 |
| 採集物 flags | `Interface.ItemTab.cs:88` | flags 的英文 member 名稱 |
| `FishRecord.Tug.ToString()` | `Interface.RecordTab.cs:241,584` | 咬鉤／拉力 enum member |
| `Effects.ToString()` | `Interface.RecordTab.cs:506` | 釣魚效果／紀錄 flag 名稱 |
| `record.Hook.ToString()` | `Interface.RecordTab.cs:585` | 匯出時使用英文 hook enum member；UI 另有 `ToName()` |
| `AutoStatus` | `GatherWindow.Ui.cs:372`; `Interface.DebugTab.cs:839` | 由下表列出的英文執行狀態 |

### AutoGather 狀態文字（完整補充）
這些是一般玩家高頻看到的文字，應提升到 P0；相同文字保留不同來源位置，方便遷移。
| 狀態字串 | 位置 |
|---|---:|
| <code>Calculating best action sequence...</code> | `GatherBuddy/AutoGather/AutoGather.Actions.cs:441` |
| <code>Idle...</code> | `GatherBuddy/AutoGather/AutoGather.cs:143` |
| <code>Waiting for Navmesh...</code> | `GatherBuddy/AutoGather/AutoGather.cs:380` |
| <code>vnavmesh communication failed. Do you have it installed??</code> | `GatherBuddy/AutoGather/AutoGather.cs:387` |
| <code>Refreshing timers...</code> | `GatherBuddy/AutoGather/AutoGather.cs:409` |
| <code>Gathering...</code> | `GatherBuddy/AutoGather/AutoGather.cs:416` |
| <code>Player is busy...</code> | `GatherBuddy/AutoGather/AutoGather.cs:416` |
| <code>Gathering...</code> | `GatherBuddy/AutoGather/AutoGather.cs:497` |
| <code>Advanced unstuck in progress!</code> | `GatherBuddy/AutoGather/AutoGather.cs:536` |
| <code>Advanced unstuck in progress!</code> | `GatherBuddy/AutoGather/AutoGather.cs:614` |
| <code>Generating path...</code> | `GatherBuddy/AutoGather/AutoGather.cs:620` |
| <code>Waiting in Diadem for umbral weather...</code> | `GatherBuddy/AutoGather/AutoGather.cs:741` |
| <code>Traveling to Diadem for umbral items...</code> | `GatherBuddy/AutoGather/AutoGather.cs:761` |
| <code>No available items to gather</code> | `GatherBuddy/AutoGather/AutoGather.cs:814` |
| <code>Waiting for Gathering Point... (No Nav Mode)</code> | `GatherBuddy/AutoGather/AutoGather.cs:833` |
| <code>Closing gathering window before teleport...</code> | `GatherBuddy/AutoGather/AutoGather.cs:851` |
| <code>Using aethernet...</code> | `GatherBuddy/AutoGather/AutoGather.cs:855` |
| <code>Closing fishing before teleport...</code> | `GatherBuddy/AutoGather/AutoGather.cs:906` |
| <code>Closing gathering window before teleport...</code> | `GatherBuddy/AutoGather/AutoGather.cs:913` |
| <code>Teleporting to housing ward...</code> | `GatherBuddy/AutoGather/AutoGather.cs:918` |
| <code>Moving to aetheryte...</code> | `GatherBuddy/AutoGather/AutoGather.cs:953` |
| <code>Closing gathering window before teleport...</code> | `GatherBuddy/AutoGather/AutoGather.cs:961` |
| <code>Teleporting...</code> | `GatherBuddy/AutoGather/AutoGather.cs:965` |
| <code>Moving to Diadem NPC...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1015` |
| <code>Install Lifestream or teleport to {next.First().Location.Territory.Name} manually</code> | `GatherBuddy/AutoGather/AutoGather.cs:1080` |
| <code>Manual teleporting required</code> | `GatherBuddy/AutoGather/AutoGather.cs:1082` |
| <code>Install Lifestream to access housing wards</code> | `GatherBuddy/AutoGather/AutoGather.cs:1089` |
| <code>Can not teleport when bound by duty</code> | `GatherBuddy/AutoGather/AutoGather.cs:1171` |
| <code>Waiting in Diadem for next umbral weather...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1187` |
| <code>Waiting for current action to complete before teleport...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1205` |
| <code>Waiting for current tasks to complete before teleport...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1211` |
| <code>Waiting after recent node interaction before teleport...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1217` |
| <code>Teleporting...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1221` |
| <code>Fell out of control loop unexpectedly. Please report this error.</code> | `GatherBuddy/AutoGather/AutoGather.cs:1291` |
| <code>Closing fishing before teleport...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1331` |
| <code>Teleporting to housing ward...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1336` |
| <code>Moving to aetheryte...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1369` |
| <code>Closing fishing before teleport...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1382` |
| <code>Teleporting...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1386` |
| <code>Can not teleport when bound by duty</code> | `GatherBuddy/AutoGather/AutoGather.cs:1404` |
| <code>Moving to Diadem NPC...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1436` |
| <code>Closing fishing before teleport...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1501` |
| <code>Teleporting...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1506` |
| <code>Stopping fishing to change target...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1524` |
| <code>Stopping fishing to relocate to new spot...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1572` |
| <code>Moving to new fishing spot...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1577` |
| <code>Fishing...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1585` |
| <code>Can&#x27;t land here, finding landable spot...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1603` |
| <code>Dismounting...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1608` |
| <code>Adjusting rotation...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1621` |
| <code>Fishing...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1637` |
| <code>Moving to fishing spot...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1645` |
| <code>Stopping fishing to change target...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1653` |
| <code>Rushing to umbral node {nodeId} (Weather: {currentUmbralWeather}, {distance:F0}y)...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1699` |
| <code>Targeting umbral nodes (Weather: {(UmbralNodes.UmbralWeatherType)currentWeather})...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1761` |
| <code>Moving to Diadem node ({distance:F0}y)...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1798` |
| <code>Searching for next Diadem node...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1830` |
| <code>Not in Diadem, aborting...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1835` |
| <code>Moving to next Diadem node ({distance:F0}y)...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1854` |
| <code>No suitable Diadem nodes found, waiting...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1869` |
| <code>Moving to node...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1907` |
| <code>Moving to far node...</code> | `GatherBuddy/AutoGather/AutoGather.cs:1923` |
| <code>Waiting on flag show up</code> | `GatherBuddy/AutoGather/AutoGather.cs:1957` |
| <code>Waiting for retainers ({closestTime.Value}s remaining)...</code> | `GatherBuddy/AutoGather/AutoGather.cs:2361` |
| <code>Waiting for character change to complete...</code> | `GatherBuddy/AutoGather/AutoGather.cs:2383` |
| <code>Relogging to {charName}@{worldName}...</code> | `GatherBuddy/AutoGather/AutoGather.cs:2395` |
| <code>Waiting for player to be ready...</code> | `GatherBuddy/AutoGather/AutoGather.cs:2424` |
| <code>Waiting for GP to regenerate...</code> | `GatherBuddy/AutoGather/AutoGather.Movement.cs:118` |
| <code>Aetherial reduction</code> | `GatherBuddy/AutoGather/AutoGather.Purify.cs:67` |
| <code>Repairing...</code> | `GatherBuddy/AutoGather/AutoGather.Repair.cs:95` |
| <code>Repairing...</code> | `GatherBuddy/AutoGather/AutoGather.Repair.cs:152` |
| <code>Idle</code> | `GatherBuddy/AutoGather/AutoGather.Var.cs:151` |

### Slash command help（完整補充）
命令名稱與參數 token 不翻譯，但 help sentence 可以翻譯。
| 原始片段 | 位置／來源 |
|---|---|
| <code>Use to open the GatherBuddy interface.</code> | `GatherBuddy/GatherBuddy.Commands.cs:38`（CommandInfo.HelpMessage） |
| <code>Use to open the GatherBuddy interface.</code> | `GatherBuddy/GatherBuddy.Commands.cs:44`（CommandInfo.HelpMessage） |
| <code>Mark the nearest node containing the item supplied, teleport to the nearest aetheryte, equip appropriate gear.↵</code> | `GatherBuddy/GatherBuddy.Commands.cs:50`（CommandInfo.HelpMessage） |
| <code>You can use &#x27;alarm&#x27; to gather the last triggered alarm or &#x27;next&#x27; to gather the same item as before, but in the next-best location.</code> | `GatherBuddy/GatherBuddy.Commands.cs:50`（CommandInfo.HelpMessage） |
| <code>Mark the nearest botanist node containing the item supplied, teleport to the nearest aetheryte, equip appropriate gear.</code> | `GatherBuddy/GatherBuddy.Commands.cs:57`（CommandInfo.HelpMessage） |
| <code>Mark the nearest miner node containing the item supplied, teleport to the nearest aetheryte, equip appropriate gear.</code> | `GatherBuddy/GatherBuddy.Commands.cs:64`（CommandInfo.HelpMessage） |
| <code>Mark the nearest fishing spot containing the fish supplied, teleport to the nearest aetheryte and equip fishing gear.</code> | `GatherBuddy/GatherBuddy.Commands.cs:71`（CommandInfo.HelpMessage） |
| <code>Teleport to the node of a group corresponding to current time. Use /gathergroup for more details.</code> | `GatherBuddy/GatherBuddy.Commands.cs:78`（CommandInfo.HelpMessage） |
| <code>Some quick toggles for config options. Use without argument for help.</code> | `GatherBuddy/GatherBuddy.Commands.cs:84`（CommandInfo.HelpMessage） |
| <code>Use</code> | `GatherBuddy/GatherBuddy.Commands.cs:216`（short command help） |
| <code>with one of the following arguments:↵</code> | `GatherBuddy/GatherBuddy.Commands.cs:217`（short command help） |
| <code>window</code> | `GatherBuddy/GatherBuddy.Commands.cs:218`（short command help） |
| <code>- Toggle the Gather Window on or off.↵</code> | `GatherBuddy/GatherBuddy.Commands.cs:218`（short command help） |
| <code>alarm</code> | `GatherBuddy/GatherBuddy.Commands.cs:219`（short command help） |
| <code>- Toggle Alarms on or off.↵</code> | `GatherBuddy/GatherBuddy.Commands.cs:219`（short command help） |
| <code>spear</code> | `GatherBuddy/GatherBuddy.Commands.cs:220`（short command help） |
| <code>- Toggle the Spearfishing Helper on or off.↵</code> | `GatherBuddy/GatherBuddy.Commands.cs:220`（short command help） |
| <code>fish</code> | `GatherBuddy/GatherBuddy.Commands.cs:221`（short command help） |
| <code>- Toggle the Fish Timer window on or off.↵</code> | `GatherBuddy/GatherBuddy.Commands.cs:221`（short command help） |
| <code>edit</code> | `GatherBuddy/GatherBuddy.Commands.cs:222`（short command help） |
| <code>- Toggle edit mode for the fish timer.↵</code> | `GatherBuddy/GatherBuddy.Commands.cs:222`（short command help） |
| <code>unlock</code> | `GatherBuddy/GatherBuddy.Commands.cs:223`（short command help） |
| <code>- Unlock the main window position and size.</code> | `GatherBuddy/GatherBuddy.Commands.cs:223`（short command help） |
| <code>Please use with</code> | `GatherBuddy/GatherGroup/GatherGroupManager.cs:41`（gather-group help） |
| <code>/gathergroup</code> | `GatherBuddy/GatherGroup/GatherGroupManager.cs:42`（gather-group help） |
| <code>[Name]</code> | `GatherBuddy/GatherGroup/GatherGroupManager.cs:43`（gather-group help） |
| <code>[optional: Eorzea Minute Offset]↵</code> | `GatherBuddy/GatherGroup/GatherGroupManager.cs:44`（gather-group help） |
| <code>Available groups are:↵</code> | `GatherBuddy/GatherGroup/GatherGroupManager.cs:45`（gather-group help） |
| <code>{value.Name}</code> | `GatherBuddy/GatherGroup/GatherGroupManager.cs:48`（gather-group help） |
| <code>- {value.Description}↵</code> | `GatherBuddy/GatherGroup/GatherGroupManager.cs:49`（gather-group help） |

### 聊天 SeString 組裝片段（完整補充）
翻譯時不能只逐片替換，應把完整句型改為帶 placeholder 的 localization template，否則中文語序會被英文片段順序綁死。
| 原始片段 | 位置 |
|---|---:|
| <code>{(char)SeIconChar.LinkMarker}</code> | `GatherBuddy/Plugin/Communicator.cs:39` |
| <code>will be up in</code> | `GatherBuddy/Plugin/Communicator.cs:54` |
| <code>will be up for the next</code> | `GatherBuddy/Plugin/Communicator.cs:58` |
| <code>Could not save {objectType}</code> | `GatherBuddy/Plugin/Communicator.cs:115` |
| <code>to Clipboard.</code> | `GatherBuddy/Plugin/Communicator.cs:115` |
| <code>&lt;Unnamed&gt;</code> | `GatherBuddy/Plugin/Communicator.cs:119` |
| <code>saved to Clipboard.</code> | `GatherBuddy/Plugin/Communicator.cs:119` |
| <code>Next up in</code> | `GatherBuddy/Plugin/Communicator.cs:132` |
| <code>Currently up for the next</code> | `GatherBuddy/Plugin/Communicator.cs:135` |
| <code>Could not find item corresponding to \&quot;</code> | `GatherBuddy/Plugin/Communicator.cs:180` |
| <code>\&quot;.</code> | `GatherBuddy/Plugin/Communicator.cs:180` |
| <code>No associated location or attuned aetheryte found for</code> | `GatherBuddy/Plugin/Communicator.cs:202` |
| <code>with condition</code> | `GatherBuddy/Plugin/Communicator.cs:209` |
| <code>Please supply a (partial) {itemType} name,</code> | `GatherBuddy/Plugin/Communicator.cs:218` |
| <code>or</code> | `GatherBuddy/Plugin/Communicator.cs:220` |
| <code>for</code> | `GatherBuddy/Plugin/Communicator.cs:222` |
| <code>Bait</code> | `GatherBuddy/Plugin/Communicator.cs:229` |
| <code>could not be equipped because you do not carry it.</code> | `GatherBuddy/Plugin/Communicator.cs:231` |
| <code>The gather group</code> | `GatherBuddy/Plugin/Communicator.cs:235` |
| <code>does not exist.</code> | `GatherBuddy/Plugin/Communicator.cs:235` |
| <code>The gather group</code> | `GatherBuddy/Plugin/Communicator.cs:240` |
| <code>has no item corresponding to the eorzea time</code> | `GatherBuddy/Plugin/Communicator.cs:242` |
| <code>{offset}</code> | `GatherBuddy/Plugin/Communicator.cs:270` |

### 顯示 converter 與預設格式（完整補充）
| 原始字串 | 位置 |
|---|---:|
| <code>Unknown</code> | `GatherBuddy.GameData/Enums/HookSet.cs:24` |
| <code>Precise</code> | `GatherBuddy.GameData/Enums/HookSet.cs:25` |
| <code>Powerful</code> | `GatherBuddy.GameData/Enums/HookSet.cs:26` |
| <code>Regular</code> | `GatherBuddy.GameData/Enums/HookSet.cs:27` |
| <code>Double</code> | `GatherBuddy.GameData/Enums/HookSet.cs:28` |
| <code>Triple</code> | `GatherBuddy.GameData/Enums/HookSet.cs:29` |
| <code>Stellar</code> | `GatherBuddy.GameData/Enums/HookSet.cs:30` |
| <code>None</code> | `GatherBuddy.GameData/Enums/HookSet.cs:31` |
| <code>Invalid</code> | `GatherBuddy.GameData/Enums/HookSet.cs:32` |
| <code>Unknown Size</code> | `GatherBuddy.GameData/Enums/SpearfishSize.cs:19` |
| <code>Small</code> | `GatherBuddy.GameData/Enums/SpearfishSize.cs:20` |
| <code>Average</code> | `GatherBuddy.GameData/Enums/SpearfishSize.cs:21` |
| <code>Large</code> | `GatherBuddy.GameData/Enums/SpearfishSize.cs:22` |
| <code>No Size</code> | `GatherBuddy.GameData/Enums/SpearfishSize.cs:23` |
| <code>Unknown Speed</code> | `GatherBuddy.GameData/Enums/SpearfishSpeed.cs:28` |
| <code>Super Slow</code> | `GatherBuddy.GameData/Enums/SpearfishSpeed.cs:29` |
| <code>Extremely Slow</code> | `GatherBuddy.GameData/Enums/SpearfishSpeed.cs:30` |
| <code>Very Slow</code> | `GatherBuddy.GameData/Enums/SpearfishSpeed.cs:31` |
| <code>Slow</code> | `GatherBuddy.GameData/Enums/SpearfishSpeed.cs:32` |
| <code>Average</code> | `GatherBuddy.GameData/Enums/SpearfishSpeed.cs:33` |
| <code>Fast</code> | `GatherBuddy.GameData/Enums/SpearfishSpeed.cs:34` |
| <code>Very Fast</code> | `GatherBuddy.GameData/Enums/SpearfishSpeed.cs:35` |
| <code>Extremely Fast</code> | `GatherBuddy.GameData/Enums/SpearfishSpeed.cs:36` |
| <code>Super Fast</code> | `GatherBuddy.GameData/Enums/SpearfishSpeed.cs:37` |
| <code>Hyper Fast</code> | `GatherBuddy.GameData/Enums/SpearfishSpeed.cs:38` |
| <code>Mega Fast</code> | `GatherBuddy.GameData/Enums/SpearfishSpeed.cs:39` |
| <code>No Speed</code> | `GatherBuddy.GameData/Enums/SpearfishSpeed.cs:40` |
| <code>{(ushort)speed}</code> | `GatherBuddy.GameData/Enums/SpearfishSpeed.cs:41` |
| <code>{value.ToMajor()}.{value.ToMinor()}</code> | `GatherBuddy.GameData/Enums/Patch.cs:101` |
| <code>A Realm Reborn</code> | `GatherBuddy.GameData/Enums/Patch.cs:107` |
| <code>A Realm Awoken</code> | `GatherBuddy.GameData/Enums/Patch.cs:108` |
| <code>Through The Maelstrom</code> | `GatherBuddy.GameData/Enums/Patch.cs:109` |
| <code>Defenders Of Eorzea</code> | `GatherBuddy.GameData/Enums/Patch.cs:110` |
| <code>Dreams Of Ice</code> | `GatherBuddy.GameData/Enums/Patch.cs:111` |
| <code>Before The Fall</code> | `GatherBuddy.GameData/Enums/Patch.cs:112` |
| <code>Heavensward</code> | `GatherBuddy.GameData/Enums/Patch.cs:113` |
| <code>As Goes Light, So Goes Darkness</code> | `GatherBuddy.GameData/Enums/Patch.cs:114` |
| <code>The Gears Of Change</code> | `GatherBuddy.GameData/Enums/Patch.cs:115` |
| <code>Revenge Of The Horde</code> | `GatherBuddy.GameData/Enums/Patch.cs:116` |
| <code>Soul Surrender</code> | `GatherBuddy.GameData/Enums/Patch.cs:117` |
| <code>The Far Edge Of Fate</code> | `GatherBuddy.GameData/Enums/Patch.cs:118` |
| <code>Stormblood</code> | `GatherBuddy.GameData/Enums/Patch.cs:119` |
| <code>The Legend Returns</code> | `GatherBuddy.GameData/Enums/Patch.cs:120` |
| <code>Rise Of A New Sun</code> | `GatherBuddy.GameData/Enums/Patch.cs:121` |
| <code>Under The Moonlight</code> | `GatherBuddy.GameData/Enums/Patch.cs:122` |
| <code>Prelude In Violet</code> | `GatherBuddy.GameData/Enums/Patch.cs:123` |
| <code>A Requiem For Heroes</code> | `GatherBuddy.GameData/Enums/Patch.cs:124` |
| <code>Shadowbringers</code> | `GatherBuddy.GameData/Enums/Patch.cs:125` |
| <code>Vows Of Virtue, Deeds Of Cruelty</code> | `GatherBuddy.GameData/Enums/Patch.cs:126` |
| <code>Echoes Of A Fallen Star</code> | `GatherBuddy.GameData/Enums/Patch.cs:127` |
| <code>Reflections In Crystal</code> | `GatherBuddy.GameData/Enums/Patch.cs:128` |
| <code>Futures Rewritten</code> | `GatherBuddy.GameData/Enums/Patch.cs:129` |
| <code>Death Unto Dawn</code> | `GatherBuddy.GameData/Enums/Patch.cs:130` |
| <code>Endwalker</code> | `GatherBuddy.GameData/Enums/Patch.cs:131` |
| <code>Newfound Adventure</code> | `GatherBuddy.GameData/Enums/Patch.cs:132` |
| <code>Buried Memory</code> | `GatherBuddy.GameData/Enums/Patch.cs:133` |
| <code>Gods Revel, Lands Tremble</code> | `GatherBuddy.GameData/Enums/Patch.cs:134` |
| <code>The Dark Throne</code> | `GatherBuddy.GameData/Enums/Patch.cs:135` |
| <code>Growing Light</code> | `GatherBuddy.GameData/Enums/Patch.cs:136` |
| <code>Dawntrail</code> | `GatherBuddy.GameData/Enums/Patch.cs:137` |
| <code>Crossroads</code> | `GatherBuddy.GameData/Enums/Patch.cs:138` |
| <code>Seekers of Eternity</code> | `GatherBuddy.GameData/Enums/Patch.cs:139` |
| <code>The Promise of Tomorrow</code> | `GatherBuddy.GameData/Enums/Patch.cs:140` |
| <code>Unknown</code> | `GatherBuddy.GameData/Enums/Patch.cs:141` |
| <code>Sunset</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:313` |
| <code>Sunset or Night</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:314` |
| <code>Sunset or Day</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:315` |
| <code>Night</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:316` |
| <code>Day or Night</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:317` |
| <code>Day</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:318` |
| <code>Unknown Uptime</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:319` |
| <code>↵</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:32` |
| <code>Always</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:41` |
| <code>Unknown</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:42` |
| <code>↵</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:46` |
| <code>ARR</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:52` |
| <code>HW</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:53` |
| <code>SB</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:54` |
| <code>ShB</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:55` |
| <code>EW</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:56` |
| <code>DT</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:57` |
| <code>Unk</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:58` |
| <code>Manual Order</code> | `GatherBuddy/AutoGather/Lists/AutoGatherListsManager.cs:20` |
| <code>Sort by manually assigned order, with folders first.</code> | `GatherBuddy/AutoGather/Lists/AutoGatherListsManager.cs:23` |
| <code>auto_gather_lists.json</code> | `GatherBuddy/AutoGather/Lists/AutoGatherListsManager.cs:40` |
| <code>gather_window.json</code> | `GatherBuddy/AutoGather/Lists/AutoGatherListsManager.cs:41` |
| <code>Identified {Item} for \&quot;{Input}\&quot;.</code> | `GatherBuddy/Config/Configuration.Defaults.cs:13` |
| <code>{Alarm} {Item} {DelayString} at {Location}.</code> | `GatherBuddy/Config/Configuration.Defaults.cs:14` |

### 間接 UI literal（新增完整清單）
這一節比第一輪雜訊高，包含 constructor label、filter name、table metadata、匯出欄位與 internal ID；每筆都需要人工標記為『翻譯／保留／改用遊戲資料／internal ID』。

#### `GatherBuddy/AutoGather/AutoGather.Ui.cs`（5）
| 間接候選 | 位置 |
|---|---:|
| <code>Successful</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:40` |
| <code>Failed (If you&#x27;re seeing this you probably need to restart your game)</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:41` |
| <code>None</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:42` |
| <code>Mount Roulette</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:186` |
| <code>input</code> | `GatherBuddy/AutoGather/AutoGather.Ui.cs:217` |

#### `GatherBuddy/AutoGather/Collectables/CollectableWindowHandler.cs`（7）
| 間接候選 | 位置 |
|---|---:|
| <code>CollectablesShop</code> | `GatherBuddy/AutoGather/Collectables/CollectableWindowHandler.cs:15` |
| <code>CollectablesShop</code> | `GatherBuddy/AutoGather/Collectables/CollectableWindowHandler.cs:20` |
| <code>CollectablesShop</code> | `GatherBuddy/AutoGather/Collectables/CollectableWindowHandler.cs:34` |
| <code>CollectablesShop</code> | `GatherBuddy/AutoGather/Collectables/CollectableWindowHandler.cs:64` |
| <code>CollectablesShop</code> | `GatherBuddy/AutoGather/Collectables/CollectableWindowHandler.cs:78` |
| <code>CollectablesShop</code> | `GatherBuddy/AutoGather/Collectables/CollectableWindowHandler.cs:89` |
| <code>[^\d]</code> | `GatherBuddy/AutoGather/Collectables/CollectableWindowHandler.cs:114` |

#### `GatherBuddy/AutoGather/Collectables/ScripShopWindowHandler.cs`（8）
| 間接候選 | 位置 |
|---|---:|
| <code>InclusionShop</code> | `GatherBuddy/AutoGather/Collectables/ScripShopWindowHandler.cs:11` |
| <code>SelectIconString</code> | `GatherBuddy/AutoGather/Collectables/ScripShopWindowHandler.cs:16` |
| <code>InclusionShop</code> | `GatherBuddy/AutoGather/Collectables/ScripShopWindowHandler.cs:28` |
| <code>InclusionShop</code> | `GatherBuddy/AutoGather/Collectables/ScripShopWindowHandler.cs:54` |
| <code>InclusionShop</code> | `GatherBuddy/AutoGather/Collectables/ScripShopWindowHandler.cs:67` |
| <code>ShopExchangeItemDialog</code> | `GatherBuddy/AutoGather/Collectables/ScripShopWindowHandler.cs:103` |
| <code>InclusionShop</code> | `GatherBuddy/AutoGather/Collectables/ScripShopWindowHandler.cs:116` |
| <code>InclusionShop</code> | `GatherBuddy/AutoGather/Collectables/ScripShopWindowHandler.cs:138` |

#### `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs`（6）
| 間接候選 | 位置 |
|---|---:|
| <code>QuadHookIcon.bmp</code> | `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs:32` |
| <code>(ended)</code> | `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs:214` |
| <code>{(_fish.Points &gt; 0 ? $</code> | `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs:288` |
| <code>: &quot;&quot;)}</code> | `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs:288` |
| <code>{(_fish.Points &gt; 0 ? $</code> | `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs:290` |
| <code>: &quot;&quot;)}</code> | `GatherBuddy/FishTimer/FishTimerWindow.FishCache.cs:290` |

#### `GatherBuddy/FishTimer/FishTimerWindow.cs`（16）
| 間接候選 | 位置 |
|---|---:|
| <code>FishingTimer</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:57` |
| <code>FISH</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:89` |
| <code>TIMER</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:91` |
| <code>↵Disable \&quot;Edit Fish Timer\&quot;</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:92` |
| <code>in /gatherbuddy -&gt; Config</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:93` |
| <code>-&gt; Interface -&gt; Fish Timer Window</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:94` |
| <code>to enable actual functionality</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:95` |
| <code>and hide this when not fishing.</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:96` |
| <code>Elapsed Time</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:149` |
| <code>{text[..length]}...</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:171` |
| <code>Unknown</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:180` |
| <code>Bait</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:290` |
| <code>Place</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:290` |
| <code>(M)</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:296` |
| <code>(&gt;1k)</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:300` |
| <code>({baitCount})</code> | `GatherBuddy/FishTimer/FishTimerWindow.cs:300` |

#### `GatherBuddy/GatherHelper/GatherWindow.Ui.cs`（9）
| 間接候選 | 位置 |
|---|---:|
| <code>GatherHelperReborn</code> | `GatherBuddy/GatherHelper/GatherWindow.Ui.cs:47` |
| <code>Unknown Location↵Unknown Territory↵Unknown Aetheryte↵</code> | `GatherBuddy/GatherHelper/GatherWindow.Ui.cs:82` |
| <code>{loc.Name}↵{loc.Territory.Name}↵{loc.ClosestAetheryte?.Name ??</code> | `GatherBuddy/GatherHelper/GatherWindow.Ui.cs:83` |
| <code>}↵</code> | `GatherBuddy/GatherHelper/GatherWindow.Ui.cs:83` |
| <code>Always Up</code> | `GatherBuddy/GatherHelper/GatherWindow.Ui.cs:86` |
| <code>{time.Start}↵{time.End}↵{time.DurationString()}↵{TimeInterval.DurationString(time.Start &gt; GatherBuddy.Time.ServerTime ? time.Start : time.End, GatherBuddy.Time.ServerTime, false)}</code> | `GatherBuddy/GatherHelper/GatherWindow.Ui.cs:87` |
| <code>({inventoryCount}/{quantity})</code> | `GatherBuddy/GatherHelper/GatherWindow.Ui.cs:187` |
| <code>next</code> | `GatherBuddy/GatherHelper/GatherWindow.Ui.cs:193` |
| <code>next</code> | `GatherBuddy/GatherHelper/GatherWindow.Ui.cs:195` |

#### `GatherBuddy/GatherHelper/GatherWindowManager.cs`（4）
| 間接候選 | 位置 |
|---|---:|
| <code>gather_window.json</code> | `GatherBuddy/GatherHelper/GatherWindowManager.cs:16` |
| <code>GatherBuddy Error</code> | `GatherBuddy/GatherHelper/GatherWindowManager.cs:122` |
| <code>Failed to load some gather window presets. See the plugin log for more details. This is not saved, if it keeps happening you need to manually change a preset to cause a save.</code> | `GatherBuddy/GatherHelper/GatherWindowManager.cs:125` |
| <code>Failed to load gather window presets.</code> | `GatherBuddy/GatherHelper/GatherWindowManager.cs:125` |

#### `GatherBuddy/GatherHelper/GatherWindowPreset.cs`（2）
| 間接候選 | 位置 |
|---|---:|
| <code>ReSharper</code> | `GatherBuddy/GatherHelper/GatherWindowPreset.cs:68` |
| <code>ConditionIsAlwaysTrueOrFalse</code> | `GatherBuddy/GatherHelper/GatherWindowPreset.cs:68` |

#### `GatherBuddy/Gui/Interface.AlarmTab.cs`（8）
| 間接候選 | 位置 |
|---|---:|
| <code>&lt;Unnamed&gt;</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:23` |
| <code>&lt;No Description&gt;</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:26` |
| <code>No Sound</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:135` |
| <code>Sound {s.ToIdx()}</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:135` |
| <code>Enable this alarm group. Only those alarms in the group that are enabled themselves will be counted as active.</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:250` |
| <code>Use /gather alarm to gather the last item alarm triggered.↵</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:346` |
| <code>Use /gatherfish alarm to gather the last fish alarm triggered.</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:347` |
| <code>Set up your very own alarm clock. Viera might even be able to wear it around their neck.</code> | `GatherBuddy/Gui/Interface.AlarmTab.cs:355` |

#### `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs`（4）
| 間接候選 | 位置 |
|---|---:|
| <code>newListName</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:92` |
| <code>importListName</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:106` |
| <code>{leaf.Value.Name} (Copy)</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:146` |
| <code>newFolderName</code> | `GatherBuddy/Gui/Interface.AutoGatherListSelector.cs:178` |

#### `GatherBuddy/Gui/Interface.AutoGatherTab.cs`（23）
| 間接候選 | 位置 |
|---|---:|
| <code>Grade 4</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:82` |
| <code>Artisanal</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:83` |
| <code>Grade 2</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:84` |
| <code>Grade 3</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:85` |
| <code>GatherablesSelector</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:119` |
| <code>Import your lists from Artisan into GBR↵Brings up a dropdown to select which list to import.↵A new list will be created in GBR when you click on the name of the list in the dropdown.</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:159` |
| <code>artisanImport</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:162` |
| <code>\b(\d+)x\s(.+)\b</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:206` |
| <code>Grade 4</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:229` |
| <code>Artisanal</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:230` |
| <code>Grade 2</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:231` |
| <code>Grade 3</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:232` |
| <code>If the config option to sort by location is not selected, items are gathered in order of enabled list, then order of item in list.↵</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:260` |
| <code>You can drag and draw lists to move them.↵</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:261` |
| <code>You can drag and draw items in a specific list to move them.↵</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:262` |
| <code>You can drag and draw an item onto a different list from the selector to add it to that list and remove it from the current.↵</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:263` |
| <code>In the Gather Window, you can hold Control and Right-Click an item to delete it from the list it comes from.</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:264` |
| <code>Auto-Gather Support Discord</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:267` |
| <code>https://discord.gg/p54TZMPnC9</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:270` |
| <code>Items from fallback lists won&#x27;t be auto-gathered.↵</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:289` |
| <code>But if a node doesn&#x27;t contain any items from regular lists or if you gathered enough of them,↵</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:290` |
| <code>items from fallback lists would be gathered instead if they could be found in that node.</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:291` |
| <code>You read that right! Auto-gather!</code> | `GatherBuddy/Gui/Interface.AutoGatherTab.cs:396` |

#### `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs`（38）
| 間接候選 | 位置 |
|---|---:|
| <code>Elemental Shards</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:23` |
| <code>Elemental Crystals</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:23` |
| <code>Elemental Clusters</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:23` |
| <code>actions.json</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:33` |
| <code>Failed to load config preset from clipboard. Are you sure it&#x27;s valid?</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:87` |
| <code>Imported config preset {preset.Name} from clipboard successfully.</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:95` |
| <code>Default</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:179` |
| <code>Default</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:240` |
| <code>Default</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:260` |
| <code>Default</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:274` |
| <code>No config preset selected.</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:313` |
| <code>Successfully copied {current.Name} to clipboard.</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:319` |
| <code>Config Presets Checker</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:324` |
| <code>Presets are checked against the current target item in order from top to bottom.↵</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:393` |
| <code>Only the first matched preset is used, the rest are ignored.↵</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:394` |
| <code>The Default preset is always last and is used if no other preset matches the item.</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:395` |
| <code>Use {ConcatNames(Actions.SolidAge)} regardless of starting GP if the target collectability score is reached</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:574` |
| <code>When disabled, collectability scores will be automatically detected from the game UI.↵</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:580` |
| <code>When enabled, you can manually specify the target and minimum scores below.</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:581` |
| <code>Minimum collectability score to collect at the last integrity point (set to {ConfigPreset.MaxCollectability} to disable)</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:597` |
| <code>This setting works differently depending on item or node type.↵</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:606` |
| <code>For collectables: the usual collectable rotation is used with all actions enabled.↵</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:607` |
| <code>For unspoiled and legendary nodes: actions are chosen to maximise the yield.↵</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:608` |
| <code>For regular nodes: actions are chosen to maximise the yield per GP spent.↵</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:609` |
| <code>This setting is for regular nodes only. When enabled, GP would be kept for nodes with bonuses↵</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:617` |
| <code>that would give the best possible yield per GP spent. Make sure that nodes with +2 integrity,↵</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:618` |
| <code>+3 yield, and +100% boon chance hidden bonuses do exist, and you can meet their requirements.↵</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:619` |
| <code>It is ignored if {ConcatNames(Actions.Bountiful)} gives +3 bonus, because nothing can beat that.↵</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:620` |
| <code>Not recommended if you have the Revisit trait (level 91+).</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:621` |
| <code>Cordial</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:667` |
| <code>Food</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:668` |
| <code>Potion</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:669` |
| <code>Manual</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:670` |
| <code>Squadron Manual</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:671` |
| <code>Squadron Pass</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:672` |
| <code>{action.Names.Miner} / {action.Names.Botanist}</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:677` |
| <code>{(x.rowid &gt; 100000 ?</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:826` |
| <code>: &quot;&quot;)}{x.name} ({x.count})</code> | `GatherBuddy/Gui/Interface.ConfigPresetsTab.cs:826` |

#### `GatherBuddy/Gui/Interface.ConfigTab.cs`（126）
| 間接候選 | 位置 |
|---|---:|
| <code>Toggle whether to automatically gather items. (Disable this for &#x27;nav only mode&#x27;)</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:66` |
| <code>Lifestream</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:74` |
| <code>Lifestream</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:78` |
| <code>Stop gathering and abandon the node when you have gathered enough items,↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:88` |
| <code>or if the node didn&#x27;t have any needed items on the first place.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:89` |
| <code>InventoryTools</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:97` |
| <code>Allagan Tools</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:97` |
| <code>The volume of the sound played when auto-gathering shuts down because your list is complete.↵Hold CTRL and click to enter custom value</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:115` |
| <code>AutoRetainer</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:157` |
| <code>Wait to process retainers until after active/upcoming timed nodes are gathered.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:175` |
| <code>auto</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:186` |
| <code>The command used when idling or done gathering. DO NOT include &#x27;/li&#x27;↵Be careful when changing this, GBR does not validate this command!</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:192` |
| <code>With this enabled, whenever you catch a fish the data for that fish will be uploaded to a remote server↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:197` |
| <code>The purpose of this data collection is to allow for a usable auto-fishing feature to be built↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:198` |
| <code>No personal information about you or your character will be collected, only data relevant to the caught fish↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:199` |
| <code>You can opt-out again at any time by simply disabling this checkbox.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:200` |
| <code>Automatically extract materia from items with a complete spiritbond</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:205` |
| <code>Automatically perform Aetherial Reduction when idling or the inventory is full</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:211` |
| <code>When looking for non-empty nodes GBR will filter out any nodes that are closer to you than this. Prevents checking nodes you can already see are empty.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:230` |
| <code>Gather random crystals on any regular node when The Giving Land is avaiable regardles of current target item.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:261` |
| <code>Begin pathfinding to the next node while summoning a mount</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:280` |
| <code>Toggle whether the GatherBuddy GUI should be visible after you start the game.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:344` |
| <code>Toggle whether the GatherBuddy GUI movement should be locked.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:349` |
| <code>Toggle whether the GatherBuddy GUI size should be locked.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:358` |
| <code>Toggle whether pressing escape while having the main window focused shall close it.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:367` |
| <code>Toggle whether to automatically switch gear to the correct job gear for a node.↵Uses Miner Set, Botanist Set and Fisher Set.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:376` |
| <code>Toggle whether to automatically teleport to a chosen node.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:381` |
| <code>Toggle whether to automatically open the map of the territory of the chosen node with its gathering location highlighted.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:386` |
| <code>Toggle whether to automatically set a red flag marker on the approximate location of the chosen node without opening the map.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:391` |
| <code>Toggle whether to automatically write a map link to the approximate location of the chosen node to chat.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:396` |
| <code>Toggle whether to place custom Waymarks you set manually set up for certain locations.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:401` |
| <code>Print the uptimes of nodes you try to /gather in the chat if they are not always up.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:406` |
| <code>Skips teleports if you are in the same map and closer to the target than the selected aetheryte already.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:411` |
| <code>Show a status line below the gatherables and fish tables.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:416` |
| <code>Permanently hide the GatherClippy Button in the Gatherables and Fish tabs.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:421` |
| <code>Note that the message only gets printed to your chat log, regardless of the selected channel</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:425` |
| <code>- other people will not see your &#x27;Say&#x27; message.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:426` |
| <code>Chat Type for Messages</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:429` |
| <code>The chat type used to print regular messages issued by GatherBuddy.↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:430` |
| <code>Chat Type for Errors</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:435` |
| <code>The chat type used to print error messages issued by GatherBuddy.↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:436` |
| <code>Add a &#x27;Gather&#x27; entry to in-game right-click context menus for gatherable items.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:442` |
| <code>No Preference</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:455` |
| <code>Choose your job preference when gathering items that can be gathered by miners as well as botanists.↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:459` |
| <code>This effectively turns the regular gather command to /gathermin or /gatherbtn when an item can be gathered by both,</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:460` |
| <code>ignoring the other options even on successive tries.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:461` |
| <code>Print to the chat whenever you save an object to the clipboard. Failures will be printed regardless.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:486` |
| <code>Toggle whether to write the names in the table for the weather tab, or just the icons with names on hover.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:492` |
| <code>Weather Change Alarm</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:526` |
| <code>Choose a sound that is played every 8 Eorzea hours on regular weather changes.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:526` |
| <code>Eorzea Hour Change Alarm</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:530` |
| <code>Choose a sound that is played every time the current Eorzea hour changes.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:530` |
| <code>Toggle whether to show the fish timer window while fishing.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:536` |
| <code>Enable editing the fish timer window.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:541` |
| <code>Allow clicking through the fish timer and disabling the context menus instead.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:546` |
| <code>Hide all fish from the fish timer window that have not been recorded with the given combination of snagging and bait.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:551` |
| <code>Hide all fish from the fish timer window that have have known requirements that are unfulfilled, like Fisher&#x27;s Intuition or Snagging.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:556` |
| <code>Show the uptimes for restricted fish in the fish timer window.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:561` |
| <code>Store Fish Records on your computer. This is necessary for bite timings for the fish timer window.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:566` |
| <code>When displaying timestamps in the Fish Records Tab, use local time instead of Unix time.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:571` |
| <code>%2.3f Seconds</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:580` |
| <code>If your bite time exceeds the value, the progress bar and bite windows will not be displayed.↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:583` |
| <code>You should probably keep this as high as your highest bite window and as low as possible. About 40 seconds is usually enough.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:584` |
| <code>Set to 0 to turn this feature off.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:603` |
| <code>Set to 0 to display only whole numbers.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:621` |
| <code>Prevents the popup window that shows you your caught fish and its size, amount and quality from being shown.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:635` |
| <code>Show if a fish is collectable in the fish timer window.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:640` |
| <code>Show if a fish can be double or triple hooked in Cosmic Exploration.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:645` |
| <code>New tab for aggregating and reporting fish stats based on local records. Currently in testing.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:652` |
| <code>When copying the report, add min and max times to the report.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:656` |
| <code>When copying the report, add min and max sizes to the report.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:660` |
| <code>When copying the report, add stats about multi-hook yields to the report.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:664` |
| <code>When viewing a fishing spot, enable visualization of fish report data. Extreme Testing!</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:668` |
| <code>Toggle whether to show the Spearfishing Helper while spearfishing.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:674` |
| <code>Toggle whether to show the identified names of fish in the spearfishing window.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:679` |
| <code>Toggle whether to show the list of fish available in your current spearfishing spot on the side of the spearfishing window.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:684` |
| <code>Toggle whether to show the speed of fish in the spearfishing window in addition to their names.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:689` |
| <code>Toggle whether to show a straight line up from the center of the spearfishing gig in the spearfishing window.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:694` |
| <code>Toggle whether to show the speed and size of available fish as text instead of icons.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:699` |
| <code>Toggle whether to show the identified names of fish on the moving fish themselves or in a fixed position.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:704` |
| <code>Show a small window with pinned Gatherables and their uptimes.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:728` |
| <code>Lets the Gather Window grow to the top and shrink from the top instead of the bottom.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:733` |
| <code>Show the uptimes for gatherables in the gather window.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:738` |
| <code>Additionally show active alarms as a last gather window preset, obeying the regular rules for the window.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:743` |
| <code>Sort the items selected for the gather window by their uptimes.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:752` |
| <code>Show only those items from your gather window setup that are currently available.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:757` |
| <code>Hide items that have the required inventory amount present in inventory.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:762` |
| <code>Hide the gather window when bound by any duty.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:767` |
| <code>Only show the gather window if you are holding your selected key.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:773` |
| <code>Hotkey to Hold</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:780` |
| <code>Set the hotkey to hold to keep the window visible.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:780` |
| <code>Prevent moving the gather window by dragging it around.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:787` |
| <code>Hotkey to Open Gather Window</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:793` |
| <code>Set a hotkey to open the Gather Window.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:793` |
| <code>Hotkey to Open Main Interface</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:800` |
| <code>Set a hotkey to open the main GatherBuddy interface.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:800` |
| <code>Modifier to Delete Items on Right-Click</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:810` |
| <code>Set the modifier key to be used while right-clicking items in the gather window to delete them.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:811` |
| <code>Specify whether you prefer aetherytes that are closer to your target (less travel time)</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:830` |
| <code>or aetherytes that are cheaper to teleport to when scanning through all available nodes for an item.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:831` |
| <code>Only matters if the item is not timed and has multiple sources.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:832` |
| <code>Alarm Chat Format</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:842` |
| <code>Keep empty to have no chat output.↵Can replace:↵- {Alarm} with the alarm name in brackets.↵- {Item} with the item link.↵- {Offset} with the alarm offset in seconds.↵- {DurationString} with &#x27;will be up for the next ...&#x27; or &#x27;is currently up for ...&#x27;.↵- {Location} with the map flag link and location name.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:843` |
| <code>Identified Gatherable Chat Format</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:847` |
| <code>Keep empty to have no chat output.↵Can replace:↵- {Input} with the entered search text.↵- {Item} with the item link.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:848` |
| <code>Use your own AutoHook presets instead of GBR-generated ones.↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:859` |
| <code>Name your preset using the fish&#x27;s Item ID (e.g., &#x27;46188&#x27; for Goldentail).↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:860` |
| <code>Find Fish IDs by hovering over fish in the Fish tab.↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:861` |
| <code>Your presets will never be deleted - only GBR-generated presets are cleaned up.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:862` |
| <code>AutoHook</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:866` |
| <code>Automatically enable Surface Slap for non-target fish that share the same bite type as your target fish.↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:872` |
| <code>This helps remove unwanted fish to increase catch rates of your target.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:873` |
| <code>Automatically enable Identical Cast for your target fish to increase catch rates.↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:911` |
| <code>Identical Cast improves catch rate when used on the same fishing hole.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:912` |
| <code>Enable bite timer windows in generated AutoHook presets.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:950` |
| <code>AutoHook</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:954` |
| <code>Auto accept/decline collectable fish based on minimum collectability.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:959` |
| <code>Automatically target and fire aethercannon at nearby enemies when gauge is ready (≥200).↵</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:965` |
| <code>Only fires while not pathing/navigating. 2-second cooldown between uses.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:966` |
| <code>Automatically turn in collectables when AutoGather is disabled</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:972` |
| <code>Automatically re-enable AutoGather after collectable turn-in completes</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:978` |
| <code>Automatically purchase scrip shop items after turning in collectables</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:984` |
| <code>If you treat him well, he might even become a real boy.</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1183` |
| <code>Miner</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1292` |
| <code>Botanist</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1293` |
| <code>Fisher</code> | `GatherBuddy/Gui/Interface.ConfigTab.cs:1294` |

#### `GatherBuddy/Gui/Interface.ContextMenus.cs`（25）
| 間接候選 | 位置 |
|---|---:|
| <code>Automatically generated from context menu.</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:26` |
| <code>Add {item.Name[GatherBuddy.Language]} to {(current == null ?</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:55` |
| <code>: CheckUnnamed(current.Name))}</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:55` |
| <code>Requires a Gather Group to be setup and selected.</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:70` |
| <code>Add {item.Name[GatherBuddy.Language]} to {current.Name}</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:71` |
| <code>Add {item.Name[GatherBuddy.Language]} to {(current == null ?</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:93` |
| <code>: CheckUnnamed(current.Name))}</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:93` |
| <code>en</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:100` |
| <code>de</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:101` |
| <code>fr</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:102` |
| <code>ja</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:103` |
| <code>en</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:104` |
| <code>db/{lang}/{type}/{id}</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:107` |
| <code>spearfishing-spot</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:112` |
| <code>fishing-spot</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:113` |
| <code>https://www.garlandtools.org/db/#item/{itemId}</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:116` |
| <code>item</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:142` |
| <code>item</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:145` |
| <code>https://ffxivteamcraft.com/{addressEnd}</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:150` |
| <code>http://localhost:14500/{addressEnd}</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:162` |
| <code>ffxiv-teamcraft</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:169` |
| <code>teamcraft:///{addressEnd}</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:170` |
| <code>From Gatherables List</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:214` |
| <code>Add {item.Name[GatherBuddy.Language]} to {(current == null ?</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:230` |
| <code>: CheckUnnamed(current.Name))}</code> | `GatherBuddy/Gui/Interface.ContextMenus.cs:230` |

#### `GatherBuddy/Gui/Interface.DebugTab.cs`（109）
| 間接候選 | 位置 |
|---|---:|
| <code>(?&lt;Name&gt;.*) \((?&lt;Id&gt;\d{5})\)$</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:45` |
| <code>{key}: {string.Join(&#x27;|&#x27;, value)}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:104` |
| <code>Root</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:166` |
| <code>Grade 4 Skybuilder</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:192` |
| <code>Diadem Debug</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:195` |
| <code>Debug list for diadem gatherables</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:196` |
| <code>None</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:263` |
| <code>None</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:268` |
| <code>{ew.Name} ({enhancedId})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:273` |
| <code>None ({enhancedId})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:274` |
| <code>Never</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:296` |
| <code>Id</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:334` |
| <code>{_plugin.FishRecorder.LastCatch?.Name[ClientLanguage.English] ??</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:357` |
| <code>} ({_plugin.FishRecorder.LastCatch?.ItemId ?? 0} - {_plugin.FishRecorder.LastCatch?.FishId ?? 0})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:357` |
| <code>{record.Catch?.Name[ClientLanguage.English] ??</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:360` |
| <code>} ({record.Catch?.ItemId ?? 0} - {record.Catch?.FishId ?? 0}) - of size {record.Size / 10f} times {record.Amount}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:360` |
| <code>Never</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:493` |
| <code>Waymark Manager Offset: +0x{(ulong)GatherBuddy.WaymarkManager.Address - (ulong)Dalamud.SigScanner.Module.BaseAddress:X}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:531` |
| <code>Aetherytes ({GatherBuddy.GameData.Aetherytes.Count})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:635` |
| <code>Id</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:636` |
| <code>Name</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:636` |
| <code>Territory</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:636` |
| <code>Coords</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:636` |
| <code>Aetherstream</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:636` |
| <code>Territories ({GatherBuddy.GameData.WeatherTerritories.Length})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:637` |
| <code>Id</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:638` |
| <code>Name</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:638` |
| <code>SizeFactor</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:638` |
| <code>#Weathers</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:638` |
| <code>Weathers</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:638` |
| <code>Bait ({GatherBuddy.GameData.Bait.Count})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:639` |
| <code>Id</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:640` |
| <code>Name</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:640` |
| <code>Gatherables ({GatherBuddy.GameData.Gatherables.Count})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:641` |
| <code>ItemId</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:643` |
| <code>GatheringId</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:643` |
| <code>Name</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:643` |
| <code>Level</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:643` |
| <code>#Nodes</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:643` |
| <code>Gathering Nodes ({GatherBuddy.GameData.GatheringNodes.Count})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:644` |
| <code>Id</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:645` |
| <code>Name</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:645` |
| <code>Job</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:645` |
| <code>Level</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:645` |
| <code>Type</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:645` |
| <code>Territory</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:645` |
| <code>Coords</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:645` |
| <code>Aetheryte</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:645` |
| <code>Folklore</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:645` |
| <code>Times</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:645` |
| <code>Items</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:646` |
| <code>World Coords</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:646` |
| <code>Fish ({GatherBuddy.GameData.Fishes.Count})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:647` |
| <code>ItemId</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:648` |
| <code>FishId</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:648` |
| <code>Name</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:648` |
| <code>Restrictions</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:648` |
| <code>Folklore</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:648` |
| <code>InLog</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:648` |
| <code>Big</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:648` |
| <code>Fishing Spots</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:648` |
| <code>Fishing Spots ({GatherBuddy.GameData.FishingSpots.Count})</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:649` |
| <code>Id</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:650` |
| <code>Name</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:650` |
| <code>Data</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:650` |
| <code>Territory</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:650` |
| <code>Aetheryte</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:650` |
| <code>Coords</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:650` |
| <code>Shadow</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:650` |
| <code>Fishes</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:650` |
| <code>GatheringTree</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:657` |
| <code>FishingTree</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:664` |
| <code>{GatherBuddy.InternalName}.IsAutoGatherEnabled</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:671` |
| <code>{GatherBuddy.InternalName}.IsAutoGatherWaiting</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:672` |
| <code>{GatherBuddy.InternalName}.GetAutoGatherStatusText</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:673` |
| <code>{GatherBuddy.InternalName}.Version</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:674` |
| <code>{GatherBuddy.InternalName}.Identify</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:697` |
| <code>{GatherBuddy.InternalName}.SetAutoGatherEnabled</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:728` |
| <code>{GatherBuddy.InternalName}.AutoGatherWaiting</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:739` |
| <code>{GatherBuddy.InternalName}.AutoGatherWaiting</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:744` |
| <code>{GatherBuddy.InternalName}.AutoGatherEnabledChanged</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:768` |
| <code>{GatherBuddy.InternalName}.AutoGatherEnabledChanged</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:773` |
| <code>GatheringMasterpiece</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:863` |
| <code>Touched: {tr.Touched}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:915` |
| <code>HiddenRevealed: {tr.HiddenRevealed}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:916` |
| <code>Integrty: {tr.IntegrityRemaining}/{tr.IntegrityMax}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:917` |
| <code>Quick gathering: {(!tr.QuickGatheringAllowed ?</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:918` |
| <code>: &quot;&quot;)} allowed</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:918` |
| <code>, {(!tr.QuickGatheringEnabled ?</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:919` |
| <code>: &quot;&quot;)} checked</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:919` |
| <code>, in progress</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:920` |
| <code>Slot {i}:</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:925` |
| <code>empty;</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:928` |
| <code>{n.Item?.Name[GatherBuddy.Language] ??</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:931` |
| <code>disabled;</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:932` |
| <code>level: {n.ItemLevel}; yield: {n.Yield}{(n.HasGivingLandBuff ?</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:933` |
| <code>: &quot;&quot;)}; chance: {n.GatherChance}; boon: {n.BoonChance};</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:933` |
| <code>hidden;</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:934` |
| <code>rare;</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:935` |
| <code>bonus;</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:936` |
| <code>collectable;</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:937` |
| <code>Not ready</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:943` |
| <code>{nameof(Patch)}.{Enum.GetValues&lt;Patch&gt;().Last()}</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:978` |
| <code>Unknown</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:997` |
| <code>↵        // {name}↵</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:1000` |
| <code>data.Apply({fish.ItemId}, {patch}) // {fish.Name}↵</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:1003` |
| <code>.Bait(data)↵</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:1004` |
| <code>.Mission(data, {missionId})↵</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:1006` |
| <code>.Bite(data, HookSet.Unknown, BiteType.Unknown);↵</code> | `GatherBuddy/Gui/Interface.DebugTab.cs:1007` |

#### `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs`（27）
| 間接候選 | 位置 |
|---|---:|
| <code>{fish.Size.ToName()} and {fish.Speed.ToName()}</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:151` |
| <code>Intuition for 1 Minute</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:257` |
| <code>Intuition for {minutes} Minutes</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:257` |
| <code>Intuition for {minutes}:{seconds:D2} Minutes</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:259` |
| <code>Patch {Data.Patch.ToVersionString()}</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:281` |
| <code>Ocean Fish</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:282` |
| <code>Spearfishing</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:283` |
| <code>Big Fish</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:284` |
| <code>Regular Fish</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:284` |
| <code>Always Up</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:287` |
| <code>Unknown Uptime</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:291` |
| <code>{(UptimePercent / 100f).ToString(</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:295` |
| <code>, CultureInfo.InvariantCulture)}%</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:295` |
| <code>Sunset</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:313` |
| <code>Sunset or Night</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:314` |
| <code>Sunset or Day</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:315` |
| <code>Night</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:316` |
| <code>Day or Night</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:317` |
| <code>Day</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:318` |
| <code>Unknown Uptime</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:319` |
| <code>Requires one of</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:346` |
| <code>Requires</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:346` |
| <code>followed by one of</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:360` |
| <code>followed by</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:360` |
| <code>Anything</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:364` |
| <code>Requires one of</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:381` |
| <code>Requires</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:381` |

#### `GatherBuddy/Gui/Interface.FishTab.cs`（36）
| 間接候選 | 位置 |
|---|---:|
| <code>99:99 Minutes</code> | `GatherBuddy/Gui/Interface.FishTab.cs:47` |
| <code>Spearfishing</code> | `GatherBuddy/Gui/Interface.FishTab.cs:52` |
| <code>Item Name...</code> | `GatherBuddy/Gui/Interface.FishTab.cs:78` |
| <code>Log</code> | `GatherBuddy/Gui/Interface.FishTab.cs:79` |
| <code>Next Uptime</code> | `GatherBuddy/Gui/Interface.FishTab.cs:80` |
| <code>Up%</code> | `GatherBuddy/Gui/Interface.FishTab.cs:81` |
| <code>Bait...</code> | `GatherBuddy/Gui/Interface.FishTab.cs:82` |
| <code>Aetheryte...</code> | `GatherBuddy/Gui/Interface.FishTab.cs:83` |
| <code>Fish Type</code> | `GatherBuddy/Gui/Interface.FishTab.cs:84` |
| <code>Coll.</code> | `GatherBuddy/Gui/Interface.FishTab.cs:85` |
| <code>Patch</code> | `GatherBuddy/Gui/Interface.FishTab.cs:86` |
| <code>Folklore...</code> | `GatherBuddy/Gui/Interface.FishTab.cs:87` |
| <code>Best Spot...</code> | `GatherBuddy/Gui/Interface.FishTab.cs:88` |
| <code>Best Zone...</code> | `GatherBuddy/Gui/Interface.FishTab.cs:89` |
| <code>Item Id</code> | `GatherBuddy/Gui/Interface.FishTab.cs:90` |
| <code>G. Id</code> | `GatherBuddy/Gui/Interface.FishTab.cs:91` |
| <code>Already Caught</code> | `GatherBuddy/Gui/Interface.FishTab.cs:171` |
| <code>Uncaught</code> | `GatherBuddy/Gui/Interface.FishTab.cs:171` |
| <code>Not In Log</code> | `GatherBuddy/Gui/Interface.FishTab.cs:171` |
| <code>Currently Available</code> | `GatherBuddy/Gui/Interface.FishTab.cs:230` |
| <code>Currently Unavailable</code> | `GatherBuddy/Gui/Interface.FishTab.cs:230` |
| <code>Dependent On Other Restrictions</code> | `GatherBuddy/Gui/Interface.FishTab.cs:230` |
| <code>None</code> | `GatherBuddy/Gui/Interface.FishTab.cs:309` |
| <code>{p.ToPatch().ToVersionString()} - {p.ToPatch().ToPatchName()}</code> | `GatherBuddy/Gui/Interface.FishTab.cs:344` |
| <code>Regular Fish</code> | `GatherBuddy/Gui/Interface.FishTab.cs:390` |
| <code>Big Fish</code> | `GatherBuddy/Gui/Interface.FishTab.cs:390` |
| <code>Spearfishing</code> | `GatherBuddy/Gui/Interface.FishTab.cs:390` |
| <code>Oceanfishing</code> | `GatherBuddy/Gui/Interface.FishTab.cs:390` |
| <code>Collectible</code> | `GatherBuddy/Gui/Interface.FishTab.cs:419` |
| <code>Not Collectible</code> | `GatherBuddy/Gui/Interface.FishTab.cs:419` |
| <code>Dependent on Time of Day</code> | `GatherBuddy/Gui/Interface.FishTab.cs:464` |
| <code>Dependent on Weather</code> | `GatherBuddy/Gui/Interface.FishTab.cs:464` |
| <code>No Dependencies</code> | `GatherBuddy/Gui/Interface.FishTab.cs:464` |
| <code>Gotta catch&#x27;em all!↵</code> | `GatherBuddy/Gui/Interface.FishTab.cs:605` |
| <code>Enough information about fish to get you started, and for everything else there&#x27;s TeamCraft!</code> | `GatherBuddy/Gui/Interface.FishTab.cs:606` |
| <code>Fish</code> | `GatherBuddy/Gui/Interface.FishTab.cs:612` |

#### `GatherBuddy/Gui/Interface.GatherGroupTab.cs`（14）
| 間接候選 | 位置 |
|---|---:|
| <code>AllGatherables</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:119` |
| <code>Restore the gather groups provided by default if they have been deleted or changed in any way.↵</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:165` |
| <code>Hold Control to apply. Default Groups are:↵⇥-</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:166` |
| <code>{string.Join(</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:167` |
| <code>, GroupData.DefaultGroups.Select(g =&gt; g.Name))}</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:167` |
| <code>{string.Join(</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:218` |
| <code>, loc.Gatherables.Select(g =&gt; g.Name[GatherBuddy.Language]))}</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:218` |
| <code>{loc.Territory.Name}↵{loc.GatheringType}↵{g.Times.PrintHours()}↵{tt}</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:220` |
| <code>No annotation. Right-click to edit.</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:278` |
| <code>Use /gathergroup [name] [optional:minute offset] to call a group.↵</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:452` |
| <code>This will /gather the item that is up currently (or [minute offset] eorzea minutes in the future).↵</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:453` |
| <code>If times for multiple items overlap, the first item from top to bottom will be gathered.</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:454` |
| <code>Do you really need to catch a Dirty Herry from 8PM to 10PM but gather mythril ore otherwise?↵</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:463` |
| <code>Set up your own gather groups! You can even share them with others!</code> | `GatherBuddy/Gui/Interface.GatherGroupTab.cs:464` |

#### `GatherBuddy/Gui/Interface.GatherWindowTab.cs`（8）
| 間接候選 | 位置 |
|---|---:|
| <code>If not sorting the Gather Window by uptimes, items are uniquely added in order of enabled preset, then order of item in preset.↵</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:141` |
| <code>You can drag and draw presets in the list to move them.↵</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:142` |
| <code>You can drag and draw items in a specific preset to move them.↵</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:143` |
| <code>You can drag and draw an item onto a different preset from the selector to add it to that preset and remove it from the current.↵</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:144` |
| <code>In the Gather Window itself, you can hold Control and Right-Click an item to delete it from the preset it comes from. If this removes the last item in a preset, the preset will also be removed.</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:145` |
| <code>Add this item at the end of the preset, if it is not already included...</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:189` |
| <code>Config window too big? Why can&#x27;t you hold all this information?↵</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:204` |
| <code>Prepare a small window with only those items that actually interest you!</code> | `GatherBuddy/Gui/Interface.GatherWindowTab.cs:205` |

#### `GatherBuddy/Gui/Interface.Header.cs`（10）
| 間接候選 | 位置 |
|---|---:|
| <code>{(alarm.Name.Any() ? alarm.Name : alarm.Item.Name[GatherBuddy.Language])}</code> | `GatherBuddy/Gui/Interface.Header.cs:91` |
| <code>Click to /gather this alarm.↵{loc.Name} - {loc.ClosestAetheryte?.Name ??</code> | `GatherBuddy/Gui/Interface.Header.cs:93` |
| <code>}↵{time.Start.LocalTime}↵{time.End.LocalTime}</code> | `GatherBuddy/Gui/Interface.Header.cs:93` |
| <code>alarm</code> | `GatherBuddy/Gui/Interface.Header.cs:99` |
| <code>alarm</code> | `GatherBuddy/Gui/Interface.Header.cs:101` |
| <code>No Item Alarm Triggered</code> | `GatherBuddy/Gui/Interface.Header.cs:105` |
| <code>No Fish Alarm Triggered</code> | `GatherBuddy/Gui/Interface.Header.cs:108` |
| <code>{nextWeatherM:D2}:{nextWeatherS:D2} Min.</code> | `GatherBuddy/Gui/Interface.Header.cs:179` |
| <code>ET {GatherBuddy.Time.EorzeaHourOfDay:D2}:{GatherBuddy.Time.EorzeaMinuteOfHour:D2}</code> | `GatherBuddy/Gui/Interface.Header.cs:185` |
| <code>{nextHourM:D2}:{nextHourS:D2} Min to next hour.</code> | `GatherBuddy/Gui/Interface.Header.cs:187` |

#### `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs`（12）
| 間接候選 | 位置 |
|---|---:|
| <code>↵</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:32` |
| <code>Always</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:41` |
| <code>Unknown</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:42` |
| <code>↵</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:46` |
| <code>ARR</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:52` |
| <code>HW</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:53` |
| <code>SB</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:54` |
| <code>ShB</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:55` |
| <code>EW</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:56` |
| <code>DT</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:57` |
| <code>Unk</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:58` |
| <code>↵</code> | `GatherBuddy/Gui/Interface.ItemTab.ExtendedGatherable.cs:60` |

#### `GatherBuddy/Gui/Interface.ItemTab.cs`（27）
| 間接候選 | 位置 |
|---|---:|
| <code>99:99 Minutes</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:41` |
| <code>Spearfishing</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:47` |
| <code>Item Name...</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:60` |
| <code>Next Uptime</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:61` |
| <code>Aetheryte</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:62` |
| <code>Lvl...</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:63` |
| <code>Gathering</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:64` |
| <code>Node Type</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:65` |
| <code>Exp.</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:66` |
| <code>Folklore</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:67` |
| <code>Uptimes</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:68` |
| <code>Best Node</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:69` |
| <code>Best Zone</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:70` |
| <code>Item Id</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:71` |
| <code>G. Id</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:72` |
| <code>Currently Available</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:148` |
| <code>Currently Unavailable</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:148` |
| <code>None</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:169` |
| <code>A Realm Reborn</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:282` |
| <code>Heavensward</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:282` |
| <code>Stormblood</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:282` |
| <code>Shadowbringers</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:282` |
| <code>Endwalker</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:282` |
| <code>Dawntrail</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:282` |
| <code>ItemTable</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:399` |
| <code>Find all information about botanist and miner items you could ever need.</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:432` |
| <code>Items</code> | `GatherBuddy/Gui/Interface.ItemTab.cs:438` |

#### `GatherBuddy/Gui/Interface.LocationsTab.cs`（28）
| 間接候選 | 位置 |
|---|---:|
| <code>X-Coord</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:41` |
| <code>Radius</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:42` |
| <code>Level</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:43` |
| <code>Name</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:47` |
| <code>Type</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:48` |
| <code>Territory</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:49` |
| <code>Level</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:50` |
| <code>Aetheryte</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:51` |
| <code>X-Coord</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:52` |
| <code>Y-Coord</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:53` |
| <code>Radius</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:54` |
| <code>Markers</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:55` |
| <code>Items</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:56` |
| <code>None</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:185` |
| <code>None</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:194` |
| <code>Not in the correct zone for this location.</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:350` |
| <code>No markers set that could be stored for this location.</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:351` |
| <code>Store the currently placed markers for this location:↵↵{string.Join(</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:352` |
| <code>, markers.Select(m =&gt; float.IsNaN(m.X) ?</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:352` |
| <code>: $</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:352` |
| <code>↵↵Markers stored for this location:↵↵{string.Join(</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:356` |
| <code>, location.Markers.Select(m =&gt; float.IsNaN(m.X) ?</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:356` |
| <code>: $</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:356` |
| <code>No markers stored for this location.</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:364` |
| <code>Remove the stored markers for this location:↵↵{string.Join(</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:365` |
| <code>, location.Markers.Select(m =&gt; float.IsNaN(m.X) ?</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:365` |
| <code>: $</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:365` |
| <code>Set up custom aetherytes or map marker locations for specific nodes.</code> | `GatherBuddy/Gui/Interface.LocationsTab.cs:385` |

#### `GatherBuddy/Gui/Interface.RecordTab.cs`（78）
| 間接候選 | 位置 |
|---|---:|
| <code>FileNamePopup</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:29` |
| <code>Fish Records</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:32` |
| <code>Content ID</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:56` |
| <code>Bait</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:57` |
| <code>Fishing Spot</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:58` |
| <code>Caught Fish</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:59` |
| <code>TimeStamp</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:60` |
| <code>Tug</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:61` |
| <code>Hookset</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:62` |
| <code>Bite</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:63` |
| <code>Gath.</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:64` |
| <code>Perc.</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:65` |
| <code>Amt</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:66` |
| <code>Ilm</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:67` |
| <code>Flags</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:68` |
| <code>{record.Size / 10f:F1}</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:120` |
| <code>Large Catch!</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:132` |
| <code>↵Collectible!</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:134` |
| <code>Collectible!</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:134` |
| <code>Legacy</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:145` |
| <code>X8</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:145` |
| <code>Unknown</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:166` |
| <code>None</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:181` |
| <code>{record.Bite / 1000}.{record.Bite % 1000:D3}</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:337` |
| <code>Large Catch</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:409` |
| <code>Collectible</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:410` |
| <code>Patience</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:411` |
| <code>Patience II</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:412` |
| <code>Intuition</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:413` |
| <code>Snagging</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:414` |
| <code>Fish Eyes</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:415` |
| <code>Chum</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:416` |
| <code>Prize Catch</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:417` |
| <code>Identical Cast</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:418` |
| <code>Surface Slap</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:419` |
| <code>Big Game Fishing</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:420` |
| <code>Ambitious Lure</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:421` |
| <code>Modest Lure</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:422` |
| <code>Ambitious Lure</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:539` |
| <code>Modest Lure</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:543` |
| <code>Modest Lure</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:544` |
| <code>Modest Lure</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:545` |
| <code>Modest Lure</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:546` |
| <code>Ambitious Lure</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:550` |
| <code>Ambitious Lure</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:551` |
| <code>Ambitious Lure</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:552` |
| <code>Modest Lure</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:556` |
| <code>Fish⇥FishId⇥Bite⇥Bait⇥BaitId⇥Spot⇥SpotId⇥Tug⇥Hookset⇥Timestamp⇥Eorzea Time⇥Transition⇥Weather⇥Amount⇥Ilm⇥Gathering⇥Perception⇥Patience⇥Patience2⇥Intuition⇥Snagging⇥Fish Eyes⇥Chum⇥Prize Catch⇥Identical Cast⇥Surface Slap⇥Collectible⇥Big Game Fishing⇥Ambitious Lure⇥Modest Lure↵</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:564` |
| <code>Unknown</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:569` |
| <code>{hour}:{minute:D2}</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:587` |
| <code>x⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:594` |
| <code>⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:594` |
| <code>x⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:595` |
| <code>⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:595` |
| <code>x⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:596` |
| <code>⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:596` |
| <code>x⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:597` |
| <code>⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:597` |
| <code>x⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:598` |
| <code>⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:598` |
| <code>x⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:599` |
| <code>⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:599` |
| <code>x⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:600` |
| <code>⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:600` |
| <code>x⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:601` |
| <code>⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:601` |
| <code>x⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:602` |
| <code>⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:602` |
| <code>x⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:603` |
| <code>⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:603` |
| <code>x⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:604` |
| <code>⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:604` |
| <code>{record.Flags.AmbitiousLure()}⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:605` |
| <code>{record.Flags.ModestLure()}⇥</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:606` |
| <code>Find, cleanup and share all data you have collected while fishing.</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:624` |
| <code>as well as all entries that have a duplicate (with the same content id and timestamp).↵</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:644` |
| <code>Usually, there should be none such entries.↵</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:645` |
| <code>Use at your own risk, no backup will be created automatically.</code> | `GatherBuddy/Gui/Interface.RecordTab.cs:646` |

#### `GatherBuddy/Gui/Interface.StatsPage.cs`（49）
| 間接候選 | 位置 |
|---|---:|
| <code>{name} ({Missions[parsedNumber].Name})</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:39` |
| <code>{name}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:42` |
| <code>FishingSpotSelector</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:52` |
| <code>Fishing Spot</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:53` |
| <code>Location: {name}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:98` |
| <code>Mission: {Missions[numbers].Name}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:100` |
| <code>Collection Method: GatherBuddy Report Generator</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:101` |
| <code>Mooch - {new Bait(f.ItemData).Name}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:109` |
| <code>Bait: {baitName}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:112` |
| <code>{fish.Name}:↵- (0 Caught)</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:135` |
| <code>{fish.Name}:</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:140` |
| <code>- No valid time data.</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:149` |
| <code>- Times: {minTime} - {maxTime} ({timeRecords.Count} caught)</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:159` |
| <code>(Lure Min!)</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:161` |
| <code>Average</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:191` |
| <code>Large</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:195` |
| <code>BGF</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:199` |
| <code>No {group.label} Fish</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:205` |
| <code>{f}: {group.effects[f]}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:213` |
| <code>{min} - {max} ({group.count}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:215` |
| <code>| [{effectText}])</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:215` |
| <code>- Sizes:</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:225` |
| <code>Double Hook Yield: {doubleHook}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:238` |
| <code>Triple Hook Yield: {tripleHook}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:240` |
| <code>- {string.Join(</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:243` |
| <code>, hookLine)}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:243` |
| <code>{fromVal:F1}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:409` |
| <code>{fromVal + bucketWidth:F1}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:410` |
| <code>{fromText}-{toText}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:411` |
| <code>Size</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:433` |
| <code>Average</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:444` |
| <code>Large</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:445` |
| <code>Big Game Fishing</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:446` |
| <code>{sizeName}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:448` |
| <code>Chum</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:505` |
| <code>Amb</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:508` |
| <code>Mod</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:513` |
| <code>{yVal:0}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:565` |
| <code>{from:F1}-{to:F1}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:709` |
| <code>Bite Time</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:717` |
| <code>{baitName}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:727` |
| <code>Chum</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:739` |
| <code>AmbitiousLure1</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:740` |
| <code>AmbitiousLure2</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:741` |
| <code>AmbitiousLure3</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:742` |
| <code>ModestLure1</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:743` |
| <code>ModestLure2</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:744` |
| <code>ModestLure3</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:745` |
| <code>{baitName}</code> | `GatherBuddy/Gui/Interface.StatsPage.cs:747` |

#### `GatherBuddy/Gui/Interface.WeatherTab.cs`（4）
| 間接候選 | 位置 |
|---|---:|
| <code>WeatherTable</code> | `GatherBuddy/Gui/Interface.WeatherTab.cs:29` |
| <code>Filter Zone...</code> | `GatherBuddy/Gui/Interface.WeatherTab.cs:48` |
| <code>{time.TimeOfDay}</code> | `GatherBuddy/Gui/Interface.WeatherTab.cs:134` |
| <code>See the weather forecast in all zones for the following days, as well as the last one.</code> | `GatherBuddy/Gui/Interface.WeatherTab.cs:172` |

#### `GatherBuddy/Gui/Interface.cs`（2）
| 間接候選 | 位置 |
|---|---:|
| <code>GatherBuddy Reborn</code> | `GatherBuddy/Gui/Interface.cs:15` |
| <code>{PluginName} v{GatherBuddy.Version}</code> | `GatherBuddy/Gui/Interface.cs:29` |

#### `GatherBuddy/Gui/UiHelpers.cs`（12）
| 間接候選 | 位置 |
|---|---:|
| <code>No Preferred Location</code> | `GatherBuddy/Gui/UiHelpers.cs:21` |
| <code>.json.bak</code> | `GatherBuddy/Gui/UiHelpers.cs:167` |
| <code>GatherClippy</code> | `GatherBuddy/Gui/UiHelpers.cs:186` |
| <code>Can&#x27;t find something?</code> | `GatherBuddy/Gui/UiHelpers.cs:187` |
| <code>Control + Shift + Right-Click to permanently hide this button.</code> | `GatherBuddy/Gui/UiHelpers.cs:211` |
| <code>You can use text filters like \&quot;Item Name...\&quot; to only show entries that contain the given string. They are case-insensitive and are not stored for your next session.</code> | `GatherBuddy/Gui/UiHelpers.cs:224` |
| <code>Text filters also support regular expressions, e.g. \&quot;(blue|green)\&quot; matches all entries that contain either blue or green.</code> | `GatherBuddy/Gui/UiHelpers.cs:226` |
| <code>You can click in the blank space of a header to sort the table in this column, ascending or descending. This is signified with a little triangle pointing up or down.</code> | `GatherBuddy/Gui/UiHelpers.cs:231` |
| <code>You can right-click in the blank space of a header to open the table context menu, in which you can hide columns you are not interested in.</code> | `GatherBuddy/Gui/UiHelpers.cs:233` |
| <code>You can resize text columns by dragging the small separation markers of the column. It highlights the line in blue. Size is stored across sessions.</code> | `GatherBuddy/Gui/UiHelpers.cs:235` |
| <code>You can reorder most columns by left-clicking in the blank space, holding the mouse button and dragging them. Ordering is stored across sessions.</code> | `GatherBuddy/Gui/UiHelpers.cs:237` |
| <code>You can right-click item names and a few other columns (like bait and fishing spot) to open further context menus with object-specific options.</code> | `GatherBuddy/Gui/UiHelpers.cs:240` |

#### `GatherBuddy/Spearfishing/SpearfishingHelper.Ui.cs`（2）
| 間接候選 | 位置 |
|---|---:|
| <code>{name} ({fish.Size.ToName()} and {fish.Speed.ToName()})</code> | `GatherBuddy/Spearfishing/SpearfishingHelper.Ui.cs:76` |
| <code>SpearFishing</code> | `GatherBuddy/Spearfishing/SpearfishingHelper.Ui.cs:153` |

## 第三輪邊界盤點
第三輪不再只看 GatherBuddy 主 UI，而是檢查 Dalamud notification、plugin manifest、編譯進插件的 Git submodule UI、時間格式器、例外訊息與 embedded JSON。這一輪的重點是劃清『要翻譯』與『不應直接改字串』的邊界。

### 第三輪新增來源統計
| 類型 | 候選位置 | 判定 |
|---|---:|---|
| Dalamud notification 欄位 | 9 | P0：玩家會看到 title/content/minimized text。 |
| OtterGui 共用 widget 文字 | 29 | P1：AutoGather list selector、filter、folder context menu 可實際顯示；應避免直接 fork 式全域翻譯。 |
| 時間／持續時間格式文字 | 14 | P0/P1：由非 UI helper 產生，但會進入表格、alarm 與 status。 |
| Plugin manifest／YAML metadata | 23 | 發佈層：Dalamud installer 可見；是否支援多語 metadata 需與發佈機制分開決定。 |
| 例外訊息 literal | 26 | 診斷層：通常只進 log；若可能透過 `e.ToString()` 顯示，應翻譯外層訊息而保留例外細節。 |

### Dalamud notification（完整補充）
| 欄位 | 原始字串 | 位置 |
|---|---|---:|
| `Title` | <code>GatherBuddy Error</code> | `GatherBuddy/Alarms/AlarmManager.cs:312` |
| `Content` | <code>Failed to load some Alarm groups. See the plugin log for more details. This is not saved, if it keeps happening you need to manually change an Alarm Group to cause a save.</code> | `GatherBuddy/Alarms/AlarmManager.cs:314` |
| `MinimizedText` | <code>Failed to load Alarm groups.</code> | `GatherBuddy/Alarms/AlarmManager.cs:315` |
| `Title` | <code>GatherBuddy Error</code> | `GatherBuddy/GatherGroup/GatherGroupManager.cs:255` |
| `Content` | <code>Failed to load some gather groups. See the plugin log for more details. This is not saved, if it keeps happening you need to manually change an Gather Group to cause a save.</code> | `GatherBuddy/GatherGroup/GatherGroupManager.cs:257` |
| `MinimizedText` | <code>Failed to load gather groups.</code> | `GatherBuddy/GatherGroup/GatherGroupManager.cs:258` |
| `Title` | <code>GatherBuddy Error</code> | `GatherBuddy/GatherHelper/GatherWindowManager.cs:122` |
| `Content` | <code>Failed to load some gather window presets. See the plugin log for more details. This is not saved, if it keeps happening you need to manually change a preset to cause a save.</code> | `GatherBuddy/GatherHelper/GatherWindowManager.cs:124` |
| `MinimizedText` | <code>Failed to load gather window presets.</code> | `GatherBuddy/GatherHelper/GatherWindowManager.cs:125` |

### OtterGui 共用 widget 的可見文字
`Interface.AutoGatherListSelector.cs` 明確繼承 `OtterGui.FileSystemSelector`，而表格與 picker 使用 OtterGui filter widget；因此這些不是純粹未使用的 library demo。建議讓 widget 接受 localization provider／override label，而不是直接在 submodule 寫死繁中，以免影響其他語言及未來 rebase。
| 原始字串 | 位置 |
|---|---:|
| <code>Filter...</code> | `OtterGui/Classes/FilterUtility.cs:23` |
| <code>Unlock</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:90` |
| <code>Lock</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:90` |
| <code>Dissolve Folder</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:98` |
| <code>Remove this folder and move all its children to its parent-folder, if possible.</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:100` |
| <code>Expand All Descendants</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:105` |
| <code>Successively expand all folders that descend from this folder, including itself.</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:111` |
| <code>Collapse All Descendants</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:116` |
| <code>Successively collapse all folders that descend from this folder, including itself.</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:122` |
| <code>Enter a full path here to move or rename the folder. Creates all required parent directories, if possible.</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:135` |
| <code>Set as Quick Move Folder #{which + 1}</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:140` |
| <code>Set this folder as a quick move location{(current.Length &gt; 0 ? $</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:142` |
| <code>Clear Quick Move Folder #{which + 1}</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:150` |
| <code>Clear the current quick move assignment of {current}.</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:152` |
| <code>Move to {folder}</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:166` |
| <code>Move the selected objects to a previously set-up quick move location, if possible.</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:176` |
| <code>Rename Search Path or Move:</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:184` |
| <code>Expand All Directories</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:201` |
| <code>Collapse All Directories</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:207` |
| <code>Filter...</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.State.cs:69` |
| <code>Filter...</code> | `OtterGui/Widgets/ClippedSelectableCombo.cs:75` |
| <code>Create a new, empty folder. Can contain &#x27;/&#x27; to create a directory structure.</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Buttons.cs:53` |
| <code>No {plural} selected.</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Buttons.cs:79` |
| <code>Delete the currently selected {name} entirely from your drive.</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Buttons.cs:80` |
| <code>This can not be undone.</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Buttons.cs:81` |
| <code>Hold {modifier} while clicking to delete the {name}.</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Buttons.cs:83` |
| <code>Locking an item prevents this item from being dragged to other positions. It does not prevent any other manipulations of the item.</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:93` |
| <code>Enter a full path here to move or rename the search path of the leaf. Creates all required parent directories, if possible. Does NOT rename the actual data!</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.Context.cs:196` |
| <code>Moving {name}...</code> | `OtterGui/Filesystem/Selector/FileSystemSelector.DragDrop.cs:27` |

### ECommons 邊界
GBR 大量引用 ECommons，但多數是 automation、Excel、IPC、Atk reader 與 helper，不會自行產生一般玩家文字。`ECommons.ImGuiMethods.Notify` 只轉送 GBR 傳入的訊息，因此應翻譯 GBR call site，而不是修改 ECommons。ECommons 自帶的 Patreon、territory selector、plugin loader、internal log 等 UI 未發現 GBR 主流程會開啟，暫列為 library-owned／不納入 GBR 翻譯。

### 時間與持續時間 formatter（完整補充）
這些字串不是普通 label；本地化時需決定長格式、短格式與 `ET` 縮寫是否分開，並避免破壞排序／匯出格式。
| 格式候選 | 位置 |
|---|---:|
| <code>&gt;{tmp.TotalDays}d</code> | `GatherBuddy.GameData/Time/TimeInterval.cs:116` |
| <code>, CultureInfo.InvariantCulture)} Days</code> | `GatherBuddy.GameData/Time/TimeInterval.cs:117` |
| <code>&gt;{tmp.TotalHours}h</code> | `GatherBuddy.GameData/Time/TimeInterval.cs:119` |
| <code>{tmp.TotalHours:D2}:{tmp.CurrentMinute:D2} Hours</code> | `GatherBuddy.GameData/Time/TimeInterval.cs:120` |
| <code>{tmp.TotalMinutes}:{tmp.CurrentSecond:D2}m</code> | `GatherBuddy.GameData/Time/TimeInterval.cs:122` |
| <code>{tmp.TotalMinutes:D2}:{tmp.CurrentSecond:D2} Minutes</code> | `GatherBuddy.GameData/Time/TimeInterval.cs:123` |
| <code>{start:D2}:00 - {end:D2}:00 ET</code> | `GatherBuddy.GameData/Time/BitfieldUptime.cs:145` |
| <code>{min:D2}:00 - {max + 1:D2}:00 ET</code> | `GatherBuddy.GameData/Time/BitfieldUptime.cs:169` |
| <code>{sStart} - {sEnd} ET</code> | `GatherBuddy.GameData/Time/RepeatingInterval.cs:160` |
| <code>Intuition for 1 Minute</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:257` |
| <code>Intuition for {minutes} Minutes</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:257` |
| <code>Intuition for {minutes}:{seconds:D2} Minutes</code> | `GatherBuddy/Gui/Interface.FishTab.ExtendedFish.cs:259` |
| <code>ET {GatherBuddy.Time.EorzeaHourOfDay:D2}:{GatherBuddy.Time.EorzeaMinuteOfHour:D2}</code> | `GatherBuddy/Gui/Interface.Header.cs:185` |
| <code>{nextHourM:D2}:{nextHourS:D2} Min to next hour.</code> | `GatherBuddy/Gui/Interface.Header.cs:187` |

### Plugin manifest 與發佈 metadata
| 欄位／來源 | 原始內容 |
|---|---|
| `manifest.json:Name` | <code>GatherBuddy Reborn</code> |
| `manifest.json:Description` | <code>Adds commands to simplify gathering by finding nodes and fish and their locations via item name and a UI to keep track of special uptime and weather conditions. Also automatically gathers items based on these conditions using lists that you specify. Automated gathering requires vnavmesh.</code> |
| `manifest.json:Punchline` | <code>Simplify Gathering and Fishing to the extreme.</code> |
| `manifest.json:Tags[0]` | <code>Gathering</code> |
| `manifest.json:Tags[1]` | <code>Fishing</code> |
| `manifest.json:Tags[2]` | <code>Mining</code> |
| `manifest.json:Tags[3]` | <code>Botany</code> |
| `manifest.json:Tags[4]` | <code>Weather</code> |
| `manifest.json:Tags[5]` | <code>Alarms</code> |
| `manifest.json:Tags[6]` | <code>Automatic</code> |
| `manifest.json:Tags[7]` | <code>Forager</code> |
| `manifest.json:CategoryTags[0]` | <code>Jobs</code> |
| `manifest.json:CategoryTags[1]` | <code>Utility</code> |
| `GatherBuddy/GatherBuddyReborn.yaml:1` | <code>name: GatherBuddy Reborn</code> |
| `GatherBuddy/GatherBuddyReborn.yaml:3` | <code>description: |-</code> |
| `GatherBuddy/GatherBuddyReborn.yaml:6` | <code>punchline: Simplify Gathering and Fishing.</code> |
| `GatherBuddy/GatherBuddyReborn.yaml:11` | <code>- Gathering</code> |
| `GatherBuddy/GatherBuddyReborn.yaml:12` | <code>- Fishing</code> |
| `GatherBuddy/GatherBuddyReborn.yaml:13` | <code>- Miner</code> |
| `GatherBuddy/GatherBuddyReborn.yaml:14` | <code>- Botanist</code> |
| `GatherBuddy/GatherBuddyReborn.yaml:15` | <code>- Weather</code> |
| `GatherBuddy/GatherBuddyReborn.yaml:16` | <code>- Alarms</code> |
| `GatherBuddy/GatherBuddyReborn.yaml:17` | <code>- Timer</code> |

`InternalName`、repository URL、API level、author、category identifier 等屬於技術／識別欄位，不應翻譯。`GatherBuddyReborn.yaml` 目前仍標示 API 11，與 API 13 manifest 不一致；這是維護問題，不是翻譯工作。

### Embedded JSON／資料檔邊界
- `CustomInfo/fish_records.json` 是大量數值型釣魚紀錄，不含 UI translation catalog。
- `world_locations.json`、`node_offsets.json` 是座標資料，不翻譯。
- `ScripShopItems.json` 含大量英文 `Name`，但 runtime 的 `ScripShopItem.Name` 實際由 Lumina `Item.Name` 取得；JSON name 是 legacy／資料來源欄位，不應用逐字翻譯代替台服 sheet。
- TSV／JSON export header 是外部交換 schema。即使 UI 翻譯，也應優先維持穩定英文欄位，或明確新增 localized display export，不能無聲改壞相容性。

### 英文 game-data 與 log-only 文字
`ClientLanguage.English` 的使用需逐一分流：`MultiString` 英文欄位與 fuzzy identification 是多語搜尋索引；debug table、verbose log、remote fish-record 描述也可能刻意固定英文。這些通常不屬於 UI 翻譯，不能把所有 `ClientLanguage.English` 直接替換成 `GatherBuddy.Language`。

### 例外訊息（診斷層補充）
| 診斷字串 | 位置 |
|---|---:|
| <code>Invalid job selected</code> | `GatherBuddy/AutoGather/AutoGather.ActionIDs.cs:101` |
| <code>Optional property with key &#x27;{key}&#x27; not found.</code> | `GatherBuddy/AutoGather/AutoGather.Config.cs:153` |
| <code>GatheringWindowReader is null</code> | `GatherBuddy/AutoGather/AutoGather.Gather.cs:145` |
| <code>GatheringWindowReader is null</code> | `GatherBuddy/AutoGather/AutoGather.Gather.cs:266` |
| <code>Embedded resource {SoundResource} not found.</code> | `GatherBuddy/AutoGather/Helpers/SoundHelper.cs:27` |
| <code>Embedded resource not found.</code> | `GatherBuddy/CustomInfo/WorldData.cs:50` |
| <code>Embedded resource not found.</code> | `GatherBuddy/CustomInfo/WorldData.cs:171` |
| <code>Could not find embedded resource {RemoteFishRecordsFileName}</code> | `GatherBuddy/FishTimer/FishRecorder.Remote.cs:135` |
| <code>Could not deserialize remote fish records.</code> | `GatherBuddy/FishTimer/FishRecorder.Remote.cs:140` |
| <code>Could not fetch any aetherytes, this is certainly an error, terminating.</code> | `GatherBuddy.GameData/GameData.cs:115` |
| <code>Could not fetch any gatherables, this is certainly an error, terminating.</code> | `GatherBuddy.GameData/GameData.cs:125` |
| <code>Could not fetch any gathering nodes, this is certainly an error, terminating.</code> | `GatherBuddy.GameData/GameData.cs:144` |
| <code>Could not fetch any bait, this is certainly an error, terminating.</code> | `GatherBuddy.GameData/GameData.cs:158` |
| <code>Could not fetch any fish, this is certainly an error, terminating.</code> | `GatherBuddy.GameData/GameData.cs:172` |
| <code>Could not fetch any fishing spots, this is certainly an error, terminating.</code> | `GatherBuddy.GameData/GameData.cs:188` |
| <code>Invalid fishing spot!</code> | `GatherBuddy.GameData/GameData.cs:270` |
| <code>Could not find weather {w}.</code> | `GatherBuddy.GameData/Data/Fish/DataBase.cs:37` |
| <code>Could not find weather {w}.</code> | `GatherBuddy.GameData/Data/Fish/DataBase.cs:58` |
| <code>Could not find bait {baitId.Value}.</code> | `GatherBuddy.GameData/Data/Fish/DataBase.cs:94` |
| <code>Could not find fish {moochId}.</code> | `GatherBuddy.GameData/Data/Fish/DataBase.cs:132` |
| <code>Could not find bait {baitId}.</code> | `GatherBuddy.GameData/Data/Fish/DataBase.cs:155` |
| <code>Could not find fish {f}.</code> | `GatherBuddy.GameData/Data/Fish/DataBase.cs:158` |
| <code>Could not find fish {p.Item1}.</code> | `GatherBuddy.GameData/Data/Fish/DataBase.cs:183` |
| <code>Could not find fish {fishId}.</code> | `GatherBuddy.GameData/Data/Fish/DataBase.cs:279` |
| <code>Could not find cosmic fishing mission {value}.</code> | `GatherBuddy.GameData/Data/Fish/DataBase.cs:328` |
| <code>Unsupported client language: {language}.</code> | `GatherBuddy.GameData/Utility/MultiString.cs:63` |

例外文字原則上保留英文有利於 upstream 搜尋；若玩家會看到，應提供繁中外層摘要並將原始 exception 放在詳細資料／log，而不是翻譯 stack trace。

### Raw／multiline／UTF-8 literal 檢查
主專案未找到 C# raw string literal（`"""`）。`u8` UTF-8 literal 已由前兩輪與本輪 OtterGui 掃描涵蓋；多行 `Content` 與 `HelpMessage` 則已使用區塊掃描補上。

## 第四輪差分補漏
最後一輪改用「全 repository 英文字串減去文件已記錄來源位置」的差分掃描，而不是再依 UI API 名稱搜尋。這確實找出前面方法漏掉的 constructor/default-data 類文字，以下已補入正式基準。

### 最後找到的實質缺漏
| 類型 | 新增位置 | 結論 |
|---|---:|---|
| Color 設定名稱與說明 | 82 | P1：由 `ColorId.Data()` 間接供設定頁顯示。 |
| 預設 Gather Group 描述 | 11 | P1：group key 兼具識別用途，描述可翻譯；名稱應分離 display 與 stable key。 |
| 先前漏掉的執行期訊息 | 9 | P0：聊天錯誤、完整 SeString 句型及命令錯誤中的動態名詞。 |
| 遊戲右鍵選單 | 2 | P0/P1：Dalamud context menu 直接可見。 |
| 預設／匯入名稱與 fallback | 5 | 混合：部分可翻譯，部分需避免改壞持久化名稱。 |

### Color 設定名稱與說明（完整補充）
| 名稱 | 說明 | 位置 |
|---|---|---:|
| <code>Interface Available Items</code> | <code>Items that are always or currently available.</code> | `GatherBuddy/Config/ColorId.cs:61` |
| <code>Interface Upcoming Items</code> | <code>Items that are not currently available.</code> | `GatherBuddy/Config/ColorId.cs:62` |
| <code>Interface Dependent Available Fish</code> | <code>Fish that are currently available based on their own conditions, but require intuition or mooches that have other requirements.</code> | `GatherBuddy/Config/ColorId.cs:63` |
| <code>Interface Dependent Upcoming Fish</code> | <code>Fish that are not currently available based on their own conditions, but also require intuition or mooches that have other requirements.</code> | `GatherBuddy/Config/ColorId.cs:64` |
| <code>Interface Disabled Text</code> | <code>Text for disabled objects in selectors.</code> | `GatherBuddy/Config/ColorId.cs:65` |
| <code>Warning Background</code> | <code>The background color of warning badges in the user interface.</code> | `GatherBuddy/Config/ColorId.cs:66` |
| <code>Custom Location Data Background</code> | <code>The background of customly set aetherytes or coordinates for specific locations.</code> | `GatherBuddy/Config/ColorId.cs:67` |
| <code>Highlight Text</code> | <code>Color used to highlight text under specific circumstances.</code> | `GatherBuddy/Config/ColorId.cs:68` |
| <code>Available Bait</code> | <code>Color used to highlight bait in the fish window if you carry the bait in your inventory.</code> | `GatherBuddy/Config/ColorId.cs:69` |
| <code>Custom Fish Data</code> | <code>Color used to highlight fish with custom overriden data in the fish table.</code> | `GatherBuddy/Config/ColorId.cs:70` |
| <code>Fish Timer Window Weak Tug</code> | <code>Fish that bite with a weak tug (!).</code> | `GatherBuddy/Config/ColorId.cs:72` |
| <code>Fish Timer Window Strong Tug</code> | <code>Fish that bite with a strong tug (!!).</code> | `GatherBuddy/Config/ColorId.cs:73` |
| <code>Fish Timer Window Legendary Tug (Precision Hookset)</code> | <code>Fish that bite with a legendary tug (!!!) and require Precision Hookset if in Patience.</code> | `GatherBuddy/Config/ColorId.cs:74` |
| <code>Fish Timer Window Legendary Tug (Powerful Hookset)</code> | <code>Fish that bite with a legendary tug (!!!) and require Powerful Hookset if in Patience.</code> | `GatherBuddy/Config/ColorId.cs:75` |
| <code>Fish Timer Window Weak Tug (Uncaught)</code> | <code>Fish that bite with a weak tug (!), but that were not caught with the current bait yet.</code> | `GatherBuddy/Config/ColorId.cs:76` |
| <code>Fish Timer Window Strong Tug (Uncaught)</code> | <code>Fish that bite with a strong tug (!!), but that were not caught with the current bait yet.</code> | `GatherBuddy/Config/ColorId.cs:77` |
| <code>Fish Timer Window Legendary Tug (Precision Hookset, Uncaught)</code> | <code>Fish that bite with a legendary tug (!!!) and require Precision Hookset if in Patience, but that were not caught with the current bait yet.</code> | `GatherBuddy/Config/ColorId.cs:78` |
| <code>Fish Timer Window Legendary Tug (Powerful Hookset, Uncaught)</code> | <code>Fish that bite with a legendary tug (!!!) and require Powerful Hookset if in Patience, but that were not caught with the current bait yet.</code> | `GatherBuddy/Config/ColorId.cs:79` |
| <code>Fish Timer Window Unknown Tug</code> | <code>Fish that bite with an unknown tug.</code> | `GatherBuddy/Config/ColorId.cs:80` |
| <code>Fish Timer Window Unavailable Fish</code> | <code>Fish that are currently unavailable due to their conditions.</code> | `GatherBuddy/Config/ColorId.cs:81` |
| <code>Fish Timer Window Progress Bar</code> | <code>The straight line that indicates current time progress.</code> | `GatherBuddy/Config/ColorId.cs:82` |
| <code>Fish Timer Window Bite time Highlight Markers (Bait)</code> | <code>The two lines that indicate the beginning and end of the recorded bite window for a specific fish over your current bait.</code> | `GatherBuddy/Config/ColorId.cs:83` |
| <code>Fish Timer Window Bite time Highlight Markers (Overall)</code> | <code>The two lines that indicate the beginning and end of the recorded bite window for a specific fish over all baits.</code> | `GatherBuddy/Config/ColorId.cs:84` |
| <code>Fish Timer Window Text</code> | <code>Text in the fish timer window.</code> | `GatherBuddy/Config/ColorId.cs:85` |
| <code>Fish Timer Window Background</code> | <code>The background of the fish timer window.</code> | `GatherBuddy/Config/ColorId.cs:86` |
| <code>Fish Timer Window Lure Dead Zone Hatching</code> | <code>Hatched block indicating time when fish may not be caught due to lure cooldown.</code> | `GatherBuddy/Config/ColorId.cs:87` |
| <code>Header Eorzea Time Background</code> | <code>The background of the Eorzea Time field in the main interface header.</code> | `GatherBuddy/Config/ColorId.cs:89` |
| <code>Header Next Eorzea Hour Background</code> | <code>The background of the Time to Next Eorzea Hour field in the main interface header.</code> | `GatherBuddy/Config/ColorId.cs:90` |
| <code>Header Next Eorzea Background</code> | <code>The background of the Time to Next Weather field in the main interface header.</code> | `GatherBuddy/Config/ColorId.cs:91` |
| <code>Weather Tab Current Weather Column</code> | <code>The background color of the cells depicting the current weather in the weather tab.</code> | `GatherBuddy/Config/ColorId.cs:93` |
| <code>Weather Tab Last Weather Column</code> | <code>The background color of the cells depicting the last weather in the weather tab.</code> | `GatherBuddy/Config/ColorId.cs:94` |
| <code>Weather Tab Current Weather Header</code> | <code>The background color of header cell depicting the starting time of the current weather in the weather tab.</code> | `GatherBuddy/Config/ColorId.cs:95` |
| <code>Weather Tab Last Weather Header</code> | <code>The background color of header cell depicting the starting time of the last weather in the weather tab.</code> | `GatherBuddy/Config/ColorId.cs:96` |
| <code>Spearfish Helper Fish Background</code> | <code>The background color of each fish name overlayed onto the moving fish in the spearfish helper.</code> | `GatherBuddy/Config/ColorId.cs:98` |
| <code>Spearfish Helper List Background</code> | <code>The background color of the list of available fish in the spearfish helper.</code> | `GatherBuddy/Config/ColorId.cs:99` |
| <code>Spearfish Helper Center Line</code> | <code>The color of the line straight up from the center of the spear.</code> | `GatherBuddy/Config/ColorId.cs:100` |
| <code>Spearfish Helper Fish Text</code> | <code>The text color of each fish name overlayed onto the moving fish in the spearfish helper.</code> | `GatherBuddy/Config/ColorId.cs:101` |
| <code>Gather Window Background</code> | <code>The background of the gather window.</code> | `GatherBuddy/Config/ColorId.cs:103` |
| <code>Gather Window Text</code> | <code>Color of always available items in the gather window.</code> | `GatherBuddy/Config/ColorId.cs:104` |
| <code>Gather Window Available Item</code> | <code>Color of currently but not always available items in the gather window.</code> | `GatherBuddy/Config/ColorId.cs:105` |
| <code>Gather Window Upcoming Item</code> | <code>Color of currently unavailable items in the gather window.</code> | `GatherBuddy/Config/ColorId.cs:106` |

### 預設 Gather Group（完整補充）
這些名稱可被命令與儲存資料引用，因此不宜直接把 stable key 改成中文；應保留 key，另提供 localized display name／description。
| Stable key | 可翻譯描述 | 位置 |
|---|---|---:|
| `darkmatter` | <code>Collects all nodes that provide dark matter clusters.</code> | `GatherBuddy/GatherGroup/DefaultGroups.cs:46` |
| `80***` | <code>Contains exarchic crafting nodes.</code> | `GatherBuddy/GatherGroup/DefaultGroups.cs:106` |
| `80**` | <code>Contains neo-ishgardian / aesthete crafting nodes.</code> | `GatherBuddy/GatherGroup/DefaultGroups.cs:107` |
| `90*` | <code>Contains classical crafting nodes.</code> | `GatherBuddy/GatherGroup/DefaultGroups.cs:108` |
| `90**` | <code>Contains Rinascita crafting nodes.</code> | `GatherBuddy/GatherGroup/DefaultGroups.cs:109` |
| `90***` | <code>Contains Diadochos crafting nodes.</code> | `GatherBuddy/GatherGroup/DefaultGroups.cs:110` |
| `100*` | <code>Contains Archeo Kingdom crafting nodes.</code> | `GatherBuddy/GatherGroup/DefaultGroups.cs:111` |
| `100**` | <code>Contains Ceremonial crafting nodes.</code> | `GatherBuddy/GatherGroup/DefaultGroups.cs:112` |
| `100purple` | <code>Contains level 100 purple scrip nodes.</code> | `GatherBuddy/GatherGroup/DefaultGroups.cs:113` |
| `100orange` | <code>Contains level 100 orange scrip nodes.</code> | `GatherBuddy/GatherGroup/DefaultGroups.cs:114` |
| `90sand` | <code>Contains the nodes for the group of 90 aethersands.</code> | `GatherBuddy/GatherGroup/DefaultGroups.cs:116` |

### 執行期訊息與右鍵選單補充
| 原始句型／選單 | 位置 |
|---|---:|
| <code>Bait &#x27;{bait}&#x27; for fish &#x27;{fish}&#x27; not in inventory. Auto-fishing cannot continue.</code> | `GatherBuddy/AutoGather/AutoGather.Actions.cs:258` |
| <code>You have fish on your auto-gather list but you have not opted in to fishing data collection. Auto-gather cannot continue. Please enable fishing data collection in your configuration options or remove fish from your auto-gather lists.</code> | `GatherBuddy/AutoGather/AutoGather.cs:476` |
| <code>No position data for fishing spot {spot}. Auto-Fishing cannot continue. Please, manually fish at least once at {spot} so GBR can know its location.</code> | `GatherBuddy/AutoGather/AutoGather.cs:1533` |
| <code>No alternate position data for fishing spot {spot}. Auto-Fishing cannot continue.</code> | `GatherBuddy/AutoGather/AutoGather.cs:1556` |
| <code>Collectables are unlocked by {quest} quest, which can be started in {location}.</code> | `GatherBuddy/AutoGather/AutoGather.cs:2107` |
| <code>Gather Manually</code> | `GatherBuddy/Plugin/ContextMenu.cs:33` |
| <code>Add to Auto-Gather List</code> | `GatherBuddy/Plugin/ContextMenu.cs:44` |
| <code>[Alarm]</code> | `GatherBuddy/Plugin/Communicator.cs:268` |
| <code>item</code> | `GatherBuddy/GatherBuddy.Commands.cs:112` |
| <code>item</code> | `GatherBuddy/GatherBuddy.Commands.cs:120` |
| <code>item</code> | `GatherBuddy/GatherBuddy.Commands.cs:128` |
| <code>fish</code> | `GatherBuddy/GatherBuddy.Commands.cs:136` |

### 預設名稱、匯入描述與 fallback
| 原始值 | 處理注意 | 位置 |
|---|---|---:|
| <code>Default</code> | Persisted preset name; localize display separately. | `GatherBuddy/AutoGather/AutoGather.Config.cs:234` |
| <code>Default</code> | Persisted preset name; localize display separately. | `GatherBuddy/AutoGather/ConfigPreset.cs:198` |
| <code>Imported from Artisan</code> | Imported list description; user-visible. | `GatherBuddy/AutoGather/Helpers/Reflection.cs:86` |
| <code>Unknown</code> | Fallback bait display name. | `GatherBuddy.GameData/Structs/Bait.cs:11` |
| <code>Unknown</code> | Default field value for the same fallback bait display name. | `GatherBuddy.GameData/Structs/Bait.cs:13` |

### 差分掃描後確認為非翻譯目標
- `TaskManager.Enqueue(..., "Wait until ...")` 等字串是 task/debug label，不是一般玩家 UI；除非未來做 task inspector，否則保留英文。
- `CollectableNpcLocations` 的 `Solution Nine`（`GatherBuddy/AutoGather/Collectables/CollectableNpcLocations.cs:13`）、`Eulmore`（`:25`、`:49`）、`Old Gridania`（`:34`）不應硬翻；應以 Territory/Aetheryte ID 從台服 Lumina sheet 取得名稱。`LifestreamCommand`（`:21`、`:41`）必須保留該插件接受的 command token。
- `FishRecorder.Record` 固定英文描述目前屬 remote/debug record，應與玩家 UI 分流。
- `obj/` 下產生的 assembly attribute、檔名、resource 名稱、addon 名稱、log reason 與程式碼產生器字串均排除。

經這次差分掃描後，未再發現新的高可信一般玩家字串來源類型。剩餘可能性主要是執行期由外部插件／Dalamud／遊戲 sheet 產生的文字，無法靠此 repository 靜態字串盤點控制。

## 不應直接翻譯的字串
以下字串應保留為程式／協定資料，或另行評估，不應與一般 UI 翻譯混在一起：
- ImGui ID：`##...`、`###...`，以及只用於 widget identity 的 internal name。
- Slash commands 與參數：`/gather`、`/gatherfish`、`/li auto` 等；說明文字可翻譯，但命令本身不可翻。
- IPC channel、plugin internal name、addon 名稱與 callback 名稱。
- JSON property、匯入／匯出格式欄位、正規表示式、檔案副檔名及 URL。
- 遊戲資料名稱；應從 Lumina 的 `TraditionalChinese` sheet 取得。
- AutoHook、vnavmesh、Lifestream、Allagan Tools 等第三方插件名稱。
## 建議的下一步
1. 先建立最小本地化介面，例如 `Loc.Get(key)`／`Loc.Format(key, ...)`，不要直接把英文逐行改成中文。
2. 第一階段只遷移 P0：runtime message、主頁籤、Auto-Gather 與 Config；保留英文 fallback。
3. 為 placeholder、換行、ImGui `##id` 分離及 fallback 建立 focused tests。
4. 第二階段處理資料表欄位、tooltip、context menu、Alarm、Record 與 Stats。
5. 最後決定是否翻譯 Debug UI；第三方名稱、遊戲資料與 slash command 維持原樣。
6. 每批翻譯都在台服實際檢查字寬、截斷、tooltip 換行、表格欄寬與按鈕 ID 是否穩定。
