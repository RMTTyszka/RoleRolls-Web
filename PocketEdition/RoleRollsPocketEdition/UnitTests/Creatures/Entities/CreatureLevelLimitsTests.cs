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
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(8, 2)]
    [InlineData(9, 3)]
    [InlineData(14, 3)]
    [InlineData(15, 4)]
    [InlineData(20, 4)]
    public void SpecificSkillCapRisesAtThreeNineAndFifteen(int level, int cap)
    {
        var creature = NewCreature();
        creature.Level = level;

        creature.MaxPointsPerSpecificSkill.Should().Be(cap);
    }

    [Theory]
    [InlineData(3, 1, 1)]
    [InlineData(4, 1, 2)]
    [InlineData(4, 2, 2)]
    [InlineData(4, 3, 4)]
    [InlineData(11, 1, 4)]
    [InlineData(11, 9, 12)]
    [InlineData(11, 20, 16)]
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

    [Theory]
    [InlineData(1, CreatureUpdateValidation.Ok)]
    [InlineData(2, CreatureUpdateValidation.SkillPointsGreaterThanAllowed)]
    public void UpdateHoldsEachSpecificSkillToTheCap(int points, CreatureUpdateValidation expected)
    {
        var creature = NewCreature();
        var model = new CreatureModel(creature);
        model.Skills.First(s => s.SpecificSkills.Count == 4).SpecificSkills[0].Points = points;

        creature.Update(model).Validation.Should().Be(expected);
    }

    [Fact]
    public void UpdateRejectsSpendingMoreThanTheSkillPool()
    {
        var creature = NewCreature();
        var model = new CreatureModel(creature);
        var skill = model.Skills.First(s => s.SpecificSkills.Count == 4);
        // Pool is 2 at level 1; the other skills' unused points do not count.
        skill.SpecificSkills[0].Points = 1;
        skill.SpecificSkills[1].Points = 1;
        skill.SpecificSkills[2].Points = 1;

        creature.Update(model).Validation.Should().Be(CreatureUpdateValidation.SkillPointsGreaterThanAllowed);
    }

    [Fact]
    public void LevelUpRaisesLevelAndLimits()
    {
        var creature = NewCreature();
        creature.Level = 2;
        var pool = creature.TotalSkillsPointsLimit;

        creature.LevelUp().Validation.Should().Be(CreatureUpdateValidation.Ok);

        creature.Level.Should().Be(3);
        creature.MaxPointsPerSpecificSkill.Should().Be(2);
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

    [Theory]
    [InlineData(1, 12)]
    [InlineData(5, 12)]
    [InlineData(6, 14)]
    [InlineData(12, 16)]
    [InlineData(18, 18)]
    public void CreaturesGainTwoAttributePointsAtSixTwelveAndEighteen(int level, int limit)
    {
        var creature = NewCreature();
        creature.Level = level;

        creature.AttributePointsLimit.Should().Be(limit);
    }

    [Fact]
    public void MonstersFollowTheSameAttributeBudget()
    {
        var creature = NewCreature();
        creature.Category = CreatureCategory.Monster;

        creature.AttributePointsLimit.Should().Be(12);
    }

    [Theory]
    [InlineData(2, CreatureUpdateValidation.Ok)]
    [InlineData(3, CreatureUpdateValidation.AttributePointsGreaterThanAllowed)]
    public void UpdateHoldsTheCreatureToTheAttributeBudget(int raised, CreatureUpdateValidation expected)
    {
        var creature = NewCreature();
        creature.Level = 6;
        foreach (var attribute in creature.Attributes)
        {
            attribute.Points = 2;
        }

        var model = new CreatureModel(creature);
        for (var i = 0; i < raised; i++)
        {
            model.Attributes[i].Value = 3;
        }

        creature.Update(model).Validation.Should().Be(expected);
    }

    [Fact]
    public void UpdateAllowsMovingPointsWhileAlreadyOverTheBudget()
    {
        var creature = NewCreature();
        var model = new CreatureModel(creature);
        model.Attributes[0].Value = 2;

        creature.Update(model).Validation.Should().Be(CreatureUpdateValidation.Ok);
    }

    [Fact]
    public void ACopyKeepsLevelAndPointsAboveTheLimits()
    {
        var source = NewCreature();
        source.Level = 6;
        foreach (var attribute in source.Attributes)
        {
            attribute.Points = 4;
        }

        var model = new CreatureModel(source);
        var copy = NewCreature();
        copy.CopyProgression(model);

        copy.Update(model).Validation.Should().Be(CreatureUpdateValidation.Ok);
        copy.Level.Should().Be(6);
        copy.Attributes.Should().OnlyContain(attribute => attribute.Points == 4);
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
