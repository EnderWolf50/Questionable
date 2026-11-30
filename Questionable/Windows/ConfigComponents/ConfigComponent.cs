using System.Collections.Generic;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.Text;
using Dalamud.Interface;
using Dalamud.Interface.Colors;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Plugin;

namespace Questionable.Windows.ConfigComponents;

internal abstract class ConfigComponent
{
    protected const string DutyClipboardSeparator = ";";
    protected const string DutyWhitelistPrefix = "+";
    protected const string DutyBlacklistPrefix = "-";

    protected readonly string[] SupportedCfcOptions =
    [
        Loc.F("{0} Enabled (Default)", SeIconChar.Circle.ToIconChar()),
        Loc.F("{0} Enabled", SeIconChar.Circle.ToIconChar()),
        Loc.F("{0} Disabled", SeIconChar.Cross.ToIconChar())
    ];

    protected readonly string[] UnsupportedCfcOptions =
    [
        Loc.F("{0} Disabled (Default)", SeIconChar.Cross.ToIconChar()),
        Loc.F("{0} Enabled", SeIconChar.Circle.ToIconChar()),
        Loc.F("{0} Disabled", SeIconChar.Cross.ToIconChar())
    ];

    private readonly IDalamudPluginInterface _pluginInterface;

    protected ConfigComponent(IDalamudPluginInterface pluginInterface, Configuration configuration)
    {
        _pluginInterface = pluginInterface;
        Configuration = configuration;
    }

    protected Configuration Configuration { get; }

    public abstract void DrawTab();

    protected void Save() => _pluginInterface.SavePluginConfig(Configuration);

    protected static string FormatLevel(int level, bool includePrefix = true)
    {
        if (level == 0)
            return string.Empty;

        return $"{(includePrefix ? SeIconChar.LevelEn.ToIconString() : string.Empty)}{FormatLevel(level / 10, false)}{(SeIconChar.Number0 + level % 10).ToIconChar()}";
    }

    protected static void DrawNotes(bool enabledByDefault, IEnumerable<string> notes)
    {
        using var color = new ImRaii.Color();
        color.Push(ImGuiCol.TextDisabled, !enabledByDefault ? ImGuiColors.DalamudYellow : ImGuiColors.ParsedBlue);

        ImGui.SameLine();
        using (ImRaii.PushFont(UiBuilder.IconFont))
        {
            if (!enabledByDefault)
                ImGui.TextDisabled(FontAwesomeIcon.ExclamationTriangle.ToIconString());
            else
                ImGui.TextDisabled(FontAwesomeIcon.InfoCircle.ToIconString());
        }

        if (!ImGui.IsItemHovered())
            return;

        using var _ = ImRaii.Tooltip();

        ImGui.TextColored(ImGuiColors.DalamudYellow,
            Loc.T("While testing, the following issues have been found:"));
        foreach (string note in notes)
            ImGui.BulletText(note);
    }
}
