using RoleRollsPocketEdition.Core.Entities;

namespace RoleRollsPocketEdition.Creatures.Dtos;

public class SimulateCdInput
{
    public decimal ExpectedChance { get; set; }
    public Property Property { get; set; }
    /// <summary>Chosen attribute, for a skill that has no linked one.</summary>
    public Property? Attribute { get; set; }
}


