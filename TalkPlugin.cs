using System;
using System.Collections.Generic;
using BattleheartMods;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;

/// <summary>Whoever you talk to first says something about what you wear, if it is worth a word.</summary>
[BepInPlugin(Guid, "BHL Small Talk", "0.1.0")]
[BepInDependency(Library.Guid)]
public class TalkPlugin : BaseUnityPlugin
{
    private const string Guid = "de.mrkoby07.bhl.smalltalk";

    private static ConfigEntry<bool> on, always;
    private static readonly HashSet<string> Told = new HashSet<string>();
    private static UnityEngine.Object database;

    private void Awake()
    {
        on = Config.Bind("Talk", "Remarks about clothes", true, "People say what they think of your clothes.");
        always = Config.Bind("Talk", "Every time", false, "They say it whenever you talk to them. Off: only once for each of your clothes, until you quit the game.");
        Library.AddRemark(Guid, person => on.Value ? Remark(person, Worn()) : null);
    }

    /// <summary>What a person says about a piece of clothing, or null.</summary>
    public static string Remark(string person, string clothes)
    {
        string group, line, same;
        if (clothes == null) return null;
        if (Lines.Same.TryGetValue(clothes, out same)) clothes = same;
        Dictionary<string, string> lines;
        if (!Lines.All.TryGetValue(clothes, out lines)) return null;
        Lines.Groups.TryGetValue(person, out group);
        if (!lines.TryGetValue(person, out line) && (group == null || !lines.TryGetValue(group, out line))) return null;
        // Several people share a name such as "guard", and would all say the same.
        return Told.Add(line) || always.Value ? line : null;
    }

    private static string Worn()
    {
        if (!database) database = FindObjectOfType(AccessTools.TypeByName("Database"));
        var fields = Traverse.Create(database);
        var number = fields.Field("playerArmor").GetValue<int>();
        return number < 0 ? null : Traverse.Create(((Array)fields.Field("items").GetValue()).GetValue(number)).Field("itemName").GetValue<string>();
    }
}
