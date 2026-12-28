using FluentAssertions;
using NSubstitute;
using RoleRollsPocketEdition.Attacks.Services;
using RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates;
using RoleRollsPocketEdition.Itens;
using RoleRollsPocketEdition.Rolls.Services;
using RoleRollsPocketEdition.UnitTests.Core;
using Xunit;

namespace RoleRollsPocketEdition.UnitTests.Attacks.Services.AttackServiceTests;

public class EvadeTests
{
    // Anula o Azar do defensor em média × média, para o teste isolar outra regra.
    private const int NeutralLuck = 1;

    [Fact]
    public void EvadeUsesAttackersHitValueForBaseDiceAndDifficulty()
    {
        var template = LandOfHeroesTemplate.Template;
        var attacker = new BaseCreature(template, "attacker").Creature;
        var defender = new BaseCreature(template, "defender").Creature;
        attacker.Level = 3;
        attacker.Equipment.GetItem(EquipableSlot.MainHand)!.Level = 4;
        attacker.SpecificSkills.Single(skill =>
                skill.SpecificSkillTemplateId == LandOfHeroesTemplate.MinorSkillIds[LandOfHeroesMinorSkill.MeleeMediumWeapon])
            .Points = 2;

        var command = new EvadeCommand
        {
            WeaponSlot = EquipableSlot.MainHand,
            ItemConfiguration = template.ItemConfiguration
        };

        var diceRoller = Substitute.For<IDiceRoller>();
        diceRoller.Roll(20).Returns(20, 20, 20, 20, 20);

        var result = defender.Evade(attacker, command, diceRoller);

        result.BaseDice.Should().Be(5);
        result.Difficulty.Should().Be(19);
        result.EvadeBonus.Should().Be(4);
        result.Success.Should().BeTrue();
        result.Excesses.Should().BeEmpty();
    }

    [Fact]
    public void EvadeBuildsMediumWeaponDamageFromFailures()
    {
        var template = LandOfHeroesTemplate.Template;
        var attacker = new BaseCreature(template, "attacker").Creature;
        var defender = new BaseCreature(template, "defender").Creature;
        var command = new EvadeCommand
        {
            WeaponSlot = EquipableSlot.MainHand,
            ItemConfiguration = template.ItemConfiguration,
            Luck = NeutralLuck
        };
        var moral = defender.Vitalities.Single(vitality =>
            vitality.VitalityTemplateId == LandOfHeroesTemplate.VitalityIds[LandOfHeroesVitality.Moral]);
        var life = defender.Vitalities.Single(vitality =>
            vitality.VitalityTemplateId == LandOfHeroesTemplate.VitalityIds[LandOfHeroesVitality.Life]);
        moral.Value = 1;
        var diceRoller = Substitute.For<IDiceRoller>();
        diceRoller.Roll(20).Returns(20, 9, 2, 1);

        var result = defender.Evade(attacker, command, diceRoller);

        result.KeptResults.Should().Equal(24, 13, 6, 5);
        result.Excesses.Should().Equal(9, 8, 1);
        result.NumberOfHits.Should().Be(1);
        result.Block.Should().Be(9);
        result.DamageBonus.Should().Be(5);
        result.TotalDamage.Should().Be(13);
        result.Success.Should().BeFalse();
        result.VitalityDamage.Select(damage => (damage.Vitality, damage.Value)).Should().Equal(("Moral", 1), ("Life", 12));
        moral.Value.Should().Be(0);
        life.Value.Should().Be(life.MaxValue - 12);
    }

    [Fact]
    public void EvadeTreatsTieAsAnAttackSuccess()
    {
        var template = LandOfHeroesTemplate.Template;
        var attacker = new BaseCreature(template, "attacker").Creature;
        var defender = new BaseCreature(template, "defender").Creature;
        var diceRoller = Substitute.For<IDiceRoller>();
        diceRoller.Roll(20).Returns(20, 20, 10, 10);

        var result = defender.Evade(attacker, new EvadeCommand
        {
            WeaponSlot = EquipableSlot.MainHand,
            ItemConfiguration = template.ItemConfiguration,
            Luck = NeutralLuck
        }, diceRoller);

        result.Difficulty.Should().Be(14);
        result.EvadeBonus.Should().Be(4);
        result.KeptResults.Should().Equal(24, 24, 14, 14);
        result.Excesses.Should().Equal(0, 0);
        result.NumberOfHits.Should().Be(1);
        result.TotalDamage.Should().Be(1);
        result.Success.Should().BeFalse();
    }

    [Theory]
    [InlineData(WeaponCategory.Light, ArmorCategory.Light, -1)]
    [InlineData(WeaponCategory.Light, ArmorCategory.Heavy, 1)]
    [InlineData(WeaponCategory.Heavy, ArmorCategory.Light, 1)]
    [InlineData(WeaponCategory.Heavy, ArmorCategory.Heavy, -1)]
    [InlineData(WeaponCategory.Medium, ArmorCategory.Light, 0)]
    [InlineData(WeaponCategory.Medium, ArmorCategory.Medium, -1)]
    [InlineData(WeaponCategory.Medium, ArmorCategory.Heavy, 0)]
    public void EvadeInvertsTheAttackersWeaponArmorLuck(
        WeaponCategory weaponCategory,
        ArmorCategory armorCategory,
        int expectedLuck)
    {
        var template = LandOfHeroesTemplate.Template;
        var attacker = new BaseCreature(template, "attacker")
            .WithWeapon(weaponCategory, EquipableSlot.MainHand, level: 1)
            .Creature;
        var defender = new BaseCreature(template, "defender")
            .WithArmor(armorCategory, level: 1)
            .Creature;
        var diceRoller = Substitute.For<IDiceRoller>();
        diceRoller.Roll(20).Returns(10);

        var result = defender.Evade(attacker, new EvadeCommand
        {
            WeaponSlot = EquipableSlot.MainHand,
            ItemConfiguration = template.ItemConfiguration
        }, diceRoller);

        result.Luck.Should().Be(expectedLuck);
    }

    [Theory]
    [InlineData(WeaponCategory.Light, 3)]
    [InlineData(WeaponCategory.Medium, 1)]
    [InlineData(WeaponCategory.Heavy, 1)]
    public void EvadeGroupsExcessesByTheAttackersWeaponComplexity(WeaponCategory weaponCategory, int expectedHits)
    {
        var template = LandOfHeroesTemplate.Template;
        var attacker = new BaseCreature(template, "attacker")
            .WithWeapon(weaponCategory, EquipableSlot.MainHand, level: 1)
            .Creature;
        var defender = new BaseCreature(template, "defender").Creature;
        var diceRoller = Substitute.For<IDiceRoller>();
        diceRoller.Roll(20).Returns(1, 2, 3, 20);

        var result = defender.Evade(attacker, new EvadeCommand
        {
            WeaponSlot = EquipableSlot.MainHand,
            ItemConfiguration = template.ItemConfiguration
        }, diceRoller);

        result.Excesses.Should().HaveCount(3);
        result.NumberOfHits.Should().Be(expectedHits);
    }

    [Fact]
    public void EvadeAdvantageAddsDiceButKeepsOnlyTheBestBaseDiceResults()
    {
        var template = LandOfHeroesTemplate.Template;
        var attacker = new BaseCreature(template, "attacker").Creature;
        var defender = new BaseCreature(template, "defender").Creature;
        var command = new EvadeCommand
        {
            WeaponSlot = EquipableSlot.MainHand,
            ItemConfiguration = template.ItemConfiguration,
            Advantage = 2,
            Luck = NeutralLuck
        };
        var diceRoller = Substitute.For<IDiceRoller>();
        diceRoller.Roll(20).Returns(20, 1, 2, 3, 4, 5);

        var result = defender.Evade(attacker, command, diceRoller);

        result.BaseDice.Should().Be(4);
        result.Advantage.Should().Be(2);
        result.KeptResults.Should().Equal(24, 9, 8, 7);
    }

    [Fact]
    public void EvadeLuckKeepsTheUsualDirectionOfHighResults()
    {
        var template = LandOfHeroesTemplate.Template;
        var attacker = new BaseCreature(template, "attacker").Creature;
        var positiveLuckDefender = new BaseCreature(template, "positive").Creature;
        var negativeLuckDefender = new BaseCreature(template, "negative").Creature;
        var positiveLuckDice = Substitute.For<IDiceRoller>();
        positiveLuckDice.Roll(20).Returns(1, 10, 11, 12, 20);
        var negativeLuckDice = Substitute.For<IDiceRoller>();
        negativeLuckDice.Roll(20).Returns(20, 10, 11, 12, 1);

        var positiveLuckResult = positiveLuckDefender.Evade(attacker, new EvadeCommand
        {
            WeaponSlot = EquipableSlot.MainHand,
            ItemConfiguration = template.ItemConfiguration,
            Luck = NeutralLuck + 1
        }, positiveLuckDice);
        var negativeLuckResult = negativeLuckDefender.Evade(attacker, new EvadeCommand
        {
            WeaponSlot = EquipableSlot.MainHand,
            ItemConfiguration = template.ItemConfiguration,
            Luck = NeutralLuck - 1
        }, negativeLuckDice);

        positiveLuckResult.KeptResults.Should().Equal(24, 16, 15, 14);
        negativeLuckResult.KeptResults.Should().Equal(16, 15, 14, 5);
    }
}
