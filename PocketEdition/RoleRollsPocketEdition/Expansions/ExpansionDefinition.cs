using RoleRollsPocketEdition.Archetypes.Entities;
using RoleRollsPocketEdition.CreatureTypes.Entities;
using RoleRollsPocketEdition.Expansions.Entities;
using RoleRollsPocketEdition.Spells.Entities;
using RoleRollsPocketEdition.Templates.Entities;

namespace RoleRollsPocketEdition.Expansions;

/// <summary>
/// An expansion written in code. Default templates are maintained by the seed only, so this is where their
/// expansions come from. Every entity needs a fixed Id.
/// </summary>
public class ExpansionDefinition
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public string Description { get; init; } = "";

    /// <summary>New races and creature types.</summary>
    public List<CreatureType> CreatureTypes { get; init; } = [];

    /// <summary>New archetypes, with their own power descriptions.</summary>
    public List<Archetype> Archetypes { get; init; } = [];

    /// <summary>New powers for archetypes that already exist, by archetype id.</summary>
    public Dictionary<Guid, List<ArchertypePowerDescription>> PowerDescriptions { get; init; } = [];

    /// <summary>New spells, by the id of the archetype that casts them.</summary>
    public Dictionary<Guid, List<Spell>> Spells { get; init; } = [];

    /// <summary>Adds the expansion and its content, marked as belonging to it, to the template.</summary>
    public void AddTo(CampaignTemplate template)
    {
        template.Expansions.Add(new Expansion
        {
            Id = Id,
            CampaignTemplateId = template.Id,
            Name = Name,
            Description = Description
        });

        foreach (var creatureType in CreatureTypes)
        {
            creatureType.ExpansionId = Id;
            template.CreatureTypes.Add(creatureType);
        }

        foreach (var archetype in Archetypes)
        {
            archetype.ExpansionId = Id;
            foreach (var power in archetype.PowerDescriptions)
            {
                power.ExpansionId = Id;
            }

            template.Archetypes.Add(archetype);
        }

        foreach (var (archetypeId, powers) in PowerDescriptions)
        {
            var archetype = template.Archetypes.First(archetype => archetype.Id == archetypeId);
            foreach (var power in powers)
            {
                power.ExpansionId = Id;
                archetype.PowerDescriptions.Add(power);
            }
        }
    }

    public IEnumerable<Spell> SpellsFor(Guid archetypeId)
    {
        if (!Spells.TryGetValue(archetypeId, out var spells))
        {
            return [];
        }

        foreach (var spell in spells)
        {
            spell.ExpansionId = Id;
        }

        return spells;
    }
}
