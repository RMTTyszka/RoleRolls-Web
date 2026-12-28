using RoleRollsPocketEdition.Archetypes.Entities;
using RoleRollsPocketEdition.Bonuses.Models;
using RoleRollsPocketEdition.Core.Extensions;
using RoleRollsPocketEdition.Expansions;
using RoleRollsPocketEdition.Spells.Entities;
using RoleRollsPocketEdition.Spells.Models;

namespace RoleRollsPocketEdition.Archetypes.Models;

public class ArchetypeModel : IEntityDto
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public List<BonusModel> Bonuses { get; set; }
    public Guid Id { get; set; }
    public string Details { get; set; } = "";
    public Guid? ExpansionId { get; set; }

    public ArchetypeModel()
    {
        
    }

    /// <param name="activeExpansionIds">Null keeps the content of every expansion.</param>
    public ArchetypeModel(Archetype archetype, IReadOnlyCollection<Guid>? activeExpansionIds = null)
    {
        ExpansionId = archetype.ExpansionId;
        Id = archetype.Id;
        Name = archetype.Name;
        Description = archetype.Description;
        Details = archetype.Details;
        PowerDescriptions = archetype.PowerDescriptions
            .Where(e => activeExpansionIds is null || ExpansionContent.IsAvailable(e.ExpansionId, activeExpansionIds))
            .Select(e => new PowerDescriptionModel(e)).ToList();
        Spells = (archetype.Spells ?? new List<Spell>())
            .Where(s => activeExpansionIds is null || ExpansionContent.IsAvailable(s.ExpansionId, activeExpansionIds))
            .Select(s => new SpellModel(s))
            .ToList();
        Bonuses = archetype.Bonuses.Select(bonus => new BonusModel(bonus)).ToList();
    }

    public List<PowerDescriptionModel> PowerDescriptions { get; set; }
    public List<SpellModel> Spells { get; set; } = new();
}


