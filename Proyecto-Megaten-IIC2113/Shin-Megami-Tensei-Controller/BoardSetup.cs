using System;
using System.Collections.Generic;
using Shin_Megami_Tensei_Models;

namespace Shin_Megami_Tensei;

public class BoardSetup
{
    private readonly List<Unit> team1UnitList;
    private readonly List<Unit> team2UnitList;

    public BoardSetup(Team player1Team, Team player2Team)
    {
        team1UnitList = player1Team.TeamUnits;
        team2UnitList = player2Team.TeamUnits;
    }

    public bool BattleOver() => CountAlive(team1UnitList) == 0 || CountAlive(team2UnitList) == 0;

    private static bool IsAlive(Unit? unit) => unit != null && unit.Stats.HealthPoints > 0;

    public int Player1FullTurns() => CountAlive(team1UnitList);
    public int Player2FullTurns() => CountAlive(team2UnitList);

    private int CountAlive(List<Unit> team)
    {
        int c = 0;
        for (int i = 0; i < 4 && i < team.Count; i++)
            if (IsAlive(team[i])) c++;
        return c;
    }

    public List<Unit> Player1RoundOrder() => BuildRoundOrder(team1UnitList);
    public List<Unit> Player2RoundOrder() => BuildRoundOrder(team2UnitList);

    private List<Unit> BuildRoundOrder(List<Unit> team)
    {
        var aliveUnits = CopyAliveUnits(team);
        SortBySpeedThenLeft(aliveUnits, team);
        return aliveUnits;
    }

    private List<Unit> CopyAliveUnits(List<Unit> team)
    {
        var result = new List<Unit>(4);
        for (int i = 0; i < 4 && i < team.Count; i++)
            if (IsAlive(team[i])) result.Add(team[i]);
        return result;
    }

    private void SortBySpeedThenLeft(List<Unit> aliveUnits, List<Unit> originalTeamOrder)
        => aliveUnits.Sort((a, b) => CompareBySpeedThenLeft(a, b, originalTeamOrder));

    private int CompareBySpeedThenLeft(Unit a, Unit b, List<Unit> originalTeamOrder)
    {
        int spdA = a.Stats.AttackOrder;
        int spdB = b.Stats.AttackOrder;
        if (spdA != spdB) return spdB - spdA;

        int idxA = IndexInTeam(originalTeamOrder, a);
        int idxB = IndexInTeam(originalTeamOrder, b);
        return idxA - idxB;
    }

    private int IndexInTeam(List<Unit> team, Unit unit)
    {
        for (int i = 0; i < 4 && i < team.Count; i++)
            if (ReferenceEquals(team[i], unit)) return i;
        return int.MaxValue;
    }

    public Unit? FirstAliveFromPlayer1()
    {
        for (int i = 0; i < 4 && i < team1UnitList.Count; i++)
            if (IsAlive(team1UnitList[i])) return team1UnitList[i];
        return null;
    }

    public Unit? FirstAliveFromPlayer2()
    {
        for (int i = 0; i < 4 && i < team2UnitList.Count; i++)
            if (IsAlive(team2UnitList[i])) return team2UnitList[i];
        return null;
    }
}
