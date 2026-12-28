using RoleRollsPocketEdition.Creatures.Entities;

namespace RoleRollsPocketEdition.Creatures.Models
{
    public class CreatureModel
    {
        public CreatureModel()
        {

        }

        public CreatureModel(Creature creature)
        {
            Id = creature.Id;
            OwnerId = creature.OwnerId;
            Attributes = creature.Attributes.Select(attribute => new AttributeModel(attribute))
                .OrderBy(a => a.Name).ToList();        
            Skills = creature.Skills.Select(skill => new SkillModel(skill, creature.Level))
                .OrderBy(a => a.Name).ToList();
            Vitalities = creature.Vitalities.Select(vitality => new VitalityModel(vitality, creature))
                .OrderBy(a => a.Name).ToList();         
            Defenses = creature.Defenses.Select(defense => new DefenseModel(defense, creature))
                .OrderBy(a => a.Name).ToList();
            Name = creature.Name;
            Level = creature.Level;
            Category = creature.Category;
            Inventory = InventoryModel.FromCreature(creature);
            Equipment = EquipmentModel.FromCreature(creature);
            TotalSkillsPoints = creature.TotalSkillsPointsLimit;
            MaxPointsPerSpecificSkill = creature.MaxPointsPerSpecificSkill;
            MaxAttributePoints = creature.MaxAttributePoints;
            AttributePointsLimit = creature.AttributePointsLimit;
            MinPointsPerSpecificSkill = creature.MinPointsPerSpecificSkill;
            CreatureType = creature.CreatureType is null
                ? null
                : new CreatureOptionModel(creature.CreatureType.Id, creature.CreatureType.Name);
            Archetype = creature.Archetype is null
                ? null
                : new CreatureOptionModel(creature.Archetype.Id, creature.Archetype.Name);
        }

        public int MinPointsPerSpecificSkill { get; set; }


        public EquipmentModel Equipment { get; set; }

        public List<DefenseModel> Defenses { get; set; }

        public List<AttributeModel> Attributes { get; set; }
        public List<SkillModel> Skills { get; set; }

        public List<VitalityModel> Vitalities { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }

        public CreatureCategory Category { get; set; }
        public Guid Id { get; set; }
        public Guid OwnerId { get; set; }
        public InventoryModel Inventory { get; set; }
        public CreatureOptionModel? Archetype { get; set; }
        public CreatureOptionModel? CreatureType { get; set; }
        public bool IsTemplate { get; set; }

        public int TotalSkillsPoints { get; set; }
        public int MaxPointsPerSpecificSkill { get; set; }
        public int MaxAttributePoints { get; set; }
        public int? AttributePointsLimit { get; set; }
    }

    /// <summary>The race/type or the class of a creature. Only the id is read back from the client.</summary>
    public record CreatureOptionModel(Guid Id, string? Name = null);
}


