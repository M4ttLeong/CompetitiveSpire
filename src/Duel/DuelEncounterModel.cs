using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Rooms;
using CompetitiveSpire.Tournament;

namespace CompetitiveSpire.Duel;

public class DuelEncounterModel: EncounterModel
{
    private readonly List<Player> _players;
    public override RoomType RoomType => RoomType.Monster;
    public override IEnumerable<MonsterModel> AllPossibleMonsters => new List<MonsterModel>();

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        List<(MonsterModel, string?)> monsList = new List<(MonsterModel, string?)>();
        foreach(Player p in _players){
            DuelDummyMonster monster = new DuelDummyMonster(TournamentManager.Instance.GetScaledHp(p.NetId));
            monsList.Add((monster, null));
        }

        return monsList;
    }

    public DuelEncounterModel() 
    { 
        _players = new List<Player>();
    }

    public DuelEncounterModel(IEnumerable<Player> PlayerList)
    {
        _players = PlayerList.ToList();
    }
}