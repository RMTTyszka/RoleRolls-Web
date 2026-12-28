using RoleRollsPocketEdition.Bonuses;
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
    /// A maneuver with a duration stays on through other attacks, such as counterattacks and extra attacks, and
    /// changes them too. An instant one belongs to the action that used it.
    /// </summary>
    public static bool IsLasting(this PowerTemplate maneuver) =>
        maneuver.PowerDurationType != PowerDurationType.Instant;

    private static RollModifiers Modifiers(PowerTemplate? maneuver, TargetType target, BonusApplication application) =>
        maneuver is null
            ? default
            : RollModifiers.From(maneuver.Bonuses.Where(bonus => bonus.Target == target), application);
}
