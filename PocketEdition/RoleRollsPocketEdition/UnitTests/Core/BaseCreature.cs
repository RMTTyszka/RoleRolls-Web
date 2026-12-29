using RoleRollsPocketEdition.Creatures.Entities;
using RoleRollsPocketEdition.Itens;
using RoleRollsPocketEdition.Itens.Templates;
using RoleRollsPocketEdition.Templates.Entities;

namespace RoleRollsPocketEdition.UnitTests.Core;

public class BaseCreature
{
    public Creature Creature { get; set; }
    public BaseCreature(CampaignTemplate campaignTemplate, string name)
    {
        Creature = Creature.FromTemplate(campaignTemplate, Guid.Empty, CreatureCategory.Hero, false);
        Creature.Name = name;
        foreach (var attribute in Creature.Attributes)
        {
            attribute.Points = 3;
        }

        foreach (var skill in Creature.Skills)
        {
            foreach (var skillSpecificSkill in skill.SpecificSkills)
            {
                skillSpecificSkill.Points = 1;
            }
        }

        var weapon = new ItemInstance
        {
            Template = new WeaponTemplate
                { Category = WeaponCategory.Medium, DamageType = WeaponDamageType.Bludgeoning },
            Level = 1,
            Id = Guid.NewGuid()
        };

        Creature.AddItemToInventory(weapon);
        Creature.Equip(weapon, EquipableSlot.MainHand);
        
        var armor = new ItemInstance
        {
            Template = new ArmorTemplate
                { Category = ArmorCategory.Medium },
            Level = 1,
            Id = Guid.NewGuid()
        };
        Creature.AddItemToInventory(armor);
        Creature.Equip(armor, EquipableSlot.Chest);
        
        Creature.FullRestore();
    }

    public BaseCreature WithWeapon(WeaponCategory category, EquipableSlot slot, int level, GripType? gripType = null)
    {
        var weapon = new ItemInstance
        {
            Template = new WeaponTemplate
                { Category = category, DamageType = WeaponDamageType.Bludgeoning, GripType = gripType },
            Level = level
        };
        Creature.AddItemToInventory(weapon);
        Creature.Equip(weapon, slot);
        return this;
    }   
    public BaseCreature WithArmor(ArmorCategory category, int level)
    {
        var armor = new ItemInstance
        {
            Template = new ArmorTemplate
                { Category = category },
            Level = level
        };
        Creature.AddItemToInventory(armor);
        Creature.Equip(armor, EquipableSlot.Chest);
        return this;
    }

    public BaseCreature WithLevel(int level)
    {
        var attributeMilestones = new[] { 6, 12, 18 };
        var skillMilestones = new[] { 3, 9, 15 };

        foreach (var currentLevel in Enumerable.Range(1, level - 1))
        {
            Creature.LevelUp();

            // Refactor: atributos sobem nos niveis 6/12/18; pericias (gerais e especificas) nos niveis 3/9/15.
            if (attributeMilestones.Contains(Creature.Level))
            {
                foreach (var attribute in Creature.Attributes)
                {
                    Creature.AddPointToAttribute(attribute.Id);
                }
            }

            if (skillMilestones.Contains(Creature.Level))
            {
                foreach (var skill in Creature.Skills)
                {
                    Creature.AddPointToSkill(skill.Id);
                }

                // Balance creatures have every specific skill at the cap, so that any of them can be measured.
                // A real creature can only afford a third of them, so the pool is not checked here.
                foreach (var specificSkill in Creature.SpecificSkills)
                {
                    specificSkill.Points += 1;
                }
            }
        }
        return this;
    }
}
