using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Entities.Players;
using CompetitiveSpire.Tournament;
using CompetitiveSpire.Duel;
using System.Collections.Generic;


namespace CompetitiveSpire.Patches;

[HarmonyPatch(typeof(RunManager), nameof(RunManager.SetUpNewSinglePlayer))]
public static class RunStartPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        Log.Info("[CompetitiveSpire] Run started — competitive hooks active!");
    }
}

[HarmonyPatch(typeof(CombatManager), nameof(CombatManager.EndCombatInternal))]
public static class StartDuelPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        var state = RunManager.Instance.DebugOnlyGetState();
        if(state?.CurrentRoom?.RoomType == RoomType.Boss){

            IReadOnlyList<Player> players = state.Players;
            TournamentManager.Instance.SnapshotPlayerHp(players);

            DuelEncounterModel duelEncMod = new DuelEncounterModel(players);
            CombatRoom duelRoom = new CombatRoom(duelEncMod, state);
            TaskHelper.RunSafely(RunManager.Instance.EnterRoom(duelRoom));
        } else {
            Log.Info("[CompetitiveSpire] We finished a regular combat.");
        }
    }
}