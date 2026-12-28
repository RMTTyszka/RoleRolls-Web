using FluentAssertions;
using RoleRollsPocketEdition.Archetypes.Entities;
using RoleRollsPocketEdition.Bonuses;
using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.Creatures.Entities;
using RoleRollsPocketEdition.CreatureTypes.Entities;
using RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates;
using RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates.Attributes;
using RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates.Skills;
using RoleRollsPocketEdition.Scenes.Services;
using RoleRollsPocketEdition.UnitTests.Core;
using Xunit;

namespace RoleRollsPocketEdition.UnitTests.Creatures.Entities;

public class RaceAndClassBonusTests
{
    private static readonly Guid Agility = LandOfHeroesAttributes.AttributeIds[LandOfHeroesAttribute.Agility];
    private static readonly Guid Strength = LandOfHeroesAttributes.AttributeIds[LandOfHeroesAttribute.Strength];
    private static readonly Guid Nimbleness = LandOfHeroesSkills.SkillIds[LandOfHeroesSkill.Nimbleness];
    private static readonly Guid Combat = LandOfHeroesSkills.SkillIds[LandOfHeroesSkill.Combat];

    private static readonly Guid Evasion =
        LandOfHeroesTemplate.MinorSkillIds[LandOfHeroesMinorSkill.Evasion];

    [Fact]
    public void Count_in_a_test_of_the_attribute_or_skill_itself()
    {
        var plain = Build();
        var creature = WithRaceAndClass(Build());

        Test(creature, Agility, PropertyType.Attribute).Should().Be(Test(plain, Agility, PropertyType.Attribute) + 2);
        var strength = new Property(Strength, PropertyType.Attribute);
        SkillTest(creature, Combat, strength).Should().Be(SkillTest(plain, Combat, strength) + 1);
        InitiativePropertyResolver.GetValue(creature, Agility)
            .Should().Be(InitiativePropertyResolver.GetValue(plain, Agility) + 2);
    }

    [Fact]
    public void Do_not_reach_specialties_or_values_used_by_combat_and_formulas()
    {
        var plain = Build();
        var creature = WithRaceAndClass(Build());

        Test(creature, Evasion, PropertyType.MinorSkill)
            .Should().Be(Test(plain, Evasion, PropertyType.MinorSkill));
        var agility = new PropertyInput(new Property(Agility, PropertyType.Attribute));
        creature.GetPropertyValue(agility).Total.Should().Be(plain.GetPropertyValue(agility).Total);
    }

    [Fact]
    public void Skill_test_uses_the_linked_attribute_even_if_another_is_asked()
    {
        var creature = WithRaceAndClass(Build());
        creature.Attributes.First(attribute => attribute.AttributeTemplateId == Agility).Points = 2;
        var strength = new Property(Strength, PropertyType.Attribute);

        // Nimbleness is linked to Agility: 2 points plus the race bonus.
        SkillTest(creature, Nimbleness, strength).Should().Be(4);
        SkillTest(creature, Nimbleness, null).Should().Be(4);
    }

    [Fact]
    public void Skill_without_linked_attribute_needs_a_chosen_one()
    {
        var creature = WithRaceAndClass(Build());

        var roll = () => creature.EnsureSkillHasAttribute(new Property(Combat, PropertyType.Skill), null);

        roll.Should().Throw<SkillAttributeRequiredException>();
        // 3 points of Agility, its race bonus and the class bonus of the skill.
        SkillTest(creature, Combat, new Property(Agility, PropertyType.Attribute)).Should().Be(3 + 2 + 1);
    }

    private static int SkillTest(Creature creature, Guid skillId, Property? chosen) =>
        creature.GetPropertyValue(new PropertyInput(new Property(skillId, PropertyType.Skill), chosen, IsTest: true))
            .Total;

    private static int Test(Creature creature, Guid id, PropertyType type) =>
        creature.GetPropertyValue(new PropertyInput(new Property(id, type), IsTest: true)).Total;

    private static Creature Build() => new BaseCreature(LandOfHeroesTemplate.Template, "tester").Creature;

    private static Creature WithRaceAndClass(Creature creature)
    {
        creature.CreatureType = new CreatureType { Bonuses = [Innate(Agility, PropertyType.Attribute, 2)] };
        creature.Archetype = new Archetype { Bonuses = [Innate(Combat, PropertyType.Skill, 1)] };
        return creature;
    }

    private static Bonus Innate(Guid id, PropertyType type, int value) => new()
    {
        Property = new Property(id, type),
        Application = BonusApplication.Property,
        Origin = BonusOrigin.Innate,
        Type = BonusType.Buff,
        Value = value
    };
}
