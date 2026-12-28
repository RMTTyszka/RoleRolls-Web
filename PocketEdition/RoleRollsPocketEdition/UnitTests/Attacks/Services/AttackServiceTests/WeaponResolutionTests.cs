using FluentAssertions;
using RoleRollsPocketEdition.Attacks.Services;
using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.Creatures.Entities;
using RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates;
using RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates.Attributes;
using RoleRollsPocketEdition.Itens;
using RoleRollsPocketEdition.Itens.Configurations;
using RoleRollsPocketEdition.Itens.Templates;
using RoleRollsPocketEdition.Rolls.Services;
using RoleRollsPocketEdition.UnitTests.Core;
using Xunit;

namespace RoleRollsPocketEdition.UnitTests.Attacks.Services.AttackServiceTests;

public class WeaponResolutionTests
{
    private static readonly WeaponCategory[] Weapons =
        [WeaponCategory.Light, WeaponCategory.Medium, WeaponCategory.Heavy];

    private static readonly ArmorCategory[] Armors =
        [ArmorCategory.Light, ArmorCategory.Medium, ArmorCategory.Heavy];

    [Theory(DisplayName = "Propriedade de dano configurada soma no dano de cada acerto")]
    [InlineData(false)]
    [InlineData(true)]
    public void ConfiguredDamagePropertyIsAddedToEachHit(bool isRanged)
    {
        var strength = new Property(LandOfHeroesAttributes.AttributeIds[LandOfHeroesAttribute.Strength]);
        var configured = CopyLandOfHeroesConfiguration();
        if (isRanged)
        {
            configured.RangedMediumWeaponDamageProperty = strength;
        }
        else
        {
            configured.MeleeMediumWeaponDamageProperty = strength;
        }

        var baseline = Attack(CopyLandOfHeroesConfiguration(), WeaponCategory.Medium, isRanged);
        var result = Attack(configured, WeaponCategory.Medium, isRanged);
        var evade = Evade(configured, WeaponCategory.Medium, isRanged);

        var hits = baseline.NumberOfRollSuccesses;
        hits.Should().BeGreaterThan(0);
        result.DamageBonus.Should().Be(baseline.DamageBonus + 3);
        result.TotalDamage.Should().Be(baseline.TotalDamage + 3 * hits);
        evade.DamageBonus.Should().Be(result.DamageBonus);
    }

    [Theory(DisplayName = "Arma à distância usa a especialidade à distância da própria categoria")]
    [InlineData(WeaponCategory.Light, LandOfHeroesMinorSkill.RangedLightWeapon)]
    [InlineData(WeaponCategory.Medium, LandOfHeroesMinorSkill.RangedMediumWeapon)]
    [InlineData(WeaponCategory.Heavy, LandOfHeroesMinorSkill.RangedHeavyWeapon)]
    public void RangedWeaponUsesRangedSkill(WeaponCategory category, LandOfHeroesMinorSkill skill)
    {
        var configuration = LandOfHeroesTemplate.Template.ItemConfiguration;
        var attacker = BuildAttacker(category, isRanged: true, level: 1);
        attacker.SpecificSkills
            .Single(s => s.SpecificSkillTemplateId == LandOfHeroesTemplate.MinorSkillIds[skill])
            .Points = 3;
        var defender = BuildDefender(ArmorCategory.Medium, 1);

        var attack = attacker.BasicAttack(defender, AttackCommand(configuration), new FixedDiceRoller(20));
        var evade = defender.Evade(attacker, EvadeCommand(configuration), new FixedDiceRoller(20));

        attack.RolledDices.Split(',').Should().HaveCount(6);
        evade.BaseDice.Should().Be(6);
    }

    [Fact(DisplayName = "Sem propriedade à distância configurada, usa a de corpo a corpo da categoria")]
    public void RangedFallsBackToMeleeHitProperty()
    {
        var melee = new Property(Guid.NewGuid(), PropertyType.MinorSkill);
        var configuration = new ItemConfiguration { MeleeHeavyWeaponHitProperty = melee };

        configuration.GetWeaponHitProperty(WeaponCategory.Heavy, isRanged: true).Should().BeSameAs(melee);
    }

    [Theory(DisplayName = "Ataque sem arma principal funciona e não depende de já ter equipado arma")]
    [InlineData(true)]
    [InlineData(false)]
    public void UnarmedAttackUsesMediumGrip(bool unequippedBefore)
    {
        var configuration = LandOfHeroesTemplate.Template.ItemConfiguration;
        var attacker = new BaseCreature(LandOfHeroesTemplate.Template, "attacker").Creature;
        attacker.Equipment.Creature = attacker;
        if (unequippedBefore)
        {
            attacker.Unequip(EquipableSlot.MainHand);
            attacker.Equipment.GripType.Should().Be(GripType.None);
        }
        else
        {
            attacker.Equipment = new Equipment { Creature = attacker };
        }

        var defender = BuildDefender(ArmorCategory.Medium, 1);

        var attack = attacker.BasicAttack(defender, AttackCommand(configuration), new FixedDiceRoller(15));
        var evade = defender.Evade(attacker, EvadeCommand(configuration), new FixedDiceRoller(1));

        attack.Success.Should().BeTrue();
        attack.Difficulty.Should().Be(2);
        attack.DamageBonus.Should().Be(5);
        evade.NumberOfHits.Should().Be(2);
    }

    [Fact(DisplayName = "Só com arma secundária, o ataque usa a empunhadura dela")]
    public void OffHandOnlyAttackUsesItsOwnGrip()
    {
        var attacker = new BaseCreature(LandOfHeroesTemplate.Template, "attacker")
            .WithWeapon(WeaponCategory.Light, EquipableSlot.OffHand, 1)
            .Creature;
        attacker.Equipment.Creature = attacker;
        attacker.Unequip(EquipableSlot.MainHand);
        var command = AttackCommand(LandOfHeroesTemplate.Template.ItemConfiguration);
        command.WeaponSlot = EquipableSlot.OffHand;

        var attack = attacker.BasicAttack(BuildDefender(ArmorCategory.Medium, 1), command, new FixedDiceRoller(15));

        attack.Difficulty.Should().Be(1);
        attack.DamageBonus.Should().Be(3);
    }

    [Fact(DisplayName = "Land of Heroes: à distância e corpo a corpo têm o mesmo balanceamento em todos os níveis")]
    public void RangedMatchesMeleeAcrossCategoriesAndLevels()
    {
        var configuration = LandOfHeroesTemplate.Template.ItemConfiguration;

        foreach (var level in Enumerable.Range(1, 20))
        foreach (var weapon in Weapons)
        foreach (var armor in Armors)
        {
            var seed = level * 100 + (int)weapon * 10 + (int)armor;
            var melee = TotalDamage(configuration, weapon, false, armor, level, seed);
            var ranged = TotalDamage(configuration, weapon, true, armor, level, seed);

            ranged.Should().Be(melee, $"arma {weapon}, armadura {armor}, nível {level}");
        }
    }

    [Fact(DisplayName = "Land of Heroes: bônus de dano segue só empunhadura e nível, como no livro")]
    public void LandOfHeroesDamageBonusComesOnlyFromGripAndLevel()
    {
        var configuration = LandOfHeroesTemplate.Template.ItemConfiguration;

        foreach (var level in Enumerable.Range(1, 20))
        foreach (var weapon in Weapons)
        foreach (var isRanged in new[] { false, true })
        {
            var attacker = BuildAttacker(weapon, isRanged, level);
            var grip = GripTypeDefinition.Stats[attacker.Equipment.GripType];

            var result = attacker.BasicAttack(BuildDefender(ArmorCategory.Medium, level),
                AttackCommand(configuration), new FixedDiceRoller(10));

            result.DamageBonus.Should().Be(grip.Damage + grip.BaseBonusDamage * level);
        }
    }

    private static int TotalDamage(ItemConfiguration configuration, WeaponCategory weapon, bool isRanged,
        ArmorCategory armor, int level, int seed)
    {
        var attacker = BuildAttacker(weapon, isRanged, level);
        var defender = BuildDefender(armor, level);
        var roller = new SeededDiceRoller(seed);
        return Enumerable.Range(0, 20)
            .Sum(_ => attacker.BasicAttack(defender, AttackCommand(configuration), roller).TotalDamage);
    }

    private static BasicAttackResult Attack(ItemConfiguration configuration, WeaponCategory weapon, bool isRanged) =>
        BuildAttacker(weapon, isRanged, 1).BasicAttack(BuildDefender(ArmorCategory.Medium, 1),
            AttackCommand(configuration), new FixedDiceRoller(20));

    private static EvadeResult Evade(ItemConfiguration configuration, WeaponCategory weapon, bool isRanged) =>
        BuildDefender(ArmorCategory.Medium, 1).Evade(BuildAttacker(weapon, isRanged, 1),
            EvadeCommand(configuration), new FixedDiceRoller(1));

    private static ItemConfiguration CopyLandOfHeroesConfiguration() =>
        new(LandOfHeroesTemplate.Template,
            ItemConfigurationModel.FromConfiguration(LandOfHeroesTemplate.Template.ItemConfiguration));

    private static Creature BuildAttacker(WeaponCategory weapon, bool isRanged, int level)
    {
        var attacker = new BaseCreature(LandOfHeroesTemplate.Template, "attacker")
            .WithLevel(level)
            .WithWeapon(weapon, EquipableSlot.MainHand, level)
            .Creature;
        attacker.Equipment.MainHand!.WeaponTemplate!.IsRanged = isRanged;
        return attacker;
    }

    private static Creature BuildDefender(ArmorCategory armor, int level) =>
        new BaseCreature(LandOfHeroesTemplate.Template, "defender")
            .WithLevel(level)
            .WithArmor(armor, level)
            .Creature;

    private static BasicAttackCommand AttackCommand(ItemConfiguration configuration) =>
        new() { WeaponSlot = EquipableSlot.MainHand, ItemConfiguration = configuration };

    private static EvadeCommand EvadeCommand(ItemConfiguration configuration) =>
        new() { WeaponSlot = EquipableSlot.MainHand, ItemConfiguration = configuration };

    private sealed class FixedDiceRoller(int value) : IDiceRoller
    {
        public int Roll(int size) => value;
        public int[] RollMany(int size, int times) => Enumerable.Repeat(value, times).ToArray();
    }

    private sealed class SeededDiceRoller(int seed) : IDiceRoller
    {
        private readonly Random _random = new(seed);
        public int Roll(int size) => _random.Next(1, size + 1);
        public int[] RollMany(int size, int times) => Enumerable.Range(0, times).Select(_ => Roll(size)).ToArray();
    }
}
