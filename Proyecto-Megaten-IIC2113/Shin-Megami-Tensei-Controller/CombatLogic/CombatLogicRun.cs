using System;
using System.Collections.Generic;
using Shin_Megami_Tensei_Models;
using Shin_Megami_Tensei_View;

namespace Shin_Megami_Tensei;

public static partial class CombatLogic
{
    private const string TextSeparator = "----------------------------------------";

    public static void Run(View view, Team player1Team, Team player2Team)
    {
        var (clonedPlayer1Team, clonedPlayer2Team) = PrepareTeamsForGame(player1Team, player2Team);
        var board = new BoardSetup(clonedPlayer1Team, clonedPlayer2Team);
        PlayBattle(view, board, clonedPlayer1Team, clonedPlayer2Team);
    }

    private static (Team clonedPlayer1, Team clonedPlayer2) PrepareTeamsForGame(Team player1Team, Team player2Team)
    {
        var clonedPlayer1Team = CloneTeam(player1Team);
        var clonedPlayer2Team = CloneTeam(player2Team);
        ResetTeamToMax(clonedPlayer1Team);
        ResetTeamToMax(clonedPlayer2Team);
        return (clonedPlayer1Team, clonedPlayer2Team);
    }

    private static void PlayBattle(View view, BoardSetup board, Team player1Team, Team player2Team)
    {
        while (!board.BattleOver())
        {
            if (TakeRound(view, board, 1, player1Team, player2Team)) break;
            if (TakeRound(view, board, 2, player1Team, player2Team)) break;
        }
    }

    private static bool TakeRound(View view, BoardSetup board, int playerNumber, Team player1Team, Team player2Team)
    {
        PlayRound(view, board, playerNumber, player1Team, player2Team);
        return CheckAndMaybePrintWinner(view, board, player1Team, player2Team, playerNumber);
    }

    private static bool CheckAndMaybePrintWinner(View view, BoardSetup board, Team player1Team, Team player2Team, int actingPlayer)
    {
        if (!board.BattleOver()) return false;
        PrintWinner(view, player1Team, player2Team, actingPlayer);
        return true;
    }

    private static void PrintWinner(View view, Team t1, Team t2, int actingPlayer)
    {
        bool p1Alive = AliveOnBoard(t1) > 0;
        bool p2Alive = AliveOnBoard(t2) > 0;

        view.WriteLine(TextSeparator);

        if (p1Alive && !p2Alive)
        {
            view.WriteLine($"Ganador: {GetSamuraiName(t1)} (J1)");
        }
        else if (p2Alive && !p1Alive)
        {
            view.WriteLine($"Ganador: {GetSamuraiName(t2)} (J2)");
        }
        else
        {
            var winnerTeam = actingPlayer == 1 ? t1 : t2;
            var tag = actingPlayer == 1 ? "J1" : "J2";
            view.WriteLine($"Ganador: {GetSamuraiName(winnerTeam)} ({tag})");
        }
    }
}
