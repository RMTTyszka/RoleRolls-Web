using FluentAssertions;
using RoleRollsPocketEdition.Archetypes.Entities;
using RoleRollsPocketEdition.CreatureTypes.Entities;
using RoleRollsPocketEdition.Expansions;
using RoleRollsPocketEdition.Spells.Entities;
using RoleRollsPocketEdition.Templates.Dtos;
using RoleRollsPocketEdition.Templates.Entities;
using Xunit;

namespace RoleRollsPocketEdition.UnitTests.Expansions;

public class ExpansionContentTests
{
    private static readonly Guid ExpansionId = Guid.NewGuid();
    private static readonly Guid BaseArchetypeId = Guid.NewGuid();

    [Fact]
    public void ContentOfAnExpansionIsOnlyIncludedWhenItIsActive()
    {
        var template = BuildTemplate();

        var inactive = new CampaignTemplateModel(template);
        var active = new CampaignTemplateModel(template, [ExpansionId]);

        inactive.CreatureTypes.Select(type => type.Name).Should().Equal("Base race");
        inactive.Archetypes.Select(archetype => archetype.Name).Should().Equal("Base class");
        inactive.Archetypes[0].PowerDescriptions.Select(power => power.Name).Should().Equal("Base power");
        inactive.Archetypes[0].Spells.Should().BeEmpty();

        active.CreatureTypes.Select(type => type.Name).Should().Equal("Base race", "New race");
        active.Archetypes.Select(archetype => archetype.Name).Should().Equal("Base class", "New class");
        active.Archetypes[0].PowerDescriptions.Select(power => power.Name)
            .Should().Equal("Base power", "New power for base class");
        active.Archetypes[0].Spells.Select(spell => spell.Name).Should().Equal("New spell");
    }

    private static CampaignTemplate BuildTemplate()
    {
        var baseArchetype = new Archetype
        {
            Id = BaseArchetypeId,
            Name = "Base class",
            PowerDescriptions = [new ArchertypePowerDescription { Id = Guid.NewGuid(), Name = "Base power" }]
        };
        var template = new CampaignTemplate
        {
            Id = Guid.NewGuid(),
            CreatureTypes = [new CreatureType { Id = Guid.NewGuid(), Name = "Base race", Bonuses = [] }],
            Archetypes = [baseArchetype]
        };

        var expansion = new ExpansionDefinition
        {
            Id = ExpansionId,
            Name = "Expansion",
            CreatureTypes = [new CreatureType { Id = Guid.NewGuid(), Name = "New race", Bonuses = [] }],
            Archetypes = [new Archetype { Id = Guid.NewGuid(), Name = "New class" }],
            PowerDescriptions = new()
            {
                [BaseArchetypeId] = [new ArchertypePowerDescription { Id = Guid.NewGuid(), Name = "New power for base class" }]
            },
            Spells = new() { [BaseArchetypeId] = [new Spell { Id = Guid.NewGuid(), Name = "New spell" }] }
        };
        expansion.AddTo(template);
        // Spells are linked to archetypes by the seed loader.
        baseArchetype.Spells.AddRange(expansion.SpellsFor(BaseArchetypeId));

        return template;
    }
}
