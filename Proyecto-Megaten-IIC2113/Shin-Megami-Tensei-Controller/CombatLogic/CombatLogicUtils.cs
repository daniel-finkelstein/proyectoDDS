using System;
using System.Collections.Generic;
using Shin_Megami_Tensei_Models;

namespace Shin_Megami_Tensei;

public static partial class CombatLogic
{
    private static (Team attackingTeam, Team defendingTeam, string attackerTag, string defenderTag, string attackingSamuraiName, string defendingSamuraiName)
    ResolveSidesAndTags(int player, Team team1, Team team2)
    {
        var attackingTeam = (player == 1) ? team1 : team2;
        var defendingTeam = (player == 1) ? team2 : team1;
        var attackerTag = (player == 1) ? "J1" : "J2";
        var defenderTag = (player == 1) ? "J2" : "J1";
        return (attackingTeam, defendingTeam, attackerTag, defenderTag, GetSamuraiName(attackingTeam), GetSamuraiName(defendingTeam));
    }

    private static List<Unit> GetOrderForPlayer(BoardSetup board, int playerNumber) =>
        (playerNumber == 1) ? board.Player1RoundOrder() : board.Player2RoundOrder();

    private static Unit? NextAliveFromCursor(List<Unit> order, int cursor)
    {
        for (int i = 0; i < order.Count; i++)
        {
            int index = (cursor + i) % order.Count;
            if (order[index].Stats.HealthPoints > 0) return order[index];
        }
        return null;
    }

    private static int AdvanceCursor(List<Unit> order, int cursor)
        => (order.Count == 0) ? 0 : (cursor + 1) % order.Count;

    private static Unit? NextAlive(List<Unit> order, int startIndex)
    {
        for (int i = startIndex; i < order.Count; i++)
            if (order[i].Stats.HealthPoints > 0) return order[i];
        return null;
    }

    private static string GetSamuraiName(Team team)
    {
        for (int i = 0; i < team.TeamUnits.Count; i++)
        {
            var u = team.TeamUnits[i];
            if (u == null) continue;
            if (string.Equals(u.Type, "Samurai", StringComparison.OrdinalIgnoreCase))
                return u.Name;
        }
        for (int i = 0; i < team.TeamUnits.Count; i++)
        {
            var u = team.TeamUnits[i];
            if (u != null) return u.Name;
        }
        return "Jugador";
    }

    private static Unit?[] GetTeamSlots(Team team)
    {
        var slots = new Unit?[4];
        for (int i = 0; i < 4; i++)
            slots[i] = i < team.TeamUnits.Count ? team.TeamUnits[i] : null;
        return slots;
    }

    private static void DefeatTeam(Team team)
    {
        for (int i = 0; i < team.TeamUnits.Count; i++)
        {
            var u = team.TeamUnits[i];
            if (u != null)
                u.Stats.HealthPoints = 0;
        }
    }

    private static int AliveOnBoard(Team team)
    {
        int c = 0;
        for (int i = 0; i < 4; i++)
        {
            var u = (i < team.TeamUnits.Count) ? team.TeamUnits[i] : null;
            if (u != null && u.Stats.HealthPoints > 0) c++;
        }
        return c;
    }
    
    

    private static void ResetTeamToMax(Team team)
    {
        for (int i = 0; i < team.TeamUnits.Count; i++)
        {
            var teamMemberUnit = team.TeamUnits[i];
            if (teamMemberUnit == null) continue;
            teamMemberUnit.Stats.HealthPoints = teamMemberUnit.Stats.MaximumHealthPoints;
            teamMemberUnit.Stats.ManaPoints   = teamMemberUnit.Stats.MaximumManaPoints;
        }
    }

    private static Team CloneTeam(Team team)
    {
        var list = new List<Unit>(team.TeamUnits.Count);
        for (int i = 0; i < team.TeamUnits.Count; i++)
        {
            var clonedUnit = team.TeamUnits[i];
            list.Add(clonedUnit is null ? null : UnitFactory.Clone(clonedUnit));
        }
        return new Team { TeamUnits = list };
    }
    
    private static bool CheckIsSamurai(Unit attackingUnit)
    {
        return string.Equals(attackingUnit.Type, "Samurai", StringComparison.OrdinalIgnoreCase);
    }
}
