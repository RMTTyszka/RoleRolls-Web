using System.Text.Json;
using FluentAssertions;
using RoleRollsPocketEdition.Attacks.Maneuvers;
using RoleRollsPocketEdition.Attacks.Services;
using RoleRollsPocketEdition.Creatures.Entities;
using RoleRollsPocketEdition.DefaultUniverses.Global.CombatManeuvers;
using RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates;
using RoleRollsPocketEdition.Itens;
using RoleRollsPocketEdition.Powers.Entities;
using RoleRollsPocketEdition.Rolls.Services;
using RoleRollsPocketEdition.UnitTests.Core;
using Xunit;

namespace RoleRollsPocketEdition.UnitTests.Attacks.Services.AttackServiceTests;

public class CombatManeuverTests
{
    /// <summary>The values of the maneuver table in the rulebook.</summary>
    public static TheoryData<PowerTemplate, int, int, int, int> Book => new()
    {
        // maneuver, hit dice, own evasion dice, own evasion value, ally evasion dice
        { GlobalCombatManeuvers.OpenShot, 2, 0, 0, 0 },
        { GlobalCombatManeuvers.FullAttack, 1, -1, -1, 0 },
        { GlobalCombatManeuvers.PartialAttack, -1, 0, 0, 0 },
        { GlobalCombatManeuvers.CautiousAttack, -1, 1, 0, 0 },
        { GlobalCombatManeuvers.AuxiliarAttack, -3, 0, 0, 2 },
        { GlobalCombatManeuvers.FullCover, -3, 2, 2, 0 },
        { GlobalCombatManeuvers.CoverAlly, -1, 0, 0, 1 },
        { GlobalCombatManeuvers.FullCoverAlly, -3, 0, 0, 2 }
    };

    [Theory]
    [MemberData(nameof(Book))]
    public void ManeuversMatchTheRulebook(PowerTemplate maneuver, int hitDice, int evasionDice, int evasionValue,
        int allyEvasionDice)
    {
        maneuver.Hit().Dice.Should().Be(hitDice);
        maneuver.OwnEvasion().Dice.Should().Be(evasionDice);
        maneuver.OwnEvasion().Value.Should().Be(evasionValue);
        maneuver.AllyEvasion().Dice.Should().Be(allyEvasionDice);
    }

    [Fact]
    public void OnlyOpenShotNeedsARangedWeapon()
    {
        Book.Select(row => (PowerTemplate)row[0])
            .Where(maneuver => maneuver.RequiresRangedWeapon)
            .Select(maneuver => maneuver.Id)
            .Should().Equal(GlobalCombatManeuvers.OpenShot.Id);
    }

    [Fact]
    public void OnlyFullDefenseLastsThroughOtherAttacks()
    {
        Book.Select(row => (PowerTemplate)row[0])
            .Where(maneuver => maneuver.IsLasting())
            .Select(maneuver => maneuver.Id)
            .Should().Equal(GlobalCombatManeuvers.FullCover.Id);
    }

    [Fact]
    public void SpecialAttackRollsFewerDiceUnderAHitDisadvantage()
    {
        var attacker = Build("attacker", WeaponCategory.Medium);
        var target = Build("target", WeaponCategory.Medium);
        var skill = attacker.Skills.SelectMany(skill => skill.SpecificSkills).First();
        foreach (var specific in attacker.SpecificSkills)
        {
            specific.Points = 3;
        }

        SpecialAttackResult Roll(RollModifiers hit) => attacker.SpecialAttack(target, new SpecialAttackCommand
        {
            SpecialSkillId = skill.SpecificSkillTemplateId,
            DefenseId = LandOfHeroesTemplate.Template.ItemConfiguration.ArmorDefense1!.Value,
            HitModifiers = hit
        }, new ScriptedDice(10));

        var plain = Roll(default);
        var defending = Roll(GlobalCombatManeuvers.FullCover.Hit());

        var plainDice = JsonSerializer.Deserialize<List<int>>(plain.RolledDices)!.Count;
        plainDice.Should().BeGreaterThan(0);
        JsonSerializer.Deserialize<List<int>>(defending.RolledDices)!.Count.Should().Be(Math.Max(0, plainDice - 3));
    }

    [Fact]
    public void DiceGradesDoNotStackButBonusesDo()
    {
        var combined = new RollModifiers(Advantage: 1, Buff: 2).Combine(new RollModifiers(Advantage: 2, Buff: 1));

        combined.Should().Be(new RollModifiers(Advantage: 2, Buff: 3));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(-1)]
    public void HitDiceAreAddedOrRemovedFromTheAttack(int grade)
    {
        var attacker = Build("attacker", WeaponCategory.Medium);
        var target = Build("target", WeaponCategory.Medium);
        var plain = Attack(attacker, target, new ScriptedDice(10), default, default);

        var changed = Attack(attacker, target, new ScriptedDice(10), RollModifiers.FromDice(grade), default);

        Dice(changed).Should().HaveCount(Dice(plain).Count + grade);
    }

    [Fact]
    public void EvasionBonusRaisesTheDefenseOfTheTarget()
    {
        var attacker = Build("attacker", WeaponCategory.Medium);
        var target = Build("target", WeaponCategory.Medium);
        var plain = Attack(attacker, target, new ScriptedDice(10), default, default);

        var changed = Attack(attacker, target, new ScriptedDice(10), default, new RollModifiers(Buff: 2));

        changed.Complexity.Should().Be(plain.Complexity + 2);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(-1)]
    public void AttackAgainstEvasionDiceMirrorsTheEvadeRoll(int grade)
    {
        var random = new Random(7);
        var modifiers = RollModifiers.FromDice(grade);
        foreach (var category in new[] { WeaponCategory.Light, WeaponCategory.Medium, WeaponCategory.Heavy })
        {
            for (var sample = 0; sample < 300; sample++)
            {
                var attacker = Build("attacker", category);
                var target = Build("target", WeaponCategory.Medium);
                var rolls = Enumerable.Range(0, 20).Select(_ => random.Next(1, 21)).ToArray();

                var attack = Attack(attacker, target, new ScriptedDice(rolls), default, modifiers);
                target.FullRestore();
                // A defender's 1 is the attacker's 20.
                var evade = target.Evade(attacker, new EvadeCommand
                {
                    WeaponSlot = EquipableSlot.MainHand,
                    ItemConfiguration = LandOfHeroesTemplate.Template.ItemConfiguration,
                    EvasionModifiers = modifiers
                }, new ScriptedDice(rolls.Select(roll => 21 - roll).ToArray()));

                evade.TotalDamage.Should().Be(attack.TotalDamage);
            }
        }
    }

    private static Creature Build(string name, WeaponCategory weapon) =>
        new BaseCreature(LandOfHeroesTemplate.Template, name)
            .WithWeapon(weapon, EquipableSlot.MainHand, 1)
            .WithArmor(ArmorCategory.Medium, 1)
            .Creature;

    private static BasicAttackResult Attack(Creature attacker, Creature target, IDiceRoller dice, RollModifiers hit,
        RollModifiers evasion) =>
        attacker.BasicAttack(target, new BasicAttackCommand
        {
            WeaponSlot = EquipableSlot.MainHand,
            ItemConfiguration = LandOfHeroesTemplate.Template.ItemConfiguration,
            HitModifiers = hit,
            TargetEvasionModifiers = evasion
        }, dice);

    private static List<int> Dice(BasicAttackResult result) =>
        JsonSerializer.Deserialize<List<int>>(result.RolledDices)!;

    private sealed class ScriptedDice(params int[] rolls) : IDiceRoller
    {
        private int _next;

        public int Roll(int size) => rolls[_next++ % rolls.Length];

        public int[] RollMany(int size, int times) =>
            Enumerable.Range(0, times).Select(_ => Roll(size)).ToArray();
    }
}
