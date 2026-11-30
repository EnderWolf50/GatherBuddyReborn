# GatherBuddyReborn Taiwan API 13 branch

`api13` keeps FFXIV-CombatReborn/GatherBuddyReborn at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch, and before changing language handling, fishing chat parsing, fishing collectable confirmation, AutoHook integration, or bait selection.

## Invariants

- Use `ClientLanguage.TraditionalChinese` for the Taiwan client. `ClientLanguage.ChineseTraditional` is a different enum member in this environment.
- Build with the official `Dalamud.NET.Sdk` and resolve assemblies through `$DALAMUD_HOME`. Do not add `Dalamud.CN.NET.Sdk`, `Use_Dalamud_CN`, or CN SDK build props.
- Fail fast on an unknown `ClientLanguage`. Do not hide an unsupported language behind a broad `catch (Exception)` or an unconditional English fallback.
- Add a localized regex or UI matcher only from a real client message or screenshot, and record the sample and how far it was verified in `docs/TW_API13_CHANGES.md`.
- Keep the official repository as remote `upstream` and the fork as `origin`. Do not base maintenance work on an unofficial fork.
- Inspect definitions and all relevant call paths before editing. When fixing a behavior, check sibling paths for the same issue. Bait selection has two paths, the ready-state path and the post-arrival path.
- For a behavior change without a test suite, write a focused temporary check under the OS temp directory with a `hermes-verify-` prefix, and remove it after the run.
- Before committing, run `git -c core.whitespace=cr-at-eol diff --check`.
- Do not commit, push, rebase, or rewrite history unless asked.
- Do not call gameplay behavior verified unless it was tested in game. Record pending checks in `docs/TW_API13_CHANGES.md`.
