using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects;
using Dalamud.Game.Command;
using Dalamud.Plugin.Services;
using ECommons;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using Humanizer;
using Lumina.Excel.Sheets;
using Questionable.Controller.Utils;
using Questionable.Functions;
using Questionable.Model.Questing;
using Questionable.Windows;
using Quest = Questionable.Model.Quest;

namespace Questionable.Controller;

internal sealed class CommandHandler : IDisposable
{
    public static readonly string MessageTag = $"QST v{typeof(QuestionablePlugin).Assembly.GetName().Version!.ToString(4)}";
    public const ushort TagColor = 576;

    private readonly ICommandManager _commandManager;
    private readonly IChatGui _chatGui;
    private readonly QuestController _questController;
    private readonly MovementController _movementController;
    private readonly QuestRegistry _questRegistry;
    private readonly ConfigWindow _configWindow;
    private readonly DebugOverlay _debugOverlay;
    private readonly OneTimeSetupWindow _oneTimeSetupWindow;
    private readonly QuestWindow _questWindow;
    private readonly QuestSelectionWindow _questSelectionWindow;
    private readonly JournalProgressWindow _journalProgressWindow;
    private readonly PriorityWindow _priorityWindow;
    private readonly QuestValidationWindow _questValidationWindow;
    private readonly ITargetManager _targetManager;
    private readonly QuestFunctions _questFunctions;
    private readonly GameFunctions _gameFunctions;
    private readonly IDataManager _dataManager;
    private readonly IClientState _clientState;
    private readonly Configuration _configuration;

    private IReadOnlyList<uint> _previouslyUnlockedUnlockLinks = [];

    public CommandHandler(
        ICommandManager commandManager,
        IChatGui chatGui,
        QuestController questController,
        MovementController movementController,
        QuestRegistry questRegistry,
        ConfigWindow configWindow,
        DebugOverlay debugOverlay,
        OneTimeSetupWindow oneTimeSetupWindow,
        QuestWindow questWindow,
        QuestSelectionWindow questSelectionWindow,
        JournalProgressWindow journalProgressWindow,
        PriorityWindow priorityWindow,
        QuestValidationWindow questValidationWindow,
        ITargetManager targetManager,
        QuestFunctions questFunctions,
        GameFunctions gameFunctions,
        IDataManager dataManager,
        IClientState clientState,
        Configuration configuration)
    {
        _commandManager = commandManager;
        _chatGui = chatGui;
        _questController = questController;
        _movementController = movementController;
        _questRegistry = questRegistry;
        _configWindow = configWindow;
        _debugOverlay = debugOverlay;
        _oneTimeSetupWindow = oneTimeSetupWindow;
        _questWindow = questWindow;
        _questSelectionWindow = questSelectionWindow;
        _journalProgressWindow = journalProgressWindow;
        _priorityWindow = priorityWindow;
        _questValidationWindow = questValidationWindow;
        _targetManager = targetManager;
        _questFunctions = questFunctions;
        _gameFunctions = gameFunctions;
        _dataManager = dataManager;
        _clientState = clientState;
        _configuration = configuration;

        _clientState.Logout += OnLogout;
        _commandManager.AddHandler("/qst", new CommandInfo(ProcessCommand)
        {
            HelpMessage = string.Join($"{Environment.NewLine}\t",
                Loc.T("Opens the Questing window"),
                Loc.T("/qst help - displays simplified commands"),
                Loc.T("/qst help-all - displays all available commands"),
                Loc.T("/qst config - opens the configuration window"),
                Loc.T("/qst start - starts doing quests"),
                Loc.T("/qst stop - stops doing quests")),
        });
#if DEBUG
        _commandManager.AddHandler("/qst@", new CommandInfo(ProcessDebugCommand)
        {
            ShowInHelp = false,
        });
#endif
    }

    private void ProcessCommand(string command, string arguments)
    {
        if (OpenSetupIfNeeded(arguments))
            return;

        string[] parts = arguments.Split(' ');
        switch (parts[0])
        {
            case "h":
            case "help":
                _chatGui.Print(Loc.T("Available commands:"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst - toggles the Questing window"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst help - displays simplified commands"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst help-all - displays all available commands"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst config - opens the configuration window"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst start - starts doing quests"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst stop - stops doing quests"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst reload - reload all quest data"), MessageTag, TagColor);
                break;

            case "ha":
            case "help-all":
                _chatGui.Print(Loc.T("Available commands:"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst - toggles the Questing window"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst help - displays available commands"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst help-all - displays all available commands"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst config - opens the configuration window"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst start - starts doing quests"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst stop - stops doing quests"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst reload - reload all quest data"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst do <questId> - highlights the specified quest in the debug overlay (requires debug overlay to be enabled)"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst do - clears the highlighted quest in the debug overlay (requires debug overlay to be enabled)"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst next <questId> - sets the next quest to do (or clears it if no questId is specified)"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst sim <questId> [sequence] [step] - simulates the specified quest (or clears it if no questId is specified)"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst which - shows all quests starting with your selected target"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst zone - shows all quests starting in the current zone (only includes quests with a known quest path, and currently visible unaccepted quests)"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst journal - toggles the Journal Progress window"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst priority - toggles the Priority window"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst mountid - prints information about your current mount"), MessageTag, TagColor);
                _chatGui.Print(Loc.T("/qst handle-interrupt - makes Questionable handle queued interrupts immediately (useful if you manually start combat)"), MessageTag, TagColor);
                break;

            case "c":
            case "config":
                _configWindow.ToggleOrUncollapse();
                break;

            case "start":
                _questWindow.IsOpenAndUncollapsed = true;
                _questController.Start("Start command");
                break;

            case "stop":
                _movementController.Stop();
                _questController.Stop("Stop command");
                break;

            case "reload":
                _questWindow.Reload();
                break;

            case "do":
                ConfigureDebugOverlay(parts.Skip(1).ToArray());
                break;

            case "next":
                SetNextQuest(parts.Skip(1).ToArray());
                break;

            case "sim":
                SetSimulatedQuest(parts.Skip(1).ToArray());
                break;

            case "which":
                _questSelectionWindow.OpenForTarget(_targetManager.Target);
                break;

            case "z":
            case "zone":
                _questSelectionWindow.OpenForCurrentZone();
                break;

            case "j":
            case "journal":
                _journalProgressWindow.ToggleOrUncollapse();
                break;

            case "p":
            case "priority":
                _priorityWindow.ToggleOrUncollapse();
                break;

            case "mountid":
                PrintMountId();
                break;

            case "handle-interrupt":
                _questController.InterruptQueueWithCombat();
                break;

            case "validation":
                _questValidationWindow.ToggleOrUncollapse();
                break;

            case "d2qwh":
                if (parts.Length < 2)
                    break;
                var highOutp = D2QW(parts.Skip(1).ToArray(), true);
                ImGui.SetClipboardText(highOutp);
                _chatGui.Print(highOutp);
                break;

            case "d2qwl":
                if (parts.Length < 2)
                    break;
                var lowOutp = D2QW(parts.Skip(1).ToArray(), false);
                ImGui.SetClipboardText(lowOutp);
                _chatGui.Print(lowOutp);
                break;

            //case "abandon-quest":
            //    if (parts.Length > 1)
            //        _questController.AbandonQuest(parts[1]);
            //    else
            //        _questController.AbandonQuest();
            //    break;

            case "":
                _questWindow.ToggleOrUncollapse();
                break;

            default:
                _chatGui.PrintError(Loc.F("Unknown subcommand {0}", parts[0]), MessageTag, TagColor);
                break;
        }
    }

    private static string D2QW(string[] parts, bool High=false)
    {
        List<string> outp = [];
        foreach (var part in parts)
        {
            byte d = byte.Parse(part.RemoveOtherChars("0123456789"), CultureInfo.InvariantCulture);
            var qw = new QuestWorkValue(d);
            string value = " {\"" + (High ? "High" : "Low") + "\": " + (High ? qw.High : qw.Low).ToString() + "}";
            if (!outp.Contains(value))
                outp.Add(value);
        }
        return outp.Join(",");
    }

    private void ProcessDebugCommand(string command, string arguments)
    {
        if (OpenSetupIfNeeded(arguments))
            return;

        string[] parts = arguments.Split(' ');
        switch (parts[0])
        {
            case "abandon-duty":
                _gameFunctions.AbandonDuty();
                break;

            case "unlock-links":
                IReadOnlyList<uint> unlockedUnlockLinks = _gameFunctions.GetUnlockLinks();
                if (unlockedUnlockLinks.Count >= 0)
                {
                    _chatGui.Print(Loc.F("Saved {0} unlock links to log.", unlockedUnlockLinks.Count), MessageTag, TagColor);

                    var newUnlockLinks = unlockedUnlockLinks.Except(_previouslyUnlockedUnlockLinks).ToList();
                    if (_previouslyUnlockedUnlockLinks.Count > 0 && newUnlockLinks.Count > 0)
                        _chatGui.Print(Loc.F("New unlock links: {0}", string.Join(", ", newUnlockLinks)), MessageTag, TagColor);
                }
                else
                    _chatGui.PrintError(Loc.T("Could not query unlock links."), MessageTag, TagColor);

                _previouslyUnlockedUnlockLinks = unlockedUnlockLinks;
                break;

            case "taxi":
                unsafe
                {
                    List<string> taxiStands = [];
                    var taxiStandNames = _dataManager.GetExcelSheet<ChocoboTaxiStand>();
                    var uiState = UIState.Instance();
                    for (byte i = 0; i < uiState->UnlockedChocoboTaxiStands.Length * 8; ++i)
                    {
                        if (!(uiState->IsChocoboTaxiStandUnlocked(i)) && taxiStandNames.HasRow(i + 0x120000u))
                        {
                            ChocoboTaxiStand row = taxiStandNames.GetRow(i + 0x120000u);
                            // 0 and 1 are unused
                            if (row.TargetLocations[0].RowId >= 2)
                                taxiStands.Add($"{row.PlaceName} ({i})");
                        }
                    }

                    _chatGui.Print(Loc.T("Locked taxi stands:"), MessageTag, TagColor);
                    foreach (var taxiStand in taxiStands)
                        _chatGui.Print($"- {taxiStand}", MessageTag, TagColor);
                }
                break;

            case "festivals":
                unsafe
                {
                    List<string> activeFestivals = [];
                    for (byte i = 0; i < 4; ++i)
                    {
                        var festival = GameMain.Instance()->ActiveFestivals[i];
                        if (festival.Id == 0)
                            continue;

                        activeFestivals.Add($"{festival.Id}({festival.Phase})");
                    }

                    _chatGui.Print(Loc.F("Active festivals: {0}", string.Join(", ", activeFestivals)), MessageTag, TagColor);
                }
                break;
        }
    }

    private bool OpenSetupIfNeeded(string arguments)
    {
        if (!_configuration.IsPluginSetupComplete())
        {
            if (string.IsNullOrEmpty(arguments))
                _oneTimeSetupWindow.IsOpenAndUncollapsed = true;
            else
                _chatGui.PrintError(Loc.T("Please complete the one-time setup first."), MessageTag, TagColor);
            return true;
        }

        return false;
    }

    private void ConfigureDebugOverlay(string[] arguments)
    {
        if (!_debugOverlay.DrawConditions())
        {
            _chatGui.PrintError(Loc.T("You don't have the debug overlay enabled."), MessageTag, TagColor);
            return;
        }

        if (arguments.Length >= 1 && ElementId.TryFromString(arguments[0], out ElementId? questId) && questId != null)
        {
            if (_questRegistry.TryGetQuest(questId, out Quest? quest))
            {
                _debugOverlay.HighlightedQuest = quest.Id;
                _chatGui.Print(Loc.F("Set highlighted quest to {0} ({1}).", questId, quest.Info.Name), MessageTag, TagColor);
            }
            else
                _chatGui.PrintError(Loc.F("Unknown quest {0}.", questId), MessageTag, TagColor);
        }
        else
        {
            _debugOverlay.HighlightedQuest = null;
            _chatGui.Print(Loc.T("Cleared highlighted quest."), MessageTag, TagColor);
        }
    }

    private void SetNextQuest(string[] arguments)
    {
        if (arguments.Length >= 1 && ElementId.TryFromString(arguments[0], out ElementId? questId) && questId != null)
        {
            if (_questFunctions.IsQuestLocked(questId))
                _chatGui.PrintError(Loc.F("Quest {0} is locked.", questId), MessageTag, TagColor);
            else if (_questRegistry.TryGetQuest(questId, out Quest? quest))
            {
                _questController.SetNextQuest(quest);
                _chatGui.Print(Loc.F("Set next quest to {0} ({1}).", questId, quest.Info.Name), MessageTag, TagColor);
            }
            else
            {
                _chatGui.PrintError(Loc.F("Unknown quest {0}.", questId), MessageTag, TagColor);
            }
        }
        else
        {
            _questController.SetNextQuest(null);
            _chatGui.Print(Loc.T("Cleared next quest."), MessageTag, TagColor);
        }
    }

    private void SetSimulatedQuest(string[] arguments)
    {
        if (arguments.Length >= 1 && ElementId.TryFromString(arguments[0], out ElementId? questId) && questId != null)
        {
            if (_questRegistry.TryGetQuest(questId, out Quest? quest))
            {
                byte sequenceId = 0;
                int stepId = 0;
                if (arguments.Length >= 2 && byte.TryParse(arguments[1], out byte parsedSequence))
                {
                    QuestSequence? sequence = quest.FindSequence(parsedSequence);
                    if (sequence != null)
                    {
                        sequenceId = sequence.Sequence;
                        if (arguments.Length >= 3 && int.TryParse(arguments[2], out int parsedStep))
                        {
                            QuestStep? step = sequence.FindStep(parsedStep);
                            if (step != null)
                                stepId = parsedStep;
                        }
                    }
                }

                _questController.SimulateQuest(quest, sequenceId, stepId);
                _chatGui.Print(Loc.F("Simulating quest {0} ({1}).", questId, quest.Info.Name), MessageTag, TagColor);
            }
            else
                _chatGui.PrintError(Loc.F("Unknown quest {0}.", questId), MessageTag, TagColor);
        }
        else
        {
            _questController.StopSimulate();
            _chatGui.Print(Loc.T("Cleared simulated quest."), MessageTag, TagColor);
        }
    }

    private void PrintMountId()
    {
        ushort? mountId = _gameFunctions.GetMountId();
        if (mountId != null)
        {
            var row = _dataManager.GetExcelSheet<Mount>().GetRowOrDefault(mountId.Value);
            _chatGui.Print(
                Loc.F("Mount ID: {0}, Name: {1}, Obtainable: {2}", mountId, row?.Singular, (row?.Order == -1 ? Loc.T("No") : Loc.T("Yes"))),
                MessageTag, TagColor);
        }
        else
            _chatGui.Print(Loc.T("You are not mounted."), MessageTag, TagColor);
    }

    private void OnLogout(int type, int code)
    {
        _previouslyUnlockedUnlockLinks = [];
    }

    public void Dispose()
    {
#if DEBUG
        _commandManager.RemoveHandler("/qst@");
#endif
        _commandManager.RemoveHandler("/qst");
        _clientState.Logout -= OnLogout;
    }
}
