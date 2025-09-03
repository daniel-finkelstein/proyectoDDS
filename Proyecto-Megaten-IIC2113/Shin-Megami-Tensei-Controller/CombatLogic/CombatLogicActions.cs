using Shin_Megami_Tensei_Models;
using Shin_Megami_Tensei_View;

namespace Shin_Megami_Tensei;

public static partial class CombatLogic
{
    
    private readonly record struct ActionContext(
        View View,
        Unit Actor,
        string AttackingSamuraiName,
        string AttackerTag,
        Team AttackingTeam,
        Team DefendingTeam);
    
    private static void ActionLoop(in ActionContext actionContext)
    {
        for (int i = 0; ; i++)
        {
            if (i > 0) WriteSeparator(actionContext.View);

            ShowActionMenu(actionContext.View, actionContext.Actor);

            int selectedAction = ReadMenuInput(actionContext.View);
            AfterSelectionSeparator(actionContext.View);

            if (TryHandleActionSelection(in actionContext, selectedAction))
                break;
        }
    }
    
    private static void ActionLoop(View view, Unit attackingUnit, string attackingSamuraiName, string attackingPlayerTag, Team attackingTeam, Team defendingTeam)
        => ActionLoop(new ActionContext(view, attackingUnit, attackingSamuraiName, attackingPlayerTag, attackingTeam, defendingTeam));

    
    
    private static bool TryHandleActionSelection(in ActionContext actionContext, int actionSelection)
    {
        return CheckIsSamurai(actionContext.Actor)
            ? HandleSamuraiSelection(in actionContext, actionSelection)
            : HandleNonSamuraiSelection(in actionContext, actionSelection);
    }

        

    private static bool ActionIsSurrender(int selectedAction) => selectedAction == 6;
    private static bool ActionIsPassSamurai(int selectedAction) => selectedAction == 5;
    private static bool ActionIsUseSkillSamurai(int selectedAction) => selectedAction == 3;
    private static bool ActionIsAttackOrShootSamurai(int selectedAction) => selectedAction == 1 || selectedAction == 2;
    private static bool ActionIsShoot(int selectedAction) => selectedAction == 2;

    private static bool ActionIsPassNonSamurai(int selectedAction) => selectedAction == 4;
    private static bool IsUseSkillNonSamurai(int selectedAction) => selectedAction == 2;
    private static bool IsAttackOnly(int selectedAction) => selectedAction == 1;
    
    private static bool HandleSamuraiSelection(in ActionContext actionContext, int selectedAction)
    {
        if (ActionIsSurrender(selectedAction))       return HandleSurrender(actionContext);
        if (ActionIsPassSamurai(selectedAction))     return HandlePassTurn(actionContext.View);
        if (ActionIsUseSkillSamurai(selectedAction)) return HandleUseSkill(actionContext.View, actionContext.Actor);
        if (ActionIsAttackOrShootSamurai(selectedAction)) return HandleAttackOrShoot(actionContext, ActionIsShoot(selectedAction));
        return true;
    }
    
    private static bool HandleNonSamuraiSelection(in ActionContext actionContext, int selectedAction)
    {
        if (ActionIsPassNonSamurai(selectedAction)) return HandlePassTurn(actionContext.View);
        if (IsUseSkillNonSamurai(selectedAction))   return HandleUseSkill(actionContext.View, actionContext.Actor);
        if (IsAttackOnly(selectedAction))           return HandleAttackOrShoot(actionContext, false);
        return true;
    }
    
    
    private static bool HandleUseSkill(View view, Unit attackingUnit)
    {
        var usableSkillsForAttack = GetUsableSkills(attackingUnit);
        var chosenSkill = SelectSkill(view, attackingUnit, usableSkillsForAttack);
        if (IsCancelled(chosenSkill)) return false;

        PerformSkillUse(view, attackingUnit, chosenSkill!);
        return true;
    }
    
    private static List<Skill> GetUsableSkills(Unit attackingUnit)
    {
        var attackingUnitSkills = attackingUnit.Skills ?? new List<Skill>();
        var usableSkillsForAttack = new List<Skill>(attackingUnitSkills.Count);
        for (int i = 0; i < attackingUnitSkills.Count; i++)
            if (CanAffordSkill(attackingUnit, attackingUnitSkills[i])) usableSkillsForAttack.Add(attackingUnitSkills[i]);
        return usableSkillsForAttack;
    }

    private static bool CanAffordSkill(Unit attackingUnit, Skill skill) =>
        skill.Cost <= attackingUnit.Stats.ManaPoints;

    private static bool IsCancelled(Skill? chosenSkill) => chosenSkill is null;

    private static void PerformSkillUse(View view, Unit attackingUnit, Skill chosenSkill)
    {
        ShowUseSkillMessage(view, attackingUnit, chosenSkill);
        ConsumeTurnForSkill(view);
    }
    

    private static void ConsumeTurnForSkill(View view)
    {
        ReportTurnConsumption(view);
    }


    private static Skill? SelectSkill(View view, Unit attackingUnit, List<Skill> usableSkillsForAttack)
    {
        ShowSkillPromptHeader(view, attackingUnit);
        if (NoUsableSkills(usableSkillsForAttack)) return ShowAndCancel(view);
        ShowSkillOptions(view, usableSkillsForAttack);
        return ReadAndMapSkillChoice(view, usableSkillsForAttack);
    }

    

    private static bool NoUsableSkills(List<Skill> usableSkillsForAttack) => usableSkillsForAttack.Count == 0;

    private static Skill? ShowAndCancel(View view)
    {
        view.WriteLine("1-Cancelar");
        ReadIndexAllowCancel(view, 1);
        return null;
    }
    

    private static Skill? ReadAndMapSkillChoice(View view, List<Skill> usableSkillsForAttack)
    {
        int cancelIndex = usableSkillsForAttack.Count + 1;
        int choice = ReadIndexAllowCancel(view, cancelIndex);
        if (choice == cancelIndex) return null;

        int idx = Math.Clamp(choice - 1, 0, usableSkillsForAttack.Count - 1);
        return usableSkillsForAttack[idx];
    }


    private static bool HandleSurrender(ActionContext actionContext)
    {
        actionContext.View.WriteLine($"{actionContext.AttackingSamuraiName} ({actionContext.AttackerTag}) se rinde");
        DefeatTeam(actionContext.AttackingTeam);
        return true;
    }

    private static bool HandlePassTurn(View view)
    {
        view.WriteLine("(Turno pasado)");
        return true;
    }
    
    private static bool HandleAttackOrShoot(ActionContext actionContext, bool actionIsShoot)
    {
        Unit targetUnit = SelectTarget(actionContext.View, actionContext.Actor.Name, actionContext.DefendingTeam);
        if (targetUnit is null) return false;
        ResolveHit(actionContext.View, actionContext.Actor, actionContext.DefendingTeam, targetUnit, actionIsShoot);
        return true;
    }
    
    private static Unit? SelectTarget(View view, string attackingUnitName, Team defendingTeam)
    {
        var opposingTeamUnits = BuildTargetOptions(defendingTeam);
        if (CheckNoTargets(opposingTeamUnits)) return null;
        ShowTargetPrompt(view, attackingUnitName, opposingTeamUnits);
        return MapChoiceToTarget(view, opposingTeamUnits);
    }

    private static List<Unit> BuildTargetOptions(Team t)
    {
        var opponentUnits = new List<Unit>(4);
        var slots = GetTeamSlots(t);
        for (int i = 0; i < 4; i++)
            if (slots[i]?.Stats.HealthPoints > 0) opponentUnits.Add(slots[i]!);
        return opponentUnits;
    }
    
    private static bool CheckNoTargets(List<Unit> oposingTeamUnits) => oposingTeamUnits.Count == 0;

    private static void ShowTargetPrompt(View view, string attackingUnitName, List<Unit> opposingTeamUnits)
    {
        TargetHeader(view, attackingUnitName);
        PrintTargetOptions(view, opposingTeamUnits);
        PrintCancel(view, opposingTeamUnits.Count + 1);
    }

    private static void PrintTargetOptions(View view, List<Unit> opposingTeamUnits)
    {
        for (int i = 0; i < opposingTeamUnits.Count; i++) TargetLine(view, i, opposingTeamUnits[i]);
    }

    private static Unit? MapChoiceToTarget(View view, List<Unit> opponentUnits)
    {
        int cancel = opponentUnits.Count + 1;
        int choice = ReadIndexAllowCancel(view, cancel);
        return IsTargetCancel(choice, cancel) ? null : PickTarget(opponentUnits, choice);
    }

    private static bool IsTargetCancel(int choice, int cancel) => choice == cancel;

    private static Unit PickTarget(List<Unit> opts, int choice) => opts[choice - 1];
    
    private static void ResolveHit(View view, Unit attackingUnit, Team defendingTeam, Unit target, bool actionIsShot)
    {
        int dmg = ComputeBasicDamage(attackingUnit, actionIsShot);
        ApplyDamage(defendingTeam, target, dmg);
        ReportAttack(view, attackingUnit, target, dmg, actionIsShot);
        ReportTurnConsumption(view);
    }

    private static int ReadMenuInput(View view) =>
        ReadBoundedOrDefault(view, 1, 6, 1);

    private static int ReadIndexAllowCancel(View view, int maxInclusive) =>
        ReadBoundedOrDefault(view, 1, maxInclusive, 1);
    
    private static int ReadBoundedOrDefault(View view, int min, int max, int @default) =>
        ParseBoundedOrDefault(view.ReadLine(), min, max, @default);

    private static int ParseBoundedOrDefault(string? selectionInput, int min, int max, int @default)
    {
        if (!int.TryParse(selectionInput, out var selectionInputInt)) return @default;
        return (selectionInputInt < min || selectionInputInt > max) ? @default : selectionInputInt;
    }

}
