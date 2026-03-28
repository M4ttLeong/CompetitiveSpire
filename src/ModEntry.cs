using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Logging;

namespace CompetitiveSpire;

/// <summary>
/// Entry point for the Competitive Spire mod.
/// The [ModInitializer] attribute tells STS2's mod loader which method to call on startup.
/// </summary> 

[ModInitializer("Init")]
public static class ModEntry
{
    private static Harmony? _harmony;

    
    public static void Init()
    {
        Log.Info("[CompetitiveSpire] Initializing...");

        _harmony = new Harmony("com.mattl.competitivespire");
        _harmony.PatchAll();

        Log.Info("[CompetitiveSpire] Loaded successfully! Ready to climb competitively.");
    }
}
