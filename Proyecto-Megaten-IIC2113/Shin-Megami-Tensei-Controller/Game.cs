using System;
using System.IO;
using System.Linq;
using Shin_Megami_Tensei_View;

namespace Shin_Megami_Tensei;

public class Game
{
    private readonly View _view;
    private readonly string _teamsFolder;

    public Game(View view, string teamsFolder)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _teamsFolder = teamsFolder ?? throw new ArgumentNullException(nameof(teamsFolder));
    }

    public void Play()
    {
        var files = TeamFileReader.ListTeamFiles(_teamsFolder)
            .OrderBy(Path.GetFileName, StringComparer.Ordinal)
            .ToArray();

        ShowMenu(files);
        int idx = ReadIndexFromView(files.Length);

        var parsed = TeamFileReader.ReadTeams(files[idx]);

        var v1 = TeamValidator.Validate(parsed.Player1);
        var v2 = TeamValidator.Validate(parsed.Player2);


        if (!v1.IsValid || !v2.IsValid)
        {
            _view.WriteLine("Archivo de equipos inválido");
            return;
        }

        //_view.WriteLine($"Ayuda {parsed.Player2.TeamUnits.Count}");
        
        CombatLogic.Run(_view, parsed.Player1, parsed.Player2);
    }

    private void ShowMenu(string[] files)
    {
        _view.WriteLine("Elige un archivo para cargar los equipos");
        for (int i = 0; i < files.Length; i++)
            _view.WriteLine($"{i}: {Path.GetFileName(files[i])}");
    }

    private int ReadIndexFromView(int max)
    {
        var line = _view.ReadLine();
        if (string.IsNullOrWhiteSpace(line)) return 0;
        if (!int.TryParse(line, out var n)) return 0;
        if (n < 0) return 0;
        if (n >= max) return max - 1;
        return n;
    }
}