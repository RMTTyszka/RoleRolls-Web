using RoleRollsPocketEdition.Core.Authorization;

namespace RoleRollsPocketEdition.Attacks.Models;

public class SpecialAttackInput : ICreatureReference
{
    public Guid TargetId { get; set; }
    public Guid SpecialSkillId { get; set; }
    public Guid DefenseId { get; set; }
    public int Luck { get; set; }
    public int Advantage { get; set; }

    public Guid GetReferencedCreatureId() => TargetId;
}
