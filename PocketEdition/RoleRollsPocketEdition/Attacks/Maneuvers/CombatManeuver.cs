using RoleRollsPocketEdition.Bonuses;
using RoleRollsPocketEdition.DefaultUniverses.Global.CombatManeuvers;
using RoleRollsPocketEdition.Powers.Entities;

namespace RoleRollsPocketEdition.Attacks.Maneuvers;

/// <summary>What a campaign maneuver changes, read from its bonuses.</summary>
public static class CombatManeuver
{
    public static RollModifiers Hit(this PowerTemplate? maneuver) =>
        Modifiers(maneuver, TargetType.Self, BonusApplication.Hit);

    public static RollModifiers OwnEvasion(this PowerTemplate? maneuver) =>
        Modifiers(maneuver, TargetType.Self, BonusApplication.Evasion);

    public static RollModifiers AllyEvasion(this PowerTemplate? maneuver) =>
        Modifiers(maneuver, TargetType.Target, BonusApplication.Evasion);

    public static bool NeedsAlly(this PowerTemplate maneuver) =>
        maneuver.Bonuses.Any(bonus => bonus.Target == TargetType.Target);

    /// <summary>A full action maneuver takes the place of the attack.</summary>
    public static bool IsFullAction(this PowerTemplate maneuver) => maneuver.ActionType == PowerActionType.FullAction;

    /// <summary>
    /// Open Shot costs nothing, so the rulebook keeps it to ranged weapons: melee weapons would use it in every attack.
    /// </summary>
    public static bool RequiresRangedWeapon(this PowerTemplate maneuver) =>
        maneuver.Id == GlobalCombatManeuvers.OpenShot.Id;

    private static RollModifiers Modifiers(PowerTemplate? maneuver, TargetType target, BonusApplication application) =>
        maneuver is null
            ? default
            : RollModifiers.From(maneuver.Bonuses.Where(bonus => bonus.Target == target), application);
}
