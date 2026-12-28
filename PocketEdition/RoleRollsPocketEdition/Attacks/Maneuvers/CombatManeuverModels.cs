namespace RoleRollsPocketEdition.Attacks.Maneuvers;

public class CombatManeuverModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsFullAction { get; set; }
    public bool NeedsAlly { get; set; }
    public bool RequiresRangedWeapon { get; set; }
    public bool IsLasting { get; set; }
    public RollModifiers Hit { get; set; }
    public RollModifiers Evasion { get; set; }
    public RollModifiers AllyEvasion { get; set; }
}

/// <summary>A maneuver a creature is under: from its last action, or a lasting one.</summary>
public class CombatManeuverStanceModel
{
    public Guid CreatureId { get; set; }
    public Guid ManeuverId { get; set; }
    public Guid? AllyId { get; set; }
}

public class CombatManeuversModel
{
    public List<CombatManeuverModel> Maneuvers { get; set; } = [];
    public List<CombatManeuverStanceModel> Stances { get; set; } = [];
}

public class CombatManeuverInput
{
    public Guid? ManeuverId { get; set; }
    public Guid? AllyId { get; set; }
}
