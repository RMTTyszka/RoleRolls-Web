using RoleRollsPocketEdition.Archetypes.Entities;
using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.Expansions.Entities;

namespace RoleRollsPocketEdition.Spells.Entities;

public class Spell : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? ExpansionId { get; set; }
    public Expansion? Expansion { get; set; }
    public ICollection<SpellCircle> Circles { get; set; } = new List<SpellCircle>();
    public ICollection<Archetype> Archetypes { get; set; } = new List<Archetype>();
}


