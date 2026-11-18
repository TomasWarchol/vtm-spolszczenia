using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using BepInEx.Logging;
using HarmonyLib;
using DrawDistance.Localization;
using Il2CppList = Il2CppSystem.Collections.Generic.List<DrawDistance.Localization.LanguageData>;

// Reckoning of New York - Polish localization.
//
// Why a plugin instead of patched assets: the game does NOT load the Polish language slot
// we wrote into the lifetime bundle (verified at runtime - I2's live source carries only
// English/French and every term has just 2 translation slots). So instead of fighting the
// asset pipeline, the plugin ships the Polish strings itself and substitutes them at the
// single point every visible string passes through: I2's term lookup.
//
// Design notes:
//  - I2's own current language is left untouched (English). Forcing it to a language its
//    runtime source doesn't know corrupts language indices (categories collapse to "Video")
//    and destabilises the game. We only swap the returned strings.
//  - Polish is offered as a real third option in the language picker.
[BepInPlugin("reckoning.pl.fix", "Reckoning PL", "1.0.0")]
public class ReckoningPlFix : BasePlugin
{
    internal static ManualLogSource L;

    public override void Load()
    {
        L = Log;
        L.LogInfo("[ReckoningPL] Loading...");
        try
        {
            PlDictionary.Load(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location));
            var h = new Harmony("reckoning.pl.fix");
            h.PatchAll(typeof(LanguageListPatches));
            h.PatchAll(typeof(TranslationPatch));
            L.LogInfo("[ReckoningPL] Ready.");
        }
        catch (Exception e) { L.LogError("[ReckoningPL] Load failed: " + e); }
    }
}

static class State
{
    internal static bool PlChosen = false;
    internal const string PlName = "Polski";
    internal const string PlCode = "pl";
}

static class PlDictionary
{
    static readonly Dictionary<string, string> Map = new Dictionary<string, string>(StringComparer.Ordinal);
    internal static int Count => Map.Count;

    internal static void Load(string dir)
    {
        var path = Path.Combine(dir ?? ".", "reckoning_pl.txt");
        if (!File.Exists(path)) { ReckoningPlFix.L.LogError($"[ReckoningPL] Missing translation file: {path}"); return; }
        foreach (var line in File.ReadAllLines(path, System.Text.Encoding.UTF8))
        {
            if (line.Length == 0) continue;
            var tab = line.IndexOf('\t');
            if (tab <= 0) continue;
            var key = line.Substring(0, tab);
            var val = line.Substring(tab + 1).Replace("\\n", "\n");
            if (val.Length > 0) Map[key] = val;
        }
        ReckoningPlFix.L.LogInfo($"[ReckoningPL] Loaded {Map.Count} Polish entries.");
    }

    internal static bool TryGet(string key, out string value) => Map.TryGetValue(key, out value);
}

static class LanguageListPatches
{
    // Offer Polish as a real third language in the picker.
    static void EnsurePl(Il2CppList list)
    {
        if (list == null) return;
        for (int i = 0; i < list.Count; i++)
            if (list[i] != null && list[i].Language == Language.pl) return;
        list.Add(new LanguageData { Language = Language.pl, Name = State.PlName, Code = State.PlCode });
    }

    [HarmonyPatch(typeof(LocalizationSystem), nameof(LocalizationSystem.GetLanguagesData))]
    [HarmonyPostfix]
    static void LS_GetLanguagesData(Il2CppList __result) => EnsurePl(__result);

    [HarmonyPatch(typeof(I2LocalizationDatabase), nameof(I2LocalizationDatabase.GetLanguagesData))]
    [HarmonyPostfix]
    static void DB_GetLanguagesData(Il2CppList __result) => EnsurePl(__result);

    // The game reliably reports the chosen language here, including pl.
    [HarmonyPatch(typeof(LocalizationSystem), nameof(LocalizationSystem.SetLanguageAndNotify))]
    [HarmonyPostfix]
    static void LS_SetLanguageAndNotify(Language language)
    {
        var wasPl = State.PlChosen;
        State.PlChosen = (language == Language.pl);
        if (wasPl != State.PlChosen)
            ReckoningPlFix.L.LogInfo($"[ReckoningPL] language={language} -> Polish {(State.PlChosen ? "ON" : "OFF")}");

        // Re-run I2's localization so already-built UI picks up the swap immediately.
        try { I2.Loc.LocalizationManager.LocalizeAll(true); }
        catch (Exception e) { ReckoningPlFix.L.LogWarning("[ReckoningPL] LocalizeAll failed: " + e.Message); }
    }
}

// Every visible string resolves through I2's term lookup - swap it there.
static class TranslationPatch
{
    static int _logged = 0;

    static IEnumerable<MethodBase> TargetMethods()
    {
        var found = new List<MethodBase>();
        foreach (var m in typeof(I2.Loc.LocalizationManager).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
        {
            if (m.Name != "GetTermTranslation" && m.Name != "GetTranslation") continue;
            if (m.ReturnType != typeof(string)) continue;
            var ps = m.GetParameters();
            if (ps.Length >= 1 && ps[0].ParameterType == typeof(string))
            {
                found.Add(m);
                ReckoningPlFix.L?.LogInfo($"[ReckoningPL] hooking I2.{m.Name}({ps.Length})");
            }
        }
        return found;
    }

    static void Postfix([HarmonyArgument(0)] string term, ref string __result)
    {
        if (!State.PlChosen || string.IsNullOrEmpty(term)) return;
        if (PlDictionary.TryGet(term, out var pl))
        {
            if (_logged < 5) { ReckoningPlFix.L.LogInfo($"[ReckoningPL] '{term}' -> PL"); _logged++; }
            __result = pl;
        }
    }
}
