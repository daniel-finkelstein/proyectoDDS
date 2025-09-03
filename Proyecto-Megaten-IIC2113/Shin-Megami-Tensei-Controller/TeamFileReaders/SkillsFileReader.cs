using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using Shin_Megami_Tensei_Models;

namespace Shin_Megami_Tensei
{
    public static class SkillsFileReader
    {
        private static readonly StringComparer Cmp = StringComparer.OrdinalIgnoreCase;
        private static Dictionary<string, Skill> _byName = new(StringComparer.OrdinalIgnoreCase);
        private static bool _loaded;

        // Llamar con cualquier ruta dentro de la carpeta data (igual a los otros *FileReader)
        public static void EnsureLoadedFor(string anyPathInsideDataFolder)
        {
            if (_loaded) return;

            var dir = Path.GetDirectoryName(anyPathInsideDataFolder) ?? ".";
            // probamos varias ubicaciones razonables
            var candidates = new[]
            {
                Path.Combine(dir, "skills.json"),
                Path.Combine(dir, "..", "skills.json"),
                Path.Combine(dir, "..", "..", "skills.json")
            };

            string? file = candidates.FirstOrDefault(File.Exists);
            if (file == null)
                throw new FileNotFoundException("No se encontró skills.json cercano a " + anyPathInsideDataFolder);

            LoadFrom(file);
            _loaded = true;
        }

        public static bool TryGetSkill(string name, out Skill s)
            => _byName.TryGetValue((name ?? "").Trim(), out s);

        private static void LoadFrom(string pathToSkillsJson)
        {
            string json = File.ReadAllText(pathToSkillsJson);
            var root = JsonNode.Parse(json) as JsonArray ?? new JsonArray();

            var dict = new Dictionary<string, Skill>(Cmp);
            foreach (var item in root)
            {
                if (item is not JsonObject o) continue;

                string name   = GetString(o, "name");
                string type   = GetString(o, "type");
                int    cost   = GetInt(o, "cost");
                int    power  = GetInt(o, "power");
                string target = GetString(o, "target");
                int    hits   = GetInt(o, "hits");
                string effect = GetString(o, "effect");

                if (string.IsNullOrWhiteSpace(name)) continue;

                var skill = new Skill(name, type, cost, power, target, hits, effect);
                dict[name] = skill; // case-insensitive
            }

            _byName = dict;
        }

        // Helpers tolerantes: aceptan números o strings en el JSON
        private static string GetString(JsonObject o, string key)
        {
            var n = o[key];
            if (n == null) return "";
            try { return n.GetValue<string>() ?? ""; }
            catch { return n.ToJsonString().Trim('\"'); }
        }

        private static int GetInt(JsonObject o, string key)
        {
            var n = o[key];
            if (n == null) return 0;

            // Puede venir como número o como string
            try { return n.GetValue<int>(); }
            catch
            {
                try
                {
                    var s = n.GetValue<string>();
                    return int.TryParse(s, out var j) ? j : 0;
                }
                catch { return 0; }
            }
        }
    }
}
