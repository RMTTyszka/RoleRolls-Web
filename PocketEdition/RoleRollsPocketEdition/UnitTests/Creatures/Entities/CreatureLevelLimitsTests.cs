using FluentAssertions;
using RoleRollsPocketEdition.Creatures;
using RoleRollsPocketEdition.Creatures.Entities;
using RoleRollsPocketEdition.Creatures.Models;
using RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates;
using RoleRollsPocketEdition.UnitTests.Core;
using Xunit;

namespace RoleRollsPocketEdition.UnitTests.Creatures.Entities;

public class CreatureLevelLimitsTests
{
    [Theory]
    [InlineData(1, 3)]
    [InlineData(5, 3)]
    [InlineData(6, 4)]
    [InlineData(12, 5)]
    [InlineData(18, 6)]
    public void AttributeCapFollowsTheRulebook(int level, int cap)
    {
        var creature = NewCreature();
        creature.Level = level;

        creature.MaxAttributePoints.Should().Be(cap);
    }

    [Theory]
    [InlineData(4, 1, 6)]
    [InlineData(4, 2, 8)]
    [InlineData(11, 1, 13)]
    [InlineData(11, 3, 21)]
    public void SkillPoolGrowsWithLevel(int specificSkills, int level, int pool)
    {
        var skill = new Skill
        {
            SpecificSkills = Enumerable.Range(0, specificSkills).Select(_ => new SpecificSkill()).ToList()
        };

        skill.PointsLimit(level).Should().Be(pool);
    }

    [Fact]
    public void UpdateRejectsRaisingAnAttributeAboveTheCap()
    {
        var creature = NewCreature();
        var model = new CreatureModel(creature);
        model.Attributes[0].Value = 4;

        creature.Update(model).Validation.Should()
            .Be(CreatureUpdateValidation.AttributePointsGreaterThanAllowed);
    }

    [Fact]
    public void UpdateKeepsAnAttributeAlreadyAboveTheCap()
    {
        var creature = NewCreature();
        var attribute = creature.Attributes.First();
        attribute.Points = 4;

        creature.Update(new CreatureModel(creature)).Validation.Should().Be(CreatureUpdateValidation.Ok);
        attribute.Points.Should().Be(4);
    }

    [Fact]
    public void UpdateRejectsSpendingMoreThanTheSkillPool()
    {
        var creature = NewCreature();
        var model = new CreatureModel(creature);
        var skill = model.Skills.First(s => s.SpecificSkills.Count == 4);
        // Pool is 6 at level 1; the other skills' unused points do not count.
        skill.SpecificSkills[0].Points = 3;
        skill.SpecificSkills[1].Points = 3;
        skill.SpecificSkills[2].Points = 1;

        creature.Update(model).Validation.Should().Be(CreatureUpdateValidation.SkillPointsGreaterThanAllowed);
    }

    [Fact]
    public void LevelUpRaisesLevelAndLimits()
    {
        var creature = NewCreature();
        var pool = creature.TotalSkillsPointsLimit;

        creature.LevelUp().Validation.Should().Be(CreatureUpdateValidation.Ok);

        creature.Level.Should().Be(2);
        creature.MaxPointsPerSpecificSkill.Should().Be(4);
        creature.TotalSkillsPointsLimit.Should().BeGreaterThan(pool);
    }

    [Fact]
    public void LevelUpKeepsTheDamageAlreadyTaken()
    {
        var creature = NewCreature();
        creature.FullRestore();
        foreach (var vitality in creature.Vitalities)
        {
            vitality.Value -= 1;
        }

        creature.LevelUp();

        creature.Vitalities.Should().OnlyContain(vitality => vitality.Value == vitality.MaxValue - 1);
    }

    [Fact]
    public void LevelUpStopsAtTheMaximumLevel()
    {
        var creature = NewCreature();
        creature.Level = Creature.MaxLevel;

        creature.LevelUp().Validation.Should().Be(CreatureUpdateValidation.LevelGreaterThanAllowed);
        creature.Level.Should().Be(Creature.MaxLevel);
    }

    private static Creature NewCreature()
    {
        var creature = new BaseCreature(LandOfHeroesTemplate.Template, "limits").Creature;
        foreach (var specific in creature.SpecificSkills)
        {
            specific.Points = 0;
        }

        return creature;
    }
}
