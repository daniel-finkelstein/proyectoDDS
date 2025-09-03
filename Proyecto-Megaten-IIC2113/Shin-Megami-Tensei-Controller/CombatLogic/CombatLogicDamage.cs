using System;
using System.Collections.Generic;
using Shin_Megami_Tensei_Models;

namespace Shin_Megami_Tensei;

public static partial class CombatLogic
{
    private static void ApplyDamage(Team defenderTeam, Unit target, int dmg)
    {
        target.Stats.HealthPoints = Math.Max(0, target.Stats.HealthPoints - dmg);

        if (target.Stats.HealthPoints == 0 &&
            !string.Equals(target.Type, "Samurai", StringComparison.OrdinalIgnoreCase))
        {
            for (int i = 0; i < defenderTeam.TeamUnits.Count; i++)
            {
                if (ReferenceEquals(defenderTeam.TeamUnits[i], target))
                {
                    defenderTeam.TeamUnits[i] = null!;
                    break;
                }
            }
        }
    }

    private static int ComputeBasicDamage(Unit actor, bool isShoot)
    {
        int stat = isShoot ? actor.Stats.ShootingPower : actor.Stats.PhysicalAttackPower;
        int modifier = isShoot ? 80 : 54;

        long raw = (long)stat * modifier * 114;
        int dmg = (int)(raw / 10000);

        return Math.Max(1, dmg);
    }
}