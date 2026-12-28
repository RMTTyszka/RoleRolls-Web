using System.Text.Json;
using RoleRollsPocketEdition.Attacks.Maneuvers;
using RoleRollsPocketEdition.Attacks.Services;
using RoleRollsPocketEdition.Bonuses;
using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.Creatures.Models;
using RoleRollsPocketEdition.Itens;
using RoleRollsPocketEdition.Itens.Configurations;
using RoleRollsPocketEdition.Itens.Templates;
using RoleRollsPocketEdition.Rolls.Services;

namespace RoleRollsPocketEdition.Creatures.Entities;

public partial class Creature
{
    // A tie hits the defender too, so this -1 makes a defender's roll match the normal attack exactly
    // (defender's 1 is the attacker's 20). Without it, players would be hit less when the monster attacks.
    private const int EvasionPenalty = 1;

    public EvadeResult Evade(Creature attacker, EvadeCommand input, IDiceRoller diceRoller)
    {
        var weapon = attacker.GetWeaponOrDefault(input.WeaponSlot);
        var weaponTemplate = (WeaponTemplate?)weapon.Template;
        var weaponCategory = weaponTemplate?.Category ?? WeaponCategory.Light;
        var isRanged = weaponTemplate?.IsRanged ?? false;
        var gripStats = GripTypeDefinition.Stats[attacker.Equipment.GetAttackGripType(weapon)];
        var hitValue = attacker.GetHitValue(input.ItemConfiguration, weaponCategory, isRanged);
        var hitModifiers = attacker.GetRollModifiers(BonusApplication.Hit).Combine(input.AttackerHitModifiers);
        var baseDice = Math.Max(0, hitValue.Total + hitModifiers.Dice);
        var offensiveBonus = hitValue.Total + gripStats.Hit + hitModifiers.Value +
                             attacker.GetLevelDifferenceBonusAgainst(this) + weapon.LevelBonus;
        var difficulty = 10 + offensiveBonus;

        var evadeProperty = input.ItemConfiguration.EvadeProperty ??
                            throw new InvalidOperationException("Evade property is not configured for this campaign.");
        var evadeValue = GetPropertyValue(new PropertyInput(evadeProperty));
        var chestArmor = Equipment.Chest;
        var armorCategory = Equipment.ArmorCategory;
        var armorEvasionBonus = chestArmor?.GetDefenseBonus1() ?? ArmorDefinition.DefenseBonus1(armorCategory);
        var armorLevelBonus = chestArmor?.LevelBonus ?? 0;
        var evasionModifiers = GetRollModifiers(BonusApplication.Evasion)
            .Combine(input.EvasionModifiers)
            .Combine(RollModifiers.FromDice(input.Advantage));
        var evadeBonus = evadeValue.Total + armorEvasionBonus + armorLevelBonus + evasionModifiers.Value -
                         EvasionPenalty;
        var luck = input.Luck - attacker.ResolveWeaponVsArmorLuck(weapon, armorCategory);

        // Extra evasion dice: an advantage keeps the best results, a disadvantage keeps the worst.
        var rawRolls = RollDefensiveDice(baseDice + Math.Abs(evasionModifiers.Dice), luck, diceRoller);
        var allResults = rawRolls.Select(roll => roll + evadeBonus).ToList();
        var keptResults = (evasionModifiers.Dice < 0
                ? allResults.OrderBy(result => result)
                : allResults.OrderByDescending(result => result))
            .Take(baseDice)
            .ToList();
        var excesses = keptResults
            .Where(result => result <= difficulty)
            .Select(result => difficulty - result)
            .OrderByDescending(excess => excess)
            .ToList();
        var hits = excesses.Count / gripStats.AttackDifficult;
        var blockProperty = input.ItemConfiguration.BlockProperty;
        var blockPropertyValue = blockProperty is null
            ? new PropertyValue()
            : GetPropertyValue(new PropertyInput(blockProperty));
        var block = ArmorDefinition.TotalBlock(armorCategory, Level) + blockPropertyValue.Total;
        var damageBonus = attacker.GetDamageBonusPerHit(input.ItemConfiguration, weaponCategory, isRanged, gripStats);
        var totalDamage = 0;
        var vitalityDamage = new List<CreatureTakeDamageResult>();

        for (var hitIndex = 0; hitIndex < hits; hitIndex++)
        {
            var chunkDamage = excesses
                .Skip(hitIndex * gripStats.AttackDifficult)
                .Take(gripStats.AttackDifficult)
                .Sum();
            var damage = Math.Max(chunkDamage + damageBonus - block, 1);

            totalDamage += damage;
            vitalityDamage.AddRange(ApplyBasicAttackDamage(this, damage, input.VitalityId));
        }

        return new EvadeResult
        {
            Attacker = attacker,
            Defender = this,
            Weapon = weapon,
            WeaponSlot = input.WeaponSlot,
            BaseDice = baseDice,
            Difficulty = difficulty,
            EvadeBonus = evadeBonus,
            Luck = luck,
            Advantage = evasionModifiers.Dice,
            RolledDices = JsonSerializer.Serialize(allResults),
            KeptResults = keptResults,
            Excesses = excesses,
            NumberOfHits = hits,
            Block = block,
            DamageBonus = damageBonus,
            TotalDamage = totalDamage,
            VitalityDamage = vitalityDamage,
            Success = hits == 0
        };
    }

    public int GetBasicBlock(PropertyValue blockProperty)
    {
        var armorCategory = Equipment.Chest?.ArmorTemplate?.Category ?? ArmorCategory.None;
        var total = ArmorDefinition.TotalBlock(armorCategory, Level) + blockProperty.Total;
        return Math.Max(total, 0);
    }

    private List<int> RollDefensiveDice(int numberOfDice, int luck, IDiceRoller diceRoller)
    {
        var rolls = Enumerable.Range(0, Math.Max(0, numberOfDice))
            .Select(_ => diceRoller.Roll(20))
            .ToList();

        if (luck == 0)
        {
            return rolls;
        }

        var indicesToReroll = rolls
            .Select((value, index) => new { value, index })
            .OrderBy(pair => luck > 0 ? pair.value : -pair.value)
            .Take(Math.Abs(luck))
            .Select(pair => pair.index)
            .ToList();

        foreach (var index in indicesToReroll)
        {
            var reroll = diceRoller.Roll(20);
            rolls[index] = luck > 0 ? Math.Max(rolls[index], reroll) : Math.Min(rolls[index], reroll);
        }

        return rolls;
    }

    private int GetEvasionLuck() => ArmorDefinition.BaseLuck(Equipment.ArmorCategory);
}
