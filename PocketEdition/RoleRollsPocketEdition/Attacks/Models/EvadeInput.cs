using RoleRollsPocketEdition.Core.Authorization;
using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.Itens;

namespace RoleRollsPocketEdition.Attacks.Models;

public class EvadeInput : ICreatureReference
{
    public Guid AttackerId { get; set; }
    public EquipableSlot WeaponSlot { get; set; }
    public Property? VitalityId { get; set; }
    public int Luck { get; set; }
    public int Advantage { get; set; }

    public Guid GetReferencedCreatureId() => AttackerId;
}
