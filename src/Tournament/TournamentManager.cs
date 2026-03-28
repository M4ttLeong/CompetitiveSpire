using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;

namespace CompetitiveSpire.Tournament;

public class TournamentManager
{
    public static TournamentManager Instance { get; } = new TournamentManager();

    // Points per player, keyed by their NetId
    private readonly Dictionary<ulong, int> _points = new Dictionary<ulong, int>();

    // HP snapshot taken right after boss dies, before duels
    private readonly Dictionary<ulong, int> _preDuelHp = new Dictionary<ulong, int>();

    public const float HpMultiplier = 1.5f;

    private TournamentManager() { }

    public void Reset()
    {
        _points.Clear();
        _preDuelHp.Clear();
        Log.Info("[CompetitiveSpire] Tournament reset.");
    }

    public void SnapshotPlayerHp(IEnumerable<Player> players)
    {
        _preDuelHp.Clear();
        foreach (Player player in players)
        {
            int scaledHp = (int)(player.Creature.CurrentHp * HpMultiplier);
            _preDuelHp[player.NetId] = scaledHp;
            Log.Info($"[CompetitiveSpire] Snapshotted {player.Creature.Name} HP: {player.Creature.CurrentHp} -> scaled: {scaledHp}");
        }
    }

    public int GetScaledHp(ulong playerId)
    {
        return _preDuelHp.TryGetValue(playerId, out int hp) ? hp : 100;
    }

    public void AwardPoint(ulong playerId)
    {
        if (!_points.ContainsKey(playerId))
            _points[playerId] = 0;

        _points[playerId]++;
        Log.Info($"[CompetitiveSpire] Player {playerId} now has {_points[playerId]} point(s).");
    }

    public int GetPoints(ulong playerId)
    {
        return _points.TryGetValue(playerId, out int points) ? points : 0;
    }

    public void LogStandings(IEnumerable<Player> players)
    {
        Log.Info("[CompetitiveSpire] === STANDINGS ===");
        foreach (Player player in players)
        {
            Log.Info($"[CompetitiveSpire] {player.Creature.Name}: {GetPoints(player.NetId)} point(s)");
        }
        Log.Info("[CompetitiveSpire] =================");
    }
}