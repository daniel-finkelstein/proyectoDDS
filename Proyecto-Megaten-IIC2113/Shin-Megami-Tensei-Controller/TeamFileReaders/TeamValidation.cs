using System;
using System.Linq;
using System.Collections.Generic;
using Shin_Megami_Tensei_Models;

namespace Shin_Megami_Tensei;

    public static class TeamValidator
    {
        public static TeamValidationResult Validate(Team team)
        {
            var errors = new List<string>();
            CheckExactlyOneSamurai(team, errors);
            CheckMaxPartySize(team, errors);
            CheckNoEmptyNames(team, errors);
            CheckNoDuplicateNames(team, errors);
            CheckSamuraiMaxSkills(team, errors);
            CheckSamuraiNoDuplicateSkills(team, errors);

            return BuildResult(errors);
        }
        
        private static void CheckExactlyOneSamurai(Team team, List<string> errors)
        {
            int samuraiCount = 0;
            foreach (var unit in team.TeamUnits)
            {
                if (IsUnitSamurai(unit))
                {
                    samuraiCount++;
                }
            }

            if (samuraiCount != 1)
            {
                errors.Add($"Hay mas o menos de 1 samurai");
            }
        }

        private static void CheckMaxPartySize(Team team, List<string> errors)
        {
            int maxTeamSize = 8;
            if (team.TeamUnits.Count > maxTeamSize)
                errors.Add($"Muchos en un equipo");
        }

        private static void CheckNoEmptyNames(Team team, List<string> errors)
        {
            bool emptyNameCheck = team.TeamUnits.Any(unit => string.IsNullOrWhiteSpace(unit.Name));
            if (emptyNameCheck) errors.Add("Unidades con nombre vacío.");
        }

        private static void CheckNoDuplicateNames(Team team, List<string> errors)
        {
            var duplicateName = team.TeamUnits
                .GroupBy(unit => unit.Name, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault(group => group.Count() > 1);
            if (duplicateName != null) errors.Add($"Nombres duplicados {duplicateName.Key}");
        }
        

        private static void CheckSamuraiMaxSkills(Team team, List<string> errors)
        {
            foreach (var unit in team.TeamUnits)
            {
                if (unit is Samurai samurai)
                {
                    int count = samurai.Skills?.Count ?? 0;
                    if (count > 8)
                    {
                        errors.Add($"Demasiadas habilidades en un samurai");
                    }
                }
            }
        }

        private static void CheckSamuraiNoDuplicateSkills(Team team, List<string> errors)
        {
            foreach (var unit in team.TeamUnits)
            {
                if (unit is Samurai samurai)
                    CheckSamuraiSkills(samurai, errors);
            }
        }

        private static void CheckSamuraiSkills(Samurai samurai, List<string> errors)
        {
            var duplicated = FindDuplicateSkills(samurai);
            if (duplicated.Count > 0)
                errors.Add(BuildDuplicateSkillsMessage(samurai, duplicated));
        }

        private static HashSet<string> FindDuplicateSkills(Samurai samurai)
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var duplicated = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var skill in samurai.Skills ?? Enumerable.Empty<Skill>())
            {
                string key = NormalizeSkillName(skill);

                if (IsSkillNameInvalid(key)) continue;
                if (IsSkillDuplicated(key, seen))
                    duplicated.Add(key);
            }

            return duplicated;
        }

        private static bool IsSkillNameInvalid(string key)
        {
            return string.IsNullOrWhiteSpace(key);
        }

        private static bool IsSkillDuplicated(string key, HashSet<string> seen)
        {
            return !seen.Add(key);
        }


        private static string NormalizeSkillName(Skill? skill)
            => (skill?.Name ?? string.Empty).Trim();

        private static string BuildDuplicateSkillsMessage(Samurai samurai, HashSet<string> duplicated)
            => $"El Samurai {samurai.Name} tiene habilidades duplicadas: {string.Join(", ", duplicated)}.";


        private static bool IsUnitSamurai(Unit unit) =>
            unit.Type.Equals("Samurai", StringComparison.OrdinalIgnoreCase);

        private static TeamValidationResult BuildResult(List<string> errors)
            => new TeamValidationResult(errors.Count == 0, errors);
    }

    public class TeamValidationResult
    {
        public bool IsValid { get; }
        public IReadOnlyList<string> Errors { get; }
        public TeamValidationResult(bool isValid, List<string> errors)
        { IsValid = isValid; Errors = errors; }
        public override string ToString() => IsValid ? "Válido" : "Archivo de equipos inválido";
    }


