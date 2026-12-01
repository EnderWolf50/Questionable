using LLib.GameData;
using Questionable.Model;

namespace Questionable;

// Display text for the job and expansion names drawn in the interface. Outside tw each is exactly
// ToFriendlyString(), so the English interface is unchanged; config keys built from the values stay English.
internal static class EnumNames
{
    public static string Of(EClassJob classJob) => classJob switch
    {
        EClassJob.Gladiator => Loc.T("Gladiator"),
        EClassJob.Pugilist => Loc.T("Pugilist"),
        EClassJob.Marauder => Loc.T("Marauder"),
        EClassJob.Lancer => Loc.T("Lancer"),
        EClassJob.Archer => Loc.T("Archer"),
        EClassJob.Conjurer => Loc.T("Conjurer"),
        EClassJob.Thaumaturge => Loc.T("Thaumaturge"),
        EClassJob.Carpenter => Loc.T("Carpenter"),
        EClassJob.Blacksmith => Loc.T("Blacksmith"),
        EClassJob.Armorer => Loc.T("Armorer"),
        EClassJob.Goldsmith => Loc.T("Goldsmith"),
        EClassJob.Leatherworker => Loc.T("Leatherworker"),
        EClassJob.Weaver => Loc.T("Weaver"),
        EClassJob.Alchemist => Loc.T("Alchemist"),
        EClassJob.Culinarian => Loc.T("Culinarian"),
        EClassJob.Miner => Loc.T("Miner"),
        EClassJob.Botanist => Loc.T("Botanist"),
        EClassJob.Fisher => Loc.T("Fisher"),
        EClassJob.Paladin => Loc.T("Paladin"),
        EClassJob.Monk => Loc.T("Monk"),
        EClassJob.Warrior => Loc.T("Warrior"),
        EClassJob.Dragoon => Loc.T("Dragoon"),
        EClassJob.Bard => Loc.T("Bard"),
        EClassJob.WhiteMage => Loc.T("White Mage"),
        EClassJob.BlackMage => Loc.T("Black Mage"),
        EClassJob.Arcanist => Loc.T("Arcanist"),
        EClassJob.Summoner => Loc.T("Summoner"),
        EClassJob.Scholar => Loc.T("Scholar"),
        EClassJob.Rogue => Loc.T("Rogue"),
        EClassJob.Ninja => Loc.T("Ninja"),
        EClassJob.Machinist => Loc.T("Machinist"),
        EClassJob.DarkKnight => Loc.T("Dark Knight"),
        EClassJob.Astrologian => Loc.T("Astrologian"),
        EClassJob.Samurai => Loc.T("Samurai"),
        EClassJob.RedMage => Loc.T("Red Mage"),
        EClassJob.BlueMage => Loc.T("Blue Mage"),
        EClassJob.Gunbreaker => Loc.T("Gunbreaker"),
        EClassJob.Dancer => Loc.T("Dancer"),
        EClassJob.Reaper => Loc.T("Reaper"),
        EClassJob.Sage => Loc.T("Sage"),
        EClassJob.Viper => Loc.T("Viper"),
        EClassJob.Pictomancer => Loc.T("Pictomancer"),
        _ => classJob.ToFriendlyString(),
    };

    public static string Of(EExpansionVersion expansionVersion) => expansionVersion switch
    {
        EExpansionVersion.ARealmReborn => Loc.T("A Realm Reborn"),
        EExpansionVersion.Heavensward => Loc.T("Heavensward"),
        EExpansionVersion.Stormblood => Loc.T("Stormblood"),
        EExpansionVersion.Shadowbringers => Loc.T("Shadowbringers"),
        EExpansionVersion.Endwalker => Loc.T("Endwalker"),
        EExpansionVersion.Dawntrail => Loc.T("Dawntrail"),
        _ => expansionVersion.ToFriendlyString(),
    };

    // For a header or tree node whose text is also its ImGui ID: the English stays exactly as it was,
    // and the translation keeps the English text as its ID.
    public static string Label(string english, string text) =>
        text == english ? english : text + "###" + english;
}
