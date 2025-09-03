using System;
using System.Collections.Generic;
using Shin_Megami_Tensei_Models;
using Shin_Megami_Tensei_View;

namespace Shin_Megami_Tensei;

public static partial class CombatLogic
{
    
    private readonly record struct RoundContext(
        View View,
        BoardSetup Board,
        Team player1Team,
        Team player2Team,
        List<Unit> Order,
        string AttackingSamuraiName,
        string AttackerTag,
        Team atackingTeam,
        Team defendingTeam);
    private static void PlayRound(View view, BoardSetup board, int player, Team player1Team, Team player2Team)
    {
        var (attackingTeam, defendingTeam, attackerTag, _, attackingSamuraiName, _) =
            ResolveSidesAndTags(player, player1Team, player2Team);

        ShowRoundStart(view, player1Team, player2Team, attackingSamuraiName, attackerTag);

        var turnUnitOrder = GetOrderForPlayer(board, player);
        if (CheckNoTurns(view, turnUnitOrder)) return;
        
        var round = new RoundContext(view, board, player1Team, player2Team, turnUnitOrder,
            attackingSamuraiName, attackerTag, attackingTeam, defendingTeam);
        RunRound(in round);

    }

    private static void ShowRoundStart(View view, Team player1Team, Team player2Team, string attackingSamuraiName, string attackerTag)
    {
        PrintRoundHeader(view, attackingSamuraiName, attackerTag);
        PrintBoards(view, player1Team, player2Team);
    }

    private static bool CheckNoTurns(View view, List<Unit> order)
    {
        if (order.Count > 0) return false;
        PrintCounters(view, 0);
        return true;
    }

// AFTER
    private static void RunRound(in RoundContext roundContext)
    {
        var (cursor, fullTurns) = InitRoundState(roundContext.Order);
        ShowRoundStatus(roundContext.View, roundContext.Order, cursor, fullTurns);
        RoundLoop(in roundContext, ref cursor, ref fullTurns);
    }


    private static (int cursor, int fullTurns) InitRoundState(List<Unit> order)
        => (0, order.Count);

    private static void RoundLoop(in RoundContext roundContext, ref int cursor, ref int fullTurns)
    {
        while (CanProceed(roundContext.Board, fullTurns) &&
               ExecuteRoundStep(in roundContext, ref cursor, ref fullTurns))
        { }
    }


    private static bool CanProceed(BoardSetup board, int fullTurns) =>
        fullTurns > 0 && !board.BattleOver();

    private static bool ExecuteRoundStep(in RoundContext roundContext, ref int cursor, ref int fullTurns)
    {
        if (!PlayTurn(in roundContext, cursor)) return false;
        DecreaseTurns(ref fullTurns);
        if (!CanProceed(roundContext.Board, fullTurns)) return false;
        MoveCursor(roundContext.Order, ref cursor);
        ShowInterTurn(roundContext.View, roundContext.player1Team, roundContext.player2Team, roundContext.Order, cursor, fullTurns);
        return true;
    }


    private static void DecreaseTurns(ref int fullTurns) => fullTurns--;

    private static void MoveCursor(List<Unit> order, ref int cursor) =>
        cursor = AdvanceCursor(order, cursor);

    private static void ShowInterStep(
        View view, Team team1, Team team2, List<Unit> order, int cursor, int fullTurns) =>
        ShowInterTurn(view, team1, team2, order, cursor, fullTurns);

    private static bool PlayTurn(in RoundContext roundContext, int cursor)
    {
        var actor = NextAliveFromCursor(roundContext.Order, cursor);
        if (actor == null) return false;

        var actionContext = new ActionContext(roundContext.View, actor, roundContext.AttackingSamuraiName, roundContext.AttackerTag, roundContext.atackingTeam, roundContext.defendingTeam);
        ActionLoop(in actionContext);
        return true;
    }



    private static void ShowRoundStatus(View view, List<Unit> order, int cursor, int fullTurns)
    {
        PrintCounters(view, fullTurns);
        PrintOrderFromCursor(view, order, cursor);
    }

    private static bool DoTurn(View view, List<Unit> order, int cursor, string attackingUnitName, string tag, Team attackingTeam, Team defendingTeam)
    {
        var actor = NextAliveFromCursor(order, cursor);
        if (actor == null) return false;

        ActionLoop(view, actor, attackingUnitName, tag, attackingTeam, defendingTeam);
        return true;
    }

    private static void ShowInterTurn(View view, Team team1, Team team2, List<Unit> order, int cursor, int fullTurns)
    {
        view.WriteLine(TextSeparator);
        PrintBoards(view, team1, team2);
        ShowRoundStatus(view, order, cursor, fullTurns);
    }
}
