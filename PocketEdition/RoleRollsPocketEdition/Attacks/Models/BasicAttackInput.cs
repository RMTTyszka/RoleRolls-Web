using RoleRollsPocketEdition.Core.Authorization;
using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.Itens;

namespace RoleRollsPocketEdition.Attacks.Models;

public class BasicAttackInput : ICreatureReference
{
    public Guid TargetId { get; set; }
    public Guid? DefenseId { get; set; }
    public Property? VitalityId { get; set; }
    public EquipableSlot WeaponSlot { get; set; }
    /// <summary>Light, medium or heavy: how the attacker fights when no hand holds a weapon.</summary>
    public WeaponCategory? UnarmedCategory { get; set; }
    public Guid? ManeuverId { get; set; }
    public Guid? ManeuverAllyId { get; set; }
    public int Luck { get; set; }
    public int Advantage { get; set; }

    public Guid GetReferencedCreatureId() => TargetId;
}
