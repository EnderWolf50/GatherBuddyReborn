# AGENTS.md

## Repository overview

GatherBuddyReborn is a Dalamud plugin for Final Fantasy XIV gathering automation. It covers automated MIN/BTN gathering, fishing support, resource queues, route movement through vnavmesh, and optional integrations such as AutoHook.

This checkout keeps the official Git lineage from:

```text
https://github.com/FFXIV-CombatReborn/GatherBuddyReborn
```

The `api13` branch is maintained for the Taiwan Traditional Chinese client and Dalamud API 13. The official API 13 base is `f77e7a4442f76fa60ef30ac87aa201e81bf8f158`.

Read `docs/TW_API13_CHANGES.md` before changing language handling, fishing chat parsing, fishing collectable confirmation, AutoHook integration, or bait selection.

## Important project areas

- `GatherBuddy/`: main Dalamud plugin, AutoGather, UI, IPC integrations, fishing recorder, and runtime helpers.
- `GatherBuddy.GameData/`: Lumina-backed game data and localized names.
- `GatherBuddy.Models/`: shared data models.
- `GatherBuddy.Levenshtein/`: string matching support.
- `OtterGui/` and `ECommons/`: bundled supporting projects.
- `docs/`: maintenance notes for regional patches and future rebases.

## Taiwan API 13 requirements

- Use `ClientLanguage.TraditionalChinese` for the Taiwan client. Do not substitute `ClientLanguage.ChineseTraditional`; they are distinct enum members in this environment.
- Build with the official `Dalamud.NET.Sdk` and resolve assemblies through `$DALAMUD_HOME`.
- Do not introduce `Dalamud.CN.NET.Sdk` or `Use_Dalamud_CN` for this branch.
- Unknown `ClientLanguage` values should fail fast. Do not hide unsupported languages behind a broad `catch (Exception)` or unconditional English fallback.
- Add localized regexes and UI matchers only from real client messages or screenshots. Record the sample and verification level in `docs/TW_API13_CHANGES.md`.
- Preserve the official repository as `origin`; do not base maintenance work on an unofficial fork.

## Build and verification

`$DALAMUD_HOME` must point to the Taiwan Dalamud API 13 environment. Use:

```bash
dotnet restore GatherBuddy/GatherBuddy.csproj --locked-mode \
  "-p:DalamudLibPath=${DALAMUD_HOME}\\" --nologo

dotnet build GatherBuddy/GatherBuddy.csproj -c Release --no-restore \
  "-p:DalamudLibPath=${DALAMUD_HOME}\\" --nologo
```

Before committing:

```bash
git -c core.whitespace=cr-at-eol diff --check
```

For behavior changes without an existing test suite, create a focused temporary verification under the OS temp directory with a `hermes-verify-` prefix. Remove it after execution. Compilation and ad-hoc checks do not replace in-game testing; clearly distinguish code verification from Taiwan-client runtime verification.

The packaged plugin is expected at:

```text
GatherBuddy/bin/Release/GatherBuddyReborn/latest.zip
```

Its manifest must remain at Dalamud API level 13 on this branch.

## Deployment convention

After a successful Release build, deploy plugin files to:

```text
D:\Games\FFXIV Plugins\GatherBuddyReborn
```

Copy the contents of the Release output while excluding the direct `Release/GatherBuddyReborn` package directory, which would otherwise create a nested duplicate folder. Verify deployed files against the build output by SHA-256.

## Change discipline

- Inspect definitions and all relevant call paths before editing.
- Keep regional patches small and easy to rebase onto a future official API 14 branch.
- When fixing a behavior, check sibling paths for the same issue; fishing bait changes currently have both ready-state and post-arrival paths.
- Do not commit, push, rebase, or rewrite history unless explicitly requested.
- Do not claim gameplay behavior is verified unless it was tested in the game. Record pending runtime checks in the Taiwan change document.
