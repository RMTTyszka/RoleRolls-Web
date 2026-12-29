using FluentAssertions;
using RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates;
using RoleRollsPocketEdition.Templates.Entities;
using RoleRollsPocketEdition.UnitTests.Core;
using Xunit;

namespace RoleRollsPocketEdition.UnitTests.Creatures.Entities;

public class CreatureFormulaTests
{
    [Theory]
    [InlineData(1, 2)]
    [InlineData(6, 3)]
    [InlineData(12, 4)]
    public void Mana_ShouldUseLevelBasedFormula(int level, int expectedMana)
    {
        var creature = new BaseCreature(LandOfHeroesTemplate.Template, "").WithLevel(level).Creature;
        var mana = creature.Vitalities.Single(v =>
            v.VitalityTemplateId == LandOfHeroesTemplate.VitalityIds[LandOfHeroesVitality.Mana]);

        mana.MaxValue.Should().Be(expectedMana);
    }

    [Theory]
    [InlineData(1, 34)]
    [InlineData(5, 78)]
    [InlineData(10, 152)]
    [InlineData(15, 274)]
    [InlineData(20, 388)]
    public void LifeAndMoral_ShouldMatchTheTotalsPerLevel(int level, int expectedTotal)
    {
        // BaseCreature keeps Vigor and Intuition at the ceiling of the level.
        var creature = new BaseCreature(LandOfHeroesTemplate.Template, "").WithLevel(level).Creature;

        creature.Vitalities
            .Where(v => v.VitalityTemplate!.BasicAttackOrder is > 0)
            .Sum(v => v.MaxValue)
            .Should().Be(expectedTotal);
    }

    [Theory]
    [InlineData("5 / 2", 2)]
    [InlineData("3 / 2", 1)]
    [InlineData("-6 / 5", -2)]
    public void ApplyFormula_ShouldRoundFractionalResultsDown(string formula, int expectedValue)
    {
        var creature = new BaseCreature(LandOfHeroesTemplate.Template, "").Creature;
        var formulaTokens = new[]
        {
            new FormulaToken
            {
                Type = FormulaTokenType.Manual,
                ManualValue = formula
            }
        };

        creature.ApplyFormula(string.Empty, formulaTokens).Should().Be(expectedValue);
    }
}
