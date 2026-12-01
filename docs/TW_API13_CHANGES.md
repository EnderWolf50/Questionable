# Questionable Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/PunishXIV/Questionable> (remote `upstream`, default branch `new-main`). The fork is remote `origin`.
- Base: `34735346f55d7694cfa1b2bf379830bf77aff0df` ("Dailies checked by Lumi", tag `v13.68.129.2`, committed 2025-12-16). At this commit `Questionable/Questionable.csproj` uses `Dalamud.NET.Sdk/13.0.0` with `DalamudPackager` 13.1.0, `global.json` pins SDK 9.0, and `Directory.Build.targets` sets `Version` 13.68.129.2.
- Evidence: the next upstream commit moving `Dalamud.NET.Sdk` is `46128766fa8a4804b9550e5b26a49d63bf98a5e1` ("api14, at least in theory", 2025-12-17), whose first parent is the base. It moves `Dalamud.NET.Sdk` and `DalamudPackager` from 13 to 14, `Version` to 14.197.0.0, and the `LLib` submodule.
- Submodules: `LLib` at `c766d4e53ce543ca7da9c1f708cae835b7653a5a` (<https://github.com/qstxiv/LLib.git>), `vendor/NotificationMasterAPI` at `4820166aebf63290616e7f9090b514936eab13b3`. Both are upstream's pins, unchanged.
- Other remote compared: `reference`, <https://github.com/cycleapple/Questionable> branch `api13-tw` at `7ba45d6f497530f757c7a026df3082d8abbf7918`. Its merge base with upstream is this same base. None of its 9 commits is ported:
  - `f71531737` (drops `AbandonQuest` and rewrites the chocobo taxi stand listing in `Questionable/Controller/CommandHandler.cs` and `Questionable/Controller/QuestController.cs`): works around ClientStructs members its Taiwan Dalamud lacks. This branch compiles against the Taiwan Dalamud with those members, and `GameMain.ExecuteCommand` resolves on the Taiwan `ffxiv_dx11.exe` (1 match). Not needed, and porting it would remove the abandon-quest feature.
  - `67c948a90` (skips duties whose `TerritoryType` row is missing in `Questionable/Windows/ConfigComponents/DutyConfigComponent.cs`): the Taiwan game data, read with this branch's Lumina in `TraditionalChinese`, gives 70 duties with no invalid territory reference, and upstream's query runs without throwing. Not needed.
  - `2e935d9e8`: renumbers `StateCommandType` in `Questionable/Controller/CombatModules/RotationSolverRebornModule.cs` for RotationSolverReborn `7.3.5.0`, which conflicts with the Taiwan API 13 RotationSolverReborn `7.3.8.29` (see `AGENTS.md`). It also changes the Pandora's Box IPC in `Questionable/External/PandorasBoxIpc.cs` to retry while the IPC is not ready and to log at debug level. That is a behaviour change, not a Taiwan fix. Skipped.
  - `b4303ebb8`: `BaseId` to `DataId` in `GatheringPathRenderer`, a separate editor plugin outside the Questionable package, for the same older Dalamud. Skipped.
  - `7ba45d6f4` ("Add safe automatic quest continuation"): a new feature. Skipped.
  - `8bef934d6`, `fdba230ef`, `e9aa88772`, `5c74be2cf`: Traditional Chinese interface translation of Questionable and GatheringPathRenderer. Skipped.
  - Version bumps in `Directory.Build.targets` (to 13.68.129.8) and `RepoUrl` changes: skipped.
- Local commits on `api13`: this record, `AGENTS.md`, and the Traditional Chinese interface (see Changes).

## Changes

- Traditional Chinese (Taiwan) interface through the catalog route: `Questionable/Loc.cs` (from `scripts/zh_tw/template/Loc.cs` in the home repo), `Questionable/Localization/zh-TW.json` embedded in `Questionable/Questionable.csproj`, `Loc.Init`/`Loc.Dispose` in `Questionable/QuestionablePlugin.cs`. The catalog applies only while Dalamud's language is `tw`; any other language keeps the English text. Translated: P0 and P1 rows of `docs/zh-TW-inventory.tsv` (window titles, the config tabs including Advanced, the quest, journal, priority and selection windows, chat messages and errors, `/qst` help, notification texts, the context menu entries); P2 rows (debug readouts in the quest window, quest simulation, validator descriptions) stay English. Game terms come from the Taiwan sheets. Hardcoded: the manifest `Punchline` and `Description` in `Questionable/Questionable.json`. The quest path JSON, its schema values, command arguments, IPC names, clipboard formats and seasonal event names stay English; so do strings in the other projects of the solution (GatheringPathRenderer, QuestPathGenerator, Questionable.Model, including `LastChecked`'s "by" text) and in the `LLib` and `vendor/NotificationMasterAPI` submodules. The "not enough gil" priority-quest reason now formats its cost with `ToString("N0", CultureInfo.InvariantCulture)` inside `Loc.F` instead of `string.Create(CultureInfo.InvariantCulture, ...)`, same output.

The base was checked for the usual Taiwan failure patterns, and none fails:

- No `switch` over `ClientLanguage`. `Questionable/Data/TerritoryData.cs` compares with `ClientLanguage.English` only to recapitalize English names and passes other languages through.
- No sheet read pinned to English. Dialogue and prompt text come from the current client's sheets: `QuestDialogueText` by key, and `Addon` and `LogMessage` rows by ID turned into regexes through `LLib/DataManagerExtensions.cs`. Quest path JSON carries only keys and row IDs.
- Every row read in a constructor exists in the Taiwan data with text: `Addon` 196, 3406, 102686, 102434, 2090 and `LogMessage` 5574, 1318, 1314, 7728, 709, 579 (for example `LogMessage` 1318 reads 劇情被中斷。).
- Signatures: `python scripts/sigscan.py Questionable` in the home repo found 1 pattern, the mandatory camera hook in `Questionable/Functions/CameraFunctions.cs:37`, with 1 match. All 1,693 `MemberFunction` and `StaticAddress` signatures in the Taiwan `FFXIVClientStructs.dll` also match the Taiwan executable.
- Traditional Chinese gap round (2026-12-01): the seasonal event names in `Questionable/Windows/QuestComponents/EventInfoComponent.cs` go through `Loc.T` where they are drawn (Blunderville, All Saints' Wake and The Rising take the Taiwan names in the item names 金碟巨豆中心勝者王冠, 管弦樂琴樂譜：守護天節 and 新生祭宣傳海報), and the journal's default disable reason `<no reason specified>` (`QuestJournalComponent.cs`) is wrapped. The catalog has 417 entries.
- Traditional Chinese kept-English decisions (2026-12-01): replaced the kept English `Action Manager`, `ARR`, `Auto Active Time Maneuver`, `Pre-Loop`, `Loop` and `Post-Loop` inside translated labels in `Questionable/Localization/zh-TW.json` with `技能管理器`, `新生艾奧傑亞`, `自動完成 QTE`, `迴圈前`, `迴圈` and `迴圈後`.
- Translate the job and expansion names that came from `EClassJob.ToFriendlyString` (LLib, an upstream submodule, left unedited) and `EExpansionVersion.ToFriendlyString`: `Questionable/EnumNames.cs` maps each value to a `Loc.T` literal, job names from the Taiwan `ClassJob` sheet (`White Mage` 白魔道士) and expansion names as the user rendered them (`A Realm Reborn` 新生艾奧傑亞 … `Dawntrail` 黃金遺產). Used in the General tab's preferred combat, crafting and gathering job combos (built when the tab is created, like their existing first entry), the Duties and Single Player Duties expansion and job headers, and the Gathering journal's expansion rows. A header or tree node whose text is its ImGui ID keeps the English text as its ID through `EnumNames.Label`; outside `tw` every text and ID is exactly upstream. Config keys (`expansion.ToString()`, `classJob.ToString()`) stay English.
- Translation breakage fix (2026-12-01, item 6): `Questionable/Windows/JournalComponents/QuestJournalComponent.cs` keeps the sentinel `defaultReason` as English `"<no reason specified>"` instead of `Loc.T(...)`, so comments are compared against the English default and a comment starting with `<未指定原因>` is not hidden under `tw`.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. The commands pass it explicitly as `DalamudLibPath`. Initialize submodules first with `git submodule update --init --recursive`.

Build command, run from the repository root:

```bash
dotnet restore Questionable/Questionable.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build Questionable/Questionable.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

The package is `Questionable/dist/Questionable/Questionable-<Version>.zip`: the project sets `OutputPath` to `dist`, and `LLib/RenameZip.targets` renames `latest.zip` on Windows Release builds.

Last verified build: 2026-11-27, commit `34735346f` (the base; the branch adds only docs, so its source is identical):

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 13.68.129.2.
- Package: `Questionable/dist/Questionable/Questionable-13.68.129.2.zip`.
- SHA-256: `22d095e5668c599b2d97adbcb0dc5896cf6d9c19aaabdf88fe0929748e37f6ff`.

## Runtime verification

Confirmed in game: none.

Pending for the gap round: with Dalamud's language `tw`, check that the event list in the Questing window shows 金碟巨豆中心, 守護天節 2025 and 新生祭 2025 while those events run, and that a disabled quest without a comment shows <未指定原因> in the journal; with English, the same places show English.

Pending for kept-English decisions: with Dalamud's language `tw`, check that the Advanced, General, Plugins config tabs and the Priority window show 技能管理器, 新生艾奧傑亞, 自動完成 QTE, and 迴圈前／迴圈／迴圈後; with English, they show the original English.

Pending for job and expansion names: with Dalamud's language `tw`, check the General tab's three preferred job combos, the Duties and Single Player Duties tabs' expansion and job headers (opening one, reloading the plugin: it stays open) and the Gathering journal's expansion rows show Chinese; after switching to English, all show the English names as upstream.

Pending for breakage fix: with Dalamud's language `tw`, check the Quest Journal tooltips for quests with no comment, with `<no reason specified>`, and with custom comments (confirming a comment equal to `<未指定原因>` is still displayed and `<no reason specified>` stays hidden as in English).

Pending in the Taiwan client:

- With Dalamud's language set to `tw`: the main, config (every tab), journal, priority, quest selection and validation windows, `/qst help` and `/qst help-all`, chat errors and the gathering context menu entry show Traditional Chinese; after switching Dalamud to English and reloading the plugin, they show English again.
- Load and reload Questionable, and open its main, config and journal windows.
- Quest automation through dialogues: `SelectString`, `CutSceneSelectString`, `SelectIconString` and `SelectYesno` prompts are read from fixed `AtkValues` indices in `Questionable/Controller/GameUi/InteractionUiController.cs`.
- Combat interruption detection, which reads the action effect structs defined in `Questionable/Controller/InterruptHandler.cs`.
- Camera turning through the hook in `Questionable/Functions/CameraFunctions.cs`.
- Combat through RotationSolverReborn `7.3.8.29` (manual mode on start, off on stop), and through BossMod.
- `/qst` debug commands that abandon a quest and list unlocked chocobo taxi stands.

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `4612876`. The base is its first parent, so no newer upstream revision stays on API 13. Review and cherry-pick later upstream fixes individually, only once their API 13 compatibility is shown. Treat `cycleapple/Questionable` as evidence of what the Taiwan client needs, not as a base: check each of its changes against this branch's own build and the Taiwan game data first.
