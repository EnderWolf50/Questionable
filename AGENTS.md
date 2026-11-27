# Questionable Taiwan API 13 branch

`api13` keeps PunishXIV/Questionable at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- `cycleapple/Questionable` (`api13-tw`) builds against an older Taiwan Dalamud than this branch does. Its ClientStructs workarounds (dropping `GameMain.ExecuteCommand` and `UIState.UnlockedChocoboTaxiStands`, `BaseId` to `DataId`) are not needed here, because this base compiles and every ClientStructs signature resolves on the Taiwan executable. Check a reference change against this branch's own build before porting it.
- `RotationSolverRebornModule.StateCommandType` must match the RotationSolverReborn that runs beside it. The Taiwan API 13 RotationSolverReborn is tag `7.3.8.29` (`Off, Auto, TargetOnly, Manual`), which matches upstream. Do not port the reference's renumbering, which targets RotationSolverReborn `7.3.5.0`.
- The Release package lands in `Questionable/dist/Questionable/Questionable-<Version>.zip`, not `bin/Release/.../latest.zip`: the project sets `OutputPath` to `dist`, and `LLib/RenameZip.targets` renames `latest.zip` on Windows.
