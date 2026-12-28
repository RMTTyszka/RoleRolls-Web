using RoleRollsPocketEdition.Archetypes.Models;
using RoleRollsPocketEdition.CreatureTypes.Models;
using RoleRollsPocketEdition.Expansions;
using RoleRollsPocketEdition.Itens.Configurations;
using RoleRollsPocketEdition.Templates.Entities;

namespace RoleRollsPocketEdition.Templates.Dtos
{
    public class CampaignTemplateModel
    {

        public CampaignTemplateModel()
        {

        }
        /// <param name="activeExpansionIds">Expansions whose content is included. None by default.</param>
        public CampaignTemplateModel(CampaignTemplate template, IReadOnlyCollection<Guid>? activeExpansionIds = null)
        {
            var active = activeExpansionIds ?? [];
            Id = template.Id;
            Name = template.Name;
            CreatureTypeTitle = template.CreatureTypeTitle;
            ArchetypeTitle = template.ArchetypeTitle;
            IniciativePropertyId = template.IniciativePropertyId;
            TotalAttributePoints = template.TotalAttributePoints;
            MaxAttributePoints = template.MaxAttributePoints;
            Default = template.Default;
            Attributes = template.Attributes.OrderBy(e => e.Name).Select(attribute => new AttributeTemplateModel(attribute)).ToList();
            Skills = template.Skills.OrderBy(e => e.Name).Select(skill => new SkillTemplateModel(skill)).ToList();
            CreatureConditions = template.CreatureConditions
                .OrderBy(condition => condition.Name)
                .Select(condition => new CreatureConditionModel(condition))
                .ToList();
            Vitalities = template.Vitalities
                .OrderBy(vitality => vitality.BasicAttackOrder ?? int.MaxValue)
                .ThenBy(vitality => vitality.Name)
                .Select(vitality => new VitalityTemplateModel(vitality))
                .ToList();
            Defenses = template.Defenses.OrderBy(e => e.Name).Select(defense => new DefenseTemplateModel(defense)).ToList();
            CreatureTypes = template.CreatureTypes.Where(e => ExpansionContent.IsAvailable(e.ExpansionId, active)).OrderBy(e => e.Name).Select(defense => new CreatureTypeModel(defense)).ToList();
            Archetypes = template.Archetypes.Where(e => ExpansionContent.IsAvailable(e.ExpansionId, active)).OrderBy(e => e.Name).Select(defense => new ArchetypeModel(defense, active)).ToList();
            ItemConfiguration = ItemConfigurationModel.FromConfiguration(template.ItemConfiguration);
        }

        public string? ArchetypeTitle { get; set; }

        public string? CreatureTypeTitle { get; set; }

        public List<CreatureTypeModel> CreatureTypes { get; set; } = [];


        public bool Default { get; set; }

        public List<DefenseTemplateModel> Defenses { get; set; } = [];
        public List<ArchetypeModel> Archetypes { get; set; } = [];

        public Guid Id { get; set; }
        public Guid? IniciativePropertyId { get; set; }
        public string? Name { get; set; }
        public int MaxAttributePoints { get; init; }
        public int TotalAttributePoints { get; set; }
        // 4
        public virtual ICollection<AttributeTemplateModel> Attributes { get; set; }
        public ICollection<SkillTemplateModel> Skills { get; set; }

        public ICollection<CreatureConditionModel> CreatureConditions { get; set; } = [];
        public ICollection<VitalityTemplateModel> Vitalities { get; set; }
        public ItemConfigurationModel ItemConfiguration { get; set; }

        public static CampaignTemplateModel? FromTemplate(CampaignTemplate? campaignCreatureTemplate,
            IReadOnlyCollection<Guid>? activeExpansionIds = null)
        {
            if (campaignCreatureTemplate == null)
            {
                return new CampaignTemplateModel();
            }
            return new CampaignTemplateModel(campaignCreatureTemplate, activeExpansionIds);
        }
    }
}


