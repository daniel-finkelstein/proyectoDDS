using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using Shin_Megami_Tensei_Models;

namespace Shin_Megami_Tensei
{
    internal static class MonsterFileReader
    {
        private static Dictionary<string, Stats>? _statsByName;
        
        public static void EnsureLoadedFor(string referenceFilePath)
        {
            if (_statsByName != null) return;

            string? jsonPath = FindMonstersJsonNear(referenceFilePath)
                               ?? FindMonstersJsonNear(AppContext.BaseDirectory);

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
        
        public static bool TryCreate(string name, out Monster monster)
        {
            if (TryGetStats(name, out var s))
            {
                monster = new Monster(NormalizeName(name), s);
                return true;
            }
            monster = default!;
            return false;
        }

        // ---------- Helpers de carga ----------

        private static string? FindMonstersJsonNear(string? anyPathInTree)
        {
            if (string.IsNullOrWhiteSpace(anyPathInTree)) return null;

            // Si viene un archivo, partimos de su carpeta; si viene una carpeta, partimos ahí mismo
            string dir = File.Exists(anyPathInTree) ? Path.GetDirectoryName(anyPathInTree)! : anyPathInTree;

            // Buscamos en dir y hasta 4 padres (ajusta si necesitas)
            for (int i = 0; i < 5 && !string.IsNullOrEmpty(dir); i++)
            {
                var candidate = Path.Combine(dir, "monsters.json");
                if (File.Exists(candidate)) return candidate;

                // También probamos variantes por si estuviera bajo /data
                var maybeData = Path.Combine(dir, "data", "monsters.json");
                if (File.Exists(maybeData)) return maybeData;

                dir = Path.GetDirectoryName(dir);
            }

            return null;
        }

        private static Dictionary<string, Stats> LoadFromJson(string path)
        {
            string json = File.ReadAllText(path);

            var items = JsonSerializer.Deserialize<List<MonsterJson>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new List<MonsterJson>();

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

                // OJO: Stats ya setea MaximumHealthPoints / MaximumManaPoints en el ctor

                map[NormalizeName(it!.name!)] = stats;
            }

            return map;
        }

        private static string NormalizeName(string name)
        {
            // Recorta espacios y un punto final (p.ej. "Gremlin.")
            var trimmed = (name ?? string.Empty).Trim();
            if (trimmed.EndsWith(".", StringComparison.Ordinal)) trimmed = trimmed[..^1].Trim();
            return trimmed;
        }

        // ---------- Tipos auxiliares para deserializar JSON ----------

        private sealed class MonsterJson
        {
            public string? name { get; set; }
            public MonsterStatsJson? stats { get; set; }
            // si tu monsters.json trae afinidades/skills, puedes agregarlas aquí luego
        }

        private sealed class MonsterStatsJson
        {
            public int HP  { get; set; }
            public int MP  { get; set; }
            public int Str { get; set; }
            public int Skl { get; set; }
            public int Mag { get; set; }
            public int Spd { get; set; }
            public int Lck { get; set; }
        }
    }
}
