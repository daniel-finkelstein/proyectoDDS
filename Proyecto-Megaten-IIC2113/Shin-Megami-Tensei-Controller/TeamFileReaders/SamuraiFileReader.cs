using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Shin_Megami_Tensei_Models;

namespace Shin_Megami_Tensei;

internal static class SamuraiFileReader
{
    // Cache en memoria (insensible a mayúsculas/minúsculas)
    private static Dictionary<string, Stats>? _statsByName;

    // Carga perezosa: intenta ubicar samurai.json cerca del archivo de equipos que estamos leyendo
    public static void EnsureLoadedFor(string referenceFilePath)
    {
        if (_statsByName != null) return;

        string? jsonPath = FindSamuraiJsonNear(referenceFilePath)
                           ?? FindSamuraiJsonNear(AppContext.BaseDirectory);

        _statsByName = (jsonPath != null)
            ? LoadFromJson(jsonPath)
            : new Dictionary<string, Stats>(StringComparer.OrdinalIgnoreCase);
    }

    public static bool TryGetStats(string name, out Stats stats)
    {
        if (_statsByName != null && _statsByName.TryGetValue(NormalizeName(name), out stats))
            return true;

        stats = default!;
        return false;
    }

    // ---------- Helpers de carga ----------
    private static string? FindSamuraiJsonNear(string? anyPathInTree)
    {
        if (string.IsNullOrWhiteSpace(anyPathInTree)) return null;

        // Si viene un archivo, partimos de su carpeta; si viene una carpeta, partimos ahí mismo
        string dir = File.Exists(anyPathInTree) ? Path.GetDirectoryName(anyPathInTree)! : anyPathInTree;

        // Buscamos en dir y hasta 4 padres (ajusta si necesitas)
        for (int i = 0; i < 5 && !string.IsNullOrEmpty(dir); i++)
        {
            var candidate = Path.Combine(dir, "samurai.json");
            if (File.Exists(candidate)) return candidate;

            // También probamos variantes por si estuviera en subcarpetas comunes
            var maybeData = Path.Combine(dir, "data", "samurai.json");
            if (File.Exists(maybeData)) return maybeData;

            dir = Path.GetDirectoryName(dir);
        }

        return null;
    }

    private static Dictionary<string, Stats> LoadFromJson(string path)
    {
        // Leemos JSON manualmente con System.Text.Json (sin usar dynamic)
        string json = File.ReadAllText(path);

        // Estructuras locales mínimas para deserializar
        var items = System.Text.Json.JsonSerializer.Deserialize<List<SamuraiJson>>(json,
            new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<SamuraiJson>();

        var map = new Dictionary<string, Stats>(StringComparer.OrdinalIgnoreCase);

        foreach (var it in items)
        {
            var s = it?.stats;
            if (string.IsNullOrWhiteSpace(it?.name) || s == null) continue;

            // Stats: HP, MP, Str, Skl, Mag, Spd, Lck
            var stats = new Stats(
                hp:  s.HP,
                mp:  s.MP,
                str: s.Str,
                skl: s.Skl,
                mag: s.Mag,
                spd: s.Spd,
                lck: s.Lck
            );

            map[NormalizeName(it!.name!)] = stats;
        }

        return map;
    }

    private static string NormalizeName(string name)
    {
        // Recorta espacios y un punto final (caso "Joker.")
        var trimmed = (name ?? string.Empty).Trim();
        if (trimmed.EndsWith(".", StringComparison.Ordinal)) trimmed = trimmed[..^1].Trim();
        return trimmed;
    }

    // Tipos auxiliar para deserializar JSON
    private sealed class SamuraiJson
    {
        public string? name { get; set; }
        public SamuraiStatsJson? stats { get; set; }
        // affinity existe pero no lo necesitamos por ahora
    }

    private sealed class SamuraiStatsJson
    {
        public int HP { get; set; }
        public int MP { get; set; }
        public int Str { get; set; }
        public int Skl { get; set; }
        public int Mag { get; set; }
        public int Spd { get; set; }
        public int Lck { get; set; }
    }
}
