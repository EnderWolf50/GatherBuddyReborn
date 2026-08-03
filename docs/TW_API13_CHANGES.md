# GatherBuddyReborn 台灣 API 13 修改紀錄

本文件記錄以官方 GatherBuddyReborn 為基礎，針對台灣 Dalamud API 13、繁體中文客戶端、釣魚訊息、收藏品確認，以及 AutoHook 魚餌協調所做的修改。

> 最後整理：2026-08-03 18:20:42 +0800
> 官方 repository：<https://github.com/FFXIV-CombatReborn/GatherBuddyReborn>
> API 13 官方基準：`f77e7a4442f76fa60ef30ac87aa201e81bf8f158`
> 維護分支：`api13`

## 1. 原始碼與建置基礎

本分支直接延續官方 repository 歷史，沒有使用第三方 fork 作為交付基礎。

建置使用官方 `Dalamud.NET.Sdk`，並以 `$DALAMUD_HOME` 指向台灣版 Dalamud API 13 安裝環境：

```bash
dotnet restore GatherBuddy/GatherBuddy.csproj --locked-mode \
  "-p:DalamudLibPath=${DALAMUD_HOME}\\" --nologo

dotnet build GatherBuddy/GatherBuddy.csproj -c Release --no-restore \
  "-p:DalamudLibPath=${DALAMUD_HOME}\\" --nologo
```

不需要：

- `Dalamud.CN.NET.Sdk`
- `<Use_Dalamud_CN>true</Use_Dalamud_CN>`
- 額外的 CN SDK build props

相關 commits：

| Commit | 說明 |
|---|---|
| `18ebe661` | 最初的 API 13／繁中客戶端適配；其中部分早期作法後來已被後續 commits 修正或取代。 |
| `bd1ce703` | 恢復使用官方 Dalamud API 13 SDK。 |
| `ad0a3bee` | 強化區域物品名稱 sheet 載入與 fallback。 |
| `e1006437` | 改用台灣客戶端實際使用的 `TraditionalChinese` enum。 |

## 2. 繁體中文物品名稱與語言列舉

### 問題

台灣 Dalamud API 13 runtime 實際傳入：

```csharp
ClientLanguage.TraditionalChinese
```

而不是先前假設的：

```csharp
ClientLanguage.ChineseTraditional
```

兩者是不同的 enum member。使用錯誤 member 時，插件啟動會發生：

```text
Unsupported client language: TraditionalChinese
```

### 修正

以下位置改用 `ClientLanguage.TraditionalChinese`：

- `GatherBuddy.GameData/Utility/MultiString.cs`
- `GatherBuddy/Plugin/Identificator.cs`
- `GatherBuddy/FishTimer/Parser/FishingParser.Regexes.cs`

`MultiString` 會載入繁中物品名稱；若區域客戶端缺少可選語言 sheet，僅捕捉可預期的 Lumina sheet 例外，並使用 cache 避免每個物品重複探測缺少的 sheet。未知 `ClientLanguage` 仍維持 fail-fast，不會無條件靜默映射成英文。

## 3. 繁體中文釣魚聊天訊息解析

檔案：

```text
GatherBuddy/FishTimer/Parser/FishingParser.Regexes.cs
```

相關 commits：

| Commit | 說明 |
|---|---|
| `505942a6` | 讓 `TraditionalChinese` 不會阻止釣魚 parser 初始化；在取得台服樣本前暫時 fallback。 |
| `7912b735` | 使用台服實際訊息加入完整繁中 parser。 |

目前的繁中 patterns：

### 開始釣魚並取得釣場名稱

```regex
在(?<FishingSpot>.+)甩出了魚線開始釣魚。
```

### 未發現的釣場

```text
未發現的釣場
```

### 以小釣大

```regex
開始利用上鉤的.+嘗試以小釣大
```

### 發現新釣場並取得釣場名稱

```regex
將新釣場「(?<FishingSpot>.+)」記錄到了釣魚筆記中！
```

這些 patterns 使用：

```csharp
RegexOptions.Compiled
| RegexOptions.NonBacktracking
| RegexOptions.ExplicitCapture
```

## 4. Auto Collectables 繁中收藏品確認

檔案：

```text
GatherBuddy/AutoGather/AutoGather.FishingCollectable.cs
```

狀態：已納入 `api13` 維護分支的台服 patch。

### 台服實際確認視窗樣本

```text
確定要將下列道具收為收藏品嗎？
收藏價值：581

收藏品無法交易，也無法在市場上出售。

靈岩之劍
```

原始程式只辨識英文、日文、德文與法文收藏價值文字，因此繁中視窗會在第一階段被忽略。

已在 `CollectablePatterns` 加入：

```text
收藏價值
```

### 現有處理流程

1. 確認 `AutoCollectablesFishing` 已啟用。
2. 找到並確認 `SelectYesno` addon 已 ready。
3. 使用 `收藏價值` 辨識繁中收藏品視窗。
4. 從 `AtkValues[15]` 取得物品名稱並移除 SeIcon 字元。
5. 在 Lumina `Item` sheet 中尋找收藏品。
6. 從視窗文字取得第一組數字；上述樣本解析為 `581`。
7. 讀取 `CollectablesShopRefine.LowCollectability`：
   - 實際收藏價值達標：按 Yes。
   - 未達標：按 No。
8. 沒有 `CollectablesShopItem` 時：
   - 可精選魚類直接接受。
   - `WKSItemInfo` 宇宙探索魚類直接接受。

### 已完成驗證

Focused verification 已確認：

```text
TRADITIONAL_CHINESE_COLLECTABLE_DIALOG=PASS
PARSED_COLLECTABILITY=581
```

### 尚需遊戲內驗證

- `AtkValues[15]` 在台服是否穩定提供「靈岩之劍」等繁中物品名稱。
- 達標時是否實際按下「是」。
- 未達標時是否實際按下「否」。

## 5. AutoHook 與 GBR 魚餌所有權

相關檔案：

```text
GatherBuddy/AutoGather/FishingBaitPolicy.cs
GatherBuddy/AutoGather/AutoGather.Actions.cs
GatherBuddy/Plugin/Executor.cs
```

狀態：已納入 `api13` 維護分支的台服 patch。

### 原始行為

即使 GBR 已選擇並啟用 AutoHook preset，GBR 仍會：

1. 根據 `target.Fish.InitialBait` 選餌。
2. 缺少初始魚餌時嘗試萬能擬餌（Item ID `29717`）。
3. 呼叫 `CurrentBait.ChangeBait()`。

這可能覆蓋使用者 AutoHook preset 所希望使用的魚餌。相同問題也存在於傳送後切換漁師裝備的路徑。

### 新政策

新增：

```csharp
FishingBaitPolicy.ShouldLetGatherBuddySelectBait(
    bool useAutoHook,
    bool autoHookAvailable,
    uint currentBait)
```

規則：

```text
讓 GBR 選擇魚餌 =
    沒有使用 AutoHook
    或 AutoHook 不可用
    或當前魚餌 ID 為 0
```

行為表：

| GBR 使用 AutoHook | AutoHook 可用 | 當前魚餌 | GBR 行為 |
|---:|---:|---:|---|
| 是 | 是 | 非 `0` | 跳過 GBR 自動選餌與 `ChangeBait()`，交由 AutoHook 管理。 |
| 是 | 是 | `0` | 執行 GBR fallback，避免完全沒有魚餌。 |
| 否 | 任意 | 任意 | 保留 GBR 內建選餌。 |
| 是 | 否 | 任意 | 保留 GBR 內建選餌。 |

政策套用於兩條路徑：

1. 每次釣魚回到 `FishingState.None`／`FishingState.PoleReady` 的準備拋竿流程。
2. 傳送抵達後切換漁師裝備的流程。

另外，fallback 找不到任何魚餌時，現在會在 `AbortAutoGather()` 後立即返回，不再繼續當次 AutoHook 啟動流程。

### 已完成驗證

Focused verification 已覆蓋四種政策組合，並確認兩條產品路徑皆已接入政策：

```text
FISHING_BAIT_POLICY=PASS
READY_STATE_POLICY_WIRED=PASS
ARRIVAL_POLICY_WIRED=PASS
AD_HOC_FISHING_BAIT_VERIFY=PASS
```

### 尚需遊戲內驗證

建議建立一個魚餌與 GBR `InitialBait` 不同的 AutoHook preset，確認：

1. 當前魚餌非 `0` 時，GBR 不會改回內建魚餌。
2. 當前魚餌為 `0` 時，GBR 只執行一次 fallback。
3. AutoHook 不可用時，GBR 仍可使用內建魚餌。
4. 以小釣大、換釣場及換目標魚時沒有額外的換餌競態。

## 6. 最近建置與封裝驗證

使用台灣 `$DALAMUD_HOME` 重新執行 Release build：

```text
Build succeeded.
0 Error(s)
```

封裝 manifest：

```text
DalamudApiLevel: 13
AssemblyVersion: 7.2.2.4
```

套件位置：

```text
GatherBuddy/bin/Release/GatherBuddyReborn/latest.zip
```

部署位置：

```text
D:\Games\FFXIV Plugins\GatherBuddyReborn
```

部署工具已驗證 18 個 Release 檔案的 SHA-256 一致性。

> 編譯成功只證明原始碼與 API 13 組件相容；繁中 UI 文本、addon layout、AutoHook IPC 時序與實際按鈕操作仍必須在遊戲中驗證。

## 7. 台服 patch 涉及的主要檔案

目前台服釣魚與收藏品 patch 涉及：

```text
GatherBuddy/AutoGather/AutoGather.Actions.cs
GatherBuddy/AutoGather/AutoGather.FishingCollectable.cs
GatherBuddy/AutoGather/FishingBaitPolicy.cs
GatherBuddy/FishTimer/Parser/FishingParser.Regexes.cs
GatherBuddy/Plugin/Executor.cs
docs/TW_API13_CHANGES.md
```

提交前應再次執行：

```bash
git -c core.whitespace=cr-at-eol diff --check

dotnet build GatherBuddy/GatherBuddy.csproj -c Release --no-restore \
  "-p:DalamudLibPath=${DALAMUD_HOME}\\" --nologo
```

並完成至少一次台服遊戲內收藏品確認及 AutoHook 魚餌測試。
