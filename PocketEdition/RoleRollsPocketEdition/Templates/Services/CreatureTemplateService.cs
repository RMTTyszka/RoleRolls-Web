using Microsoft.EntityFrameworkCore;
using RoleRollsPocketEdition.Bonuses;
using RoleRollsPocketEdition.Core.Dtos;
using RoleRollsPocketEdition.Infrastructure;
using RoleRollsPocketEdition.Templates.Dtos;
using RoleRollsPocketEdition.Templates.Entities;

namespace RoleRollsPocketEdition.Templates.Services
{
    public class CreatureTemplateService : ICreatureTemplateService
    {
        private readonly RoleRollsDbContext _dbContextl;

        public CreatureTemplateService(RoleRollsDbContext dbContextl)
        {
            _dbContextl = dbContextl;
        }

        public async Task<CreatureTemplateValidationResult> Create(CampaignTemplateModel template)
        {
            var validation = ValidateInput(template);
            if (validation != CreatureTemplateValidationResult.Ok)
            {
                return validation;
            }

            var creatureTemplate = new CampaignTemplate(template);
            await _dbContextl.CampaignTemplates.AddAsync(creatureTemplate);
            await _dbContextl.SaveChangesAsync();
            return CreatureTemplateValidationResult.Ok;
        }

        public async Task<CampaignTemplateModel> Get(Guid id)
        {
            var template = await _dbContextl.CampaignTemplates
                .AsNoTracking()
                .Include(template => template.Attributes)
                .Include(template => template.Skills)
                .ThenInclude(skill => skill.SpecificSkillTemplates)
                .Include(template => template.CreatureConditions)
                .ThenInclude(condition => condition.Bonuses)
                .Include(template => template.Vitalities)
                .FirstOrDefaultAsync(template => template.Id == id)
                ?? throw new InvalidOperationException($"Campaign template {id} was not found.");
            var output = new CampaignTemplateModel(template);
            return output;
        }

        public async Task<List<CampaignTemplateModel>> GetDefaults(PagedRequestInput input)
        {
            var templates = await _dbContextl.CampaignTemplates
                .AsNoTracking()
                .Where(template => template.Default)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .Select(e => new CampaignTemplateModel(e, null))
                .ToListAsync();
            return templates;
        }

        public async Task<CreatureTemplateValidationResult> UpdateAsync(Guid id, CampaignTemplateModel updatedTemplate)
        {
            var validation = ValidateInput(updatedTemplate);
            if (validation != CreatureTemplateValidationResult.Ok)
            {
                return validation;
            }

            var template = await _dbContextl.CampaignTemplates
                .Include(template => template.Attributes)
                .Include(template => template.Skills)
                .ThenInclude(skill => skill.SpecificSkillTemplates)
                .Include(template => template.CreatureConditions)
                .ThenInclude(condition => condition.Bonuses)
                .Include(template => template.Vitalities)
                .FirstAsync(template => template.Id == id);

            template.Name = updatedTemplate.Name;
            template.IniciativePropertyId = updatedTemplate.IniciativePropertyId;

            var attributesToCreate = updatedTemplate.Attributes
                .Where(attribute => !template.Attributes.Select(a => a.Id).Contains(attribute.Id))
                .Select(attribute => new AttributeTemplate(attribute))
                .ToList();
            var attributesToUpdate = template.Attributes
                .Where(attribute => updatedTemplate.Attributes.Select(a => a.Id).Contains(attribute.Id)).ToList();
            var attributesToDelete = template.Attributes
                .Where(attribute => !updatedTemplate.Attributes.Select(a => a.Id).Contains(attribute.Id)).ToList();

            foreach (var attribute in attributesToUpdate)
            {
                var updatedAttribute = updatedTemplate.Attributes.First(attr => attr.Id == attribute.Id);
                attribute.Name = updatedAttribute.Name;
            }

            var skillsToCreate = updatedTemplate.Skills
                .Where(skill => !template.Skills.Select(s => s.Id).Contains(skill.Id))
                .Select(skill => new SkillTemplate(null, skill))
                .ToList();
            var skillsToUpdate = template.Skills
                .Where(skill => updatedTemplate.Skills.Select(s => s.Id).Contains(skill.Id)).ToList();
            var skillsToDelete = template.Skills
                .Where(skill => !updatedTemplate.Skills.Select(s => s.Id).Contains(skill.Id)).ToList();

            var minorSkillsToCreate = new List<SpecificSkillTemplate>();
            var minorSkillsToUpdate = new List<SpecificSkillTemplate>();
            var minorSkillsToDelete = new List<SpecificSkillTemplate>();

            foreach (var skill in skillsToUpdate)
            {
                var updatedSkill = updatedTemplate.Skills.First(sk => sk.Id == skill.Id);
                skill.Name = updatedSkill.Name;

                var minorSkillsToCreate2 = updatedSkill.SpecificSkillTemplates
                    .Where(minorSkill => !updatedSkill.SpecificSkillTemplates.Select(s => s.Id).Contains(minorSkill.Id))
                    .Select(minorSkill => new SpecificSkillTemplate(skill.Id, minorSkill))
                    .ToList();
                var minorSToUpdate2 = skill.SpecificSkillTemplates.Where(minorSkill =>
                    updatedSkill.SpecificSkillTemplates.Select(s => s.Id).Contains(minorSkill.Id)).ToList();
                var minorSToDelete2 = skill.SpecificSkillTemplates.Where(minorSkill =>
                    !updatedSkill.SpecificSkillTemplates.Select(s => s.Id).Contains(minorSkill.Id)).ToList();

                minorSkillsToCreate.AddRange(minorSkillsToCreate2);
                minorSkillsToUpdate.AddRange(minorSToUpdate2);
                minorSkillsToDelete.AddRange(minorSToDelete2);

                foreach (var minorSkill in minorSkillsToCreate)
                {
                    skill.SpecificSkillTemplates.Add(minorSkill);
                }

                foreach (var minorSkill in minorSkillsToDelete)
                {
                    skill.SpecificSkillTemplates.Remove(minorSkill);
                }
            }

            foreach (var skill in skillsToCreate)
            {
                template.Skills.Add(skill);
            }

            foreach (var skill in skillsToDelete)
            {
                template.Skills.Remove(skill);
                minorSkillsToDelete.AddRange(skill.SpecificSkillTemplates);
            }

            var vitalitiesToCreate = updatedTemplate.Vitalities
                .Where(vitality => !template.Vitalities.Select(l => l.Id).Contains(vitality.Id))
                .Select(vitality => new VitalityTemplate(vitality))
                .ToList();
            var vitalitiesToUpdate = template.Vitalities
                .Where(vitality => updatedTemplate.Vitalities.Select(l => l.Id).Contains(vitality.Id)).ToList();
            var vitalitiesToDelete = template.Vitalities
                .Where(vitality => !updatedTemplate.Vitalities.Select(l => l.Id).Contains(vitality.Id)).ToList();

            foreach (var vitalities in vitalitiesToUpdate)
            {
                var updatedVitality = updatedTemplate.Vitalities.First(lf => lf.Id == vitalities.Id);
                vitalities.Name = updatedVitality.Name;
                vitalities.Formula = updatedVitality.Formula;
                vitalities.FormulaTokens = updatedVitality.FormulaTokens?.Select(token => token.Clone()).ToList() ?? [];
                vitalities.BasicAttackOrder = updatedVitality.BasicAttackOrder;
                vitalities.ConditionAtThirtyPercent = updatedVitality.ConditionAtThirtyPercent;
                vitalities.ConditionAtZero = updatedVitality.ConditionAtZero;
            }

            foreach (var vitality in vitalitiesToCreate)
            {
                template.Vitalities.Add(vitality);
            }

            foreach (var vitality in vitalitiesToDelete)
            {
                template.Vitalities.Remove(vitality);
            }

            var conditionsToCreate = updatedTemplate.CreatureConditions
                .Where(condition => !template.CreatureConditions.Select(c => c.Id).Contains(condition.Id))
                .Select(condition => new CreatureCondition(condition))
                .ToList();
            var conditionsToUpdate = template.CreatureConditions
                .Where(condition => updatedTemplate.CreatureConditions.Select(c => c.Id).Contains(condition.Id))
                .ToList();
            var conditionsToDelete = template.CreatureConditions
                .Where(condition => !updatedTemplate.CreatureConditions.Select(c => c.Id).Contains(condition.Id))
                .ToList();

            foreach (var condition in conditionsToCreate)
            {
                condition.CampaignTemplate = template;
                condition.CampaignTemplateId = template.Id;
                template.CreatureConditions.Add(condition);
            }

            foreach (var condition in conditionsToUpdate)
            {
                var updatedCondition = updatedTemplate.CreatureConditions.First(c => c.Id == condition.Id);
                condition.Update(updatedCondition);

                var existingBonusById = condition.Bonuses.ToDictionary(bonus => bonus.Id);
                var updatedBonusIds = updatedCondition.Bonuses.Select(bonus => bonus.Id).ToHashSet();

                foreach (var bonusModel in updatedCondition.Bonuses)
                {
                    if (existingBonusById.TryGetValue(bonusModel.Id, out var existingBonus))
                    {
                        existingBonus.Update(bonusModel);
                    }
                    else
                    {
                        condition.Bonuses.Add(new Bonus(bonusModel));
                    }
                }

                foreach (var bonus in condition.Bonuses.Where(b => !updatedBonusIds.Contains(b.Id)).ToList())
                {
                    condition.Bonuses.Remove(bonus);
                    _dbContextl.Bonus.Remove(bonus);
                }
            }

            foreach (var condition in conditionsToDelete)
            {
                template.CreatureConditions.Remove(condition);
                _dbContextl.CreatureConditions.Remove(condition);
            }

            foreach (var attribute in attributesToCreate)
            {
                template.Attributes.Add(attribute);
            }

            foreach (var attribute in attributesToDelete)
            {
                template.Attributes.Remove(attribute);
                var skillsFromAttribute = template.Skills.Where(sk => sk.AttributeTemplateId == attribute.Id).ToList();
                var minorSkills = skillsFromAttribute.SelectMany(sk => sk.SpecificSkillTemplates).ToList();
                foreach (var skill in skillsFromAttribute)
                {
                    template.Skills.Remove(skill);
                    skill.SpecificSkillTemplates.RemoveAll(_ => true);
                }

                skillsToDelete.AddRange(skillsFromAttribute);
                minorSkillsToDelete.AddRange(minorSkills);
            }

            await _dbContextl.AttributeTemplates.AddRangeAsync(attributesToCreate);
            _dbContextl.AttributeTemplates.UpdateRange(attributesToUpdate);
            _dbContextl.AttributeTemplates.RemoveRange(attributesToDelete);

            await _dbContextl.MinorSkillTemplates.AddRangeAsync(minorSkillsToCreate);
            _dbContextl.MinorSkillTemplates.UpdateRange(minorSkillsToUpdate);
            _dbContextl.MinorSkillTemplates.RemoveRange(minorSkillsToDelete);

            await _dbContextl.SkillTemplates.AddRangeAsync(skillsToCreate);
            _dbContextl.SkillTemplates.UpdateRange(skillsToUpdate);
            _dbContextl.SkillTemplates.RemoveRange(skillsToDelete);

            await _dbContextl.VitalityTemplates.AddRangeAsync(vitalitiesToCreate);
            _dbContextl.VitalityTemplates.UpdateRange(vitalitiesToUpdate);
            _dbContextl.VitalityTemplates.RemoveRange(vitalitiesToDelete);

            await _dbContextl.CreatureConditions.AddRangeAsync(conditionsToCreate);
            _dbContextl.CreatureConditions.UpdateRange(conditionsToUpdate);
            _dbContextl.CreatureConditions.RemoveRange(conditionsToDelete);

            _dbContextl.CampaignTemplates.Update(template);

            await _dbContextl.SaveChangesAsync();

            return CreatureTemplateValidationResult.Ok;
        }

        internal static CreatureTemplateValidationResult ValidateInput(CampaignTemplateModel template)
        {
            if (!template.IniciativePropertyId.HasValue)
            {
                return CreatureTemplateValidationResult.Ok;
            }

            var attributes = template.Attributes ?? [];
            var skills = template.Skills ?? [];
            var defenses = template.Defenses ?? [];
            var vitalities = template.Vitalities ?? [];
            var propertyIds = attributes.Select(attribute => attribute.Id)
                .Concat(skills.Select(skill => skill.Id))
                .Concat(skills.SelectMany(skill => skill.SpecificSkillTemplates ?? []).Select(skill => skill.Id))
                .Concat(defenses.Select(defense => defense.Id))
                .Concat(vitalities.Select(vitality => vitality.Id));

            if (!propertyIds.Contains(template.IniciativePropertyId.Value))
            {
                return CreatureTemplateValidationResult.InvalidIniciativeProperty;
            }

            return CreatureTemplateValidationResult.Ok;
        }
    }
}
