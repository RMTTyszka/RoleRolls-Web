using System.Text.Json;
using RoleRollsPocketEdition.Attacks.Maneuvers;
using RoleRollsPocketEdition.Attacks.Services;
using RoleRollsPocketEdition.Bonuses;
using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.Itens;
using RoleRollsPocketEdition.Itens.Configurations;
using RoleRollsPocketEdition.Itens.Templates;
using RoleRollsPocketEdition.Rolls.Commands;
using RoleRollsPocketEdition.Rolls.Entities;
using RoleRollsPocketEdition.Rolls.Services;
using Xunit.Abstractions;

namespace RoleRollsPocketEdition.Creatures.Entities;

public partial class Creature
{
    public BasicAttackResult BasicAttack(Creature target, BasicAttackCommand input, IDiceRoller diceRoller,
        ITestOutputHelper? testOutputHelper = null)
    {
        var weapon = GetAttackWeapon(input.WeaponSlot, input.UnarmedCategory);
        var weaponTemplate = (WeaponTemplate?)weapon.Template;
        var weaponCategory = weaponTemplate?.Category ?? WeaponCategory.Light;
        var isRanged = weaponTemplate?.IsRanged ?? false;
        var gripStats = GripTypeDefinition.Stats[Equipment.GetAttackGripType(weapon)];
        var weaponLevelBonus = weapon.LevelBonus;

        var hitValue = GetHitValue(input.ItemConfiguration, weaponCategory, isRanged);
        var defenseId = input.ResolvedDefenseId;
        var defenseValue = GetDefenseValue(target, defenseId);
        var hitModifiers = GetRollModifiers(BonusApplication.Hit)
            .Combine(input.HitModifiers)
            .Combine(RollModifiers.FromDice(input.Advantage));
        // Maneuvers change evasion only, so they do not protect the other defenses.
        var evasionModifiers = IsEvasionDefense(target, defenseId, input.ItemConfiguration)
            ? target.GetRollModifiers(BonusApplication.Evasion).Combine(input.TargetEvasionModifiers)
            : default;
        var diceCount = Math.Max(0, hitValue.Total + hitModifiers.Dice);
        var levelDifferenceBonus = GetLevelDifferenceBonusAgainst(target);
        var hitBonus = hitValue.Total + gripStats.Hit + hitModifiers.Value + levelDifferenceBonus +
                       weaponLevelBonus;

        var armorCategory = target.Equipment.ArmorCategory;
        var luck = input.Luck;
        luck -= target.GetEvasionLuck();
        luck += ResolveWeaponVsArmorLuck(weapon, armorCategory);
        var difficulty = gripStats.AttackDifficult;
        var complexity = defenseValue + evasionModifiers.Value;

        var rollCommand = new RollDiceCommand(
            propertyValue: diceCount + Math.Abs(evasionModifiers.Dice),
            advantage: 0,
            bonus: hitBonus,
            difficulty: difficulty,
            complexity: complexity,
            predefinedRolls: [],
            luck: luck);

        var roll = new Roll();
        roll.Process(rollCommand, diceRoller, 20);

        var rolledValues = JsonSerializer.Deserialize<List<int>>(roll.RolledDices) ?? new List<int>();

        // The mirror of an evasion roll: the target's extra dice are rolled here and then taken away from the
        // attacker, the highest ones for an evasion advantage and the lowest ones for a disadvantage.
        var keptValues = KeepDice(rolledValues, diceCount, keepLowest: evasionModifiers.Dice > 0);

        var successes = keptValues
            .Select(total => total - complexity)
            .Where(over => over >= 0)
            .OrderByDescending(over => over)
            .ToList();

        var damageBonusPerHit = GetDamageBonusPerHit(gripStats);

        var result = ResolveSuccessfulAttack(
            target,
            weapon,
            input,
            successes,
            armorCategory,
            damageBonusPerHit,
            difficulty);

        result.WeaponSlot = input.WeaponSlot;
        result.DefenseId = defenseId;
        result.Complexity = complexity;
        result.Difficulty = difficulty;
        result.NumberOfSuccesses = successes.Count;
        result.NumberOfRollSuccesses = successes.Count / difficulty;
        result.Bonus = hitBonus;
        result.Luck = luck;
        result.Advantage = hitModifiers.Dice;
        result.RolledDices = roll.RolledDices;
        return result;
    }

    public bool UsesRangedWeapon(EquipableSlot slot) =>
        Equipment.GetAttackWeapon(slot)?.Template is WeaponTemplate { IsRanged: true };

    /// <summary>The weights an unarmed attacker can choose to fight as.</summary>
    public static bool IsUnarmedCategory(WeaponCategory? category) =>
        category is WeaponCategory.Light or WeaponCategory.Medium or WeaponCategory.Heavy;

    private ItemInstance GetAttackWeapon(EquipableSlot slot, WeaponCategory? unarmedCategory)
    {
        var weapon = Equipment.GetAttackWeapon(slot);
        if (weapon is not null)
        {
            return weapon;
        }

        if (!IsUnarmedCategory(unarmedCategory))
        {
            throw new UnarmedGripException();
        }

        return new ItemInstance
        {
            Template = new WeaponTemplate
            {
                Category = unarmedCategory!.Value,
                DamageType = WeaponDamageType.Bludgeoning
            }
        };
    }

    private PropertyValue GetHitValue(ItemConfiguration itemConfiguration, WeaponCategory category, bool isRanged)
    {
        var property = itemConfiguration.GetWeaponHitProperty(category, isRanged);
        return GetPropertyValue(new PropertyInput(property));
    }

    private int GetDamageBonusPerHit(GripTypeStats gripStats) =>
        gripStats.BaseBonusDamage * Level + gripStats.Damage;

    private int GetLevelDifferenceBonusAgainst(Creature target) => Level - target.Level;

    private int GetDefenseValue(Creature target, Guid defenseId) => target.DefenseValue(defenseId);

    public RollModifiers GetRollModifiers(BonusApplication application) => RollModifiers.From(Bonuses, application);

    private static bool IsEvasionDefense(Creature target, Guid defenseId, ItemConfiguration itemConfiguration) =>
        target.Defenses.Any(defense =>
            (defense.Id == defenseId || defense.DefenseTemplateId == defenseId) &&
            (defense.Id == itemConfiguration.ArmorDefense1 ||
             defense.DefenseTemplateId == itemConfiguration.ArmorDefense1));

    private static List<int> KeepDice(List<int> results, int count, bool keepLowest) =>
        results.Count <= count
            ? results
            : (keepLowest ? results.OrderBy(value => value) : results.OrderByDescending(value => value))
            .Take(count)
            .ToList();

    private int ResolveWeaponVsArmorLuck(ItemInstance weapon, ArmorCategory armorCategory)
    {
        switch (weapon.WeaponTemplate.Category)
        {
            case WeaponCategory.None:
                break;
            case WeaponCategory.Light:
                if (armorCategory is ArmorCategory.Light)
                {
                    return 1;
                }

                if (armorCategory is ArmorCategory.Heavy)
                {
                    return -1;
                }

                break;
            case WeaponCategory.Heavy:
                if (armorCategory is ArmorCategory.Heavy)
                {
                    return 1;
                }

                if (armorCategory is ArmorCategory.Light)
                {
                    return -1;
                }

                break;
            case WeaponCategory.Medium:
                if (armorCategory is ArmorCategory.Medium)
                {
                    return 1;
                }

                break;
            case WeaponCategory.LightShield:
            case WeaponCategory.MediumShield:
            case WeaponCategory.HeavyShield:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        return 0;
    }

    private BasicAttackResult ResolveSuccessfulAttack(
        Creature target,
        ItemInstance weapon,
        BasicAttackCommand input,
        List<int> successes,
        ArmorCategory targetArmorCategory,
        int damageBonusPerHit,
        int difficulty)
    {
        var hits = successes.Count / difficulty;
        var blockProperty = input.ItemConfiguration.BlockProperty;
        var blockPropertyValue = blockProperty != null
            ? target.GetPropertyValue(new PropertyInput(blockProperty))
            : new PropertyValue();
        var block = ArmorDefinition.TotalBlock(targetArmorCategory, target.Level) +
                    blockPropertyValue.Total;

        var totalDamage = 0;
        for (var i = 0; i < hits; i++)
        {
            var chunkDamage = successes.Skip(i * difficulty)
                .Take(difficulty)
                .Sum();

            var damage = Math.Max(chunkDamage + damageBonusPerHit - block, 1);

            totalDamage += damage;
            ApplyBasicAttackDamage(target, damage, input.VitalityId);
        }

        var success = hits > 0;
        return new BasicAttackResult
        {
            Attacker = this,
            Target = target,
            TotalDamage = totalDamage,
            Weapon = weapon,
            Success = success,
            Block = block,
            DamageBonus = damageBonusPerHit
        };
    }
}
