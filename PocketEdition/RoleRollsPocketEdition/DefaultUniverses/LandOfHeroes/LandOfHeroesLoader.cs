using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using RoleRollsPocketEdition.Archetypes.Entities;
using RoleRollsPocketEdition.Archetypes.Models;
using RoleRollsPocketEdition.Campaigns.ApplicationServices;
using RoleRollsPocketEdition.Core.Abstractions;
using RoleRollsPocketEdition.CreatureTypes.Entities;
using RoleRollsPocketEdition.CreatureTypes.Models;
using RoleRollsPocketEdition.Damages.Entities;
using RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates;
using RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates.Expansions;
using RoleRollsPocketEdition.Expansions.Entities;
using RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates.Spells;
using RoleRollsPocketEdition.Infrastructure;
using RoleRollsPocketEdition.Powers.Entities;
using RoleRollsPocketEdition.Itens.Configurations;
using RoleRollsPocketEdition.Spells.Entities;
using RoleRollsPocketEdition.Templates.Dtos;
using RoleRollsPocketEdition.Templates.Entities;

namespace RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes;

public class LandOfHeroesLoader : IStartupTask
{
    private readonly RoleRollsDbContext _dbContext;
    private readonly ICampaignsService _campaignsService;

    public LandOfHeroesLoader(RoleRollsDbContext dbDbContext, ICampaignsService campaignsService)
    {
        _dbContext = dbDbContext;
        _campaignsService = campaignsService;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var templateFromCode = LandOfHeroesTemplate.Template;
        var templateFromDb = await _dbContext.CampaignTemplates
            .FirstOrDefaultAsync(t => t.Id == templateFromCode.Id, cancellationToken: cancellationToken);


        if (templateFromDb == null)
        {
            _dbContext.CampaignTemplates.Add(templateFromCode);
        }
        else
        {
            var attributes = await _dbContext.CampaignTemplates
                .Include(a => a.Attributes)
                .Where(e => e.Id == templateFromCode.Id)
                .Select(e => e.Attributes)
                .FirstAsync(cancellationToken);

            var skills = await _dbContext.CampaignTemplates
                .Include(a => a.Skills)
                .Where(e => e.Id == templateFromCode.Id)
                .Select(e => e.Skills)
                .FirstAsync(cancellationToken);

            var defenses = await _dbContext.CampaignTemplates
                .Include(t => t.Defenses)
                .Where(e => e.Id == templateFromCode.Id)
                .Select(e => e.Defenses)
                .FirstAsync(cancellationToken);

            var vitalities = await _dbContext.CampaignTemplates
                .Include(t => t.Vitalities)
                .Where(e => e.Id == templateFromCode.Id)
                .Select(e => e.Vitalities)
                .FirstAsync(cancellationToken);

            var creatureConditions = await _dbContext.CampaignTemplates
                .Include(t => t.CreatureConditions)
                .ThenInclude(condition => condition.Bonuses)
                .Where(e => e.Id == templateFromCode.Id)
                .Select(e => e.CreatureConditions)
                .FirstAsync(cancellationToken);


            var archetypes = await _dbContext.CampaignTemplates
                .Include(t => t.Archetypes)
                .ThenInclude(t => t.PowerDescriptions)
                .Include(t => t.Archetypes)
                .ThenInclude(t => t.Spells)
                .ThenInclude(s => s.Circles)
                .Where(e => e.Id == templateFromCode.Id)
                .Select(e => e.Archetypes)
                .FirstAsync(cancellationToken);

            var creatureTypes = await _dbContext.CampaignTemplates
                .Include(t => t.CreatureTypes)
                .Where(e => e.Id == templateFromCode.Id)
                .Select(e => e.CreatureTypes)
                .FirstAsync(cancellationToken);

            var expansions = await _dbContext.Expansions
                .Where(e => e.CampaignTemplateId == templateFromCode.Id)
                .ToListAsync(cancellationToken);

            var damageTypes = await _dbContext.CampaignTemplates
                .Include(t => t.DamageTypes)
                .Where(e => e.Id == templateFromCode.Id)
                .Select(e => e.DamageTypes)
                .FirstAsync(cancellationToken);

            var itemConfiguration = await _dbContext.CampaignTemplates
                .Include(c => c.ItemConfiguration)
                .Where(e => e.Id == templateFromCode.Id)
                .Select(e => e.ItemConfiguration)
                .FirstAsync(cancellationToken);

            templateFromDb.Name = templateFromCode.Name;
            templateFromDb.Default = templateFromCode.Default;
            templateFromDb.TotalAttributePoints = templateFromCode.TotalAttributePoints;
            templateFromDb.IniciativePropertyId = templateFromCode.IniciativePropertyId;
            templateFromDb.ItemConfiguration = itemConfiguration;
            templateFromDb.Expansions = expansions;
            // Before the content, which points to them.
            await SynchronizeExpansions(templateFromDb, templateFromCode.Expansions, _dbContext);
            templateFromDb.DamageTypes = damageTypes;
            templateFromDb.CreatureTypes = creatureTypes;
            templateFromDb.Archetypes = archetypes;
            templateFromDb.Attributes = attributes;
            templateFromDb.Skills = skills;
            templateFromDb.Defenses = defenses;
            templateFromDb.Vitalities = vitalities;
            templateFromDb.CreatureConditions = creatureConditions;
            await SynchronizeAttributes(templateFromDb, templateFromCode.Attributes, templateFromDb.Attributes,
                _dbContext);
            await SynchronizeSkills(templateFromDb, templateFromCode.Skills,
                templateFromDb.Skills, _dbContext);
            await SynchronizeItemConfiguration(templateFromDb, templateFromCode.ItemConfiguration,
                templateFromDb.ItemConfiguration, _dbContext);
            await SynchronizeCreatureConditions(templateFromDb, templateFromCode.CreatureConditions,
                templateFromDb.CreatureConditions, _dbContext);
            await SynchronizeLives(templateFromDb, templateFromCode.Vitalities, templateFromDb.Vitalities, _dbContext);
            await SynchronizeDefenses(templateFromDb, templateFromCode.Defenses, templateFromDb.Defenses, _dbContext);
            await SynchronizeDamageTypes(templateFromDb, templateFromCode.DamageTypes, templateFromDb.DamageTypes,
                _dbContext);
            await SynchronizeCreatureTypes(templateFromDb, templateFromCode.CreatureTypes, templateFromDb.CreatureTypes,
                _dbContext);
            await SynchronizeArchetypes(templateFromDb, templateFromCode.Archetypes, templateFromDb.Archetypes,
                _dbContext);
            await SynchronizeAllArchetypeSpells(templateFromDb, _dbContext);
            await SynchronizeCombatManeuvers(templateFromDb, templateFromCode.CombatManeuvers,
                cancellationToken);
        }

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception e)
        {
            Debugger.Break();
            throw;
        }

        if (templateFromDb == null)
        {
            // Spells are linked to archetypes that are already saved.
            await SynchronizeAllArchetypeSpells(templateFromCode, _dbContext);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task SynchronizeExpansions(CampaignTemplate templateFromDb, List<Expansion> fromCode,
        RoleRollsDbContext dbContext)
    {
        var dbExpansions = templateFromDb.Expansions.ToDictionary(expansion => expansion.Id);

        foreach (var codeExpansion in fromCode)
        {
            if (dbExpansions.TryGetValue(codeExpansion.Id, out var dbExpansion))
            {
                dbExpansion.Name = codeExpansion.Name;
                dbExpansion.Description = codeExpansion.Description;
                continue;
            }

            codeExpansion.CampaignTemplateId = templateFromDb.Id;
            templateFromDb.Expansions.Add(codeExpansion);
            await dbContext.Expansions.AddAsync(codeExpansion);
        }

        // Removing one also removes its content and turns it off in every campaign.
        foreach (var dbExpansion in templateFromDb.Expansions
                     .Where(expansion => fromCode.All(code => code.Id != expansion.Id)).ToList())
        {
            templateFromDb.Expansions.Remove(dbExpansion);
            dbContext.Expansions.Remove(dbExpansion);
        }
    }

    private async Task SynchronizeCombatManeuvers(CampaignTemplate templateFromDb,
        ICollection<PowerTemplate> fromCode, CancellationToken cancellationToken)
    {
        var fromDb = await _dbContext.PowerTemplates
            .Include(maneuver => maneuver.Bonuses)
            .Where(maneuver => maneuver.CampaignTemplateId == templateFromDb.Id)
            .ToDictionaryAsync(maneuver => maneuver.Id, cancellationToken);

        foreach (var codeManeuver in fromCode)
        {
            if (!fromDb.TryGetValue(codeManeuver.Id, out var dbManeuver))
            {
                codeManeuver.CampaignTemplateId = templateFromDb.Id;
                await _dbContext.PowerTemplates.AddAsync(codeManeuver, cancellationToken);
                continue;
            }

            dbManeuver.Name = codeManeuver.Name;
            dbManeuver.ActionType = codeManeuver.ActionType;
            dbManeuver.PowerDurationType = codeManeuver.PowerDurationType;
            dbManeuver.RequiresRangedWeapon = codeManeuver.RequiresRangedWeapon;
            foreach (var codeBonus in codeManeuver.Bonuses)
            {
                var dbBonus = dbManeuver.Bonuses.FirstOrDefault(bonus => bonus.Id == codeBonus.Id);
                if (dbBonus is null)
                {
                    dbManeuver.Bonuses.Add(codeBonus);
                    await _dbContext.Bonus.AddAsync(codeBonus, cancellationToken);
                    continue;
                }

                dbBonus.Value = codeBonus.Value;
                dbBonus.Application = codeBonus.Application;
                dbBonus.Type = codeBonus.Type;
                dbBonus.Target = codeBonus.Target;
            }
        }
    }

    private async Task SynchronizeArchetypes(CampaignTemplate templateFromDb, List<Archetype> fromCode,
        List<Archetype> fromDb, RoleRollsDbContext dbContext)
    {
        var dbCreatureTypes = fromDb.ToDictionary(c => c.Id);
        var codeCreatureTypes = fromCode.ToDictionary(c => c.Id);

        foreach (var codeCreature in fromCode)
        {
            if (!dbCreatureTypes.TryGetValue(codeCreature.Id, out var dbCreature))
            {
                // The entity itself, so that the expansion and the powers are saved with it.
                codeCreature.CampaignTemplateId = templateFromDb.Id;
                templateFromDb.Archetypes.Add(codeCreature);
                await dbContext.Archetypes.AddAsync(codeCreature);
            }
            else
            {
                dbCreature.Name = codeCreature.Name;
                dbCreature.Description = codeCreature.Description;
                dbCreature.ExpansionId = codeCreature.ExpansionId;
                await templateFromDb.UpdateArchetypeAsync(new ArchetypeModel(codeCreature), dbContext);

                // BonusModel does not carry the type, so a bonus added to a saved archetype would lose it.
                var bonusTypes = codeCreature.Bonuses.ToDictionary(bonus => bonus.Id, bonus => bonus.Type);
                foreach (var bonus in dbCreature.Bonuses.Where(bonus => bonusTypes.ContainsKey(bonus.Id)))
                {
                    bonus.Type = bonusTypes[bonus.Id];
                }

                var powerExpansions = codeCreature.PowerDescriptions
                    .ToDictionary(power => power.Id, power => power.ExpansionId);
                foreach (var power in dbCreature.PowerDescriptions)
                {
                    power.ExpansionId = powerExpansions.GetValueOrDefault(power.Id);
                }
            }
        }

        foreach (var dbCreature in fromDb.Where(c => !codeCreatureTypes.ContainsKey(c.Id)).ToList())
        {
            templateFromDb.Archetypes.Remove(dbCreature);
            dbContext.Archetypes.Remove(dbCreature);
        }
    }

    private async Task SynchronizeSkills(CampaignTemplate templateFromDb,
        List<SkillTemplate> fromCode, List<SkillTemplate> fromDb, RoleRollsDbContext context)
    {
        var dbSkills = fromDb.ToDictionary(s => s.Id);
        var codeSkills = fromCode.ToDictionary(s => s.Id);

        foreach (var codeSkill in fromCode)
        {
            if (!dbSkills.TryGetValue(codeSkill.Id, out var dbSkill))
            {
                templateFromDb.Skills.Add(codeSkill);
                await context.SkillTemplates.AddAsync(codeSkill);
            }
            else
            {
                await SynchronizeMinorSkills(codeSkill, codeSkill.SpecificSkillTemplates,
                    dbSkill.SpecificSkillTemplates, context);
                dbSkill.Name = codeSkill.Name;
                dbSkill.AttributeTemplateId = codeSkill.AttributeTemplateId;
                context.SkillTemplates.Update(dbSkill);
            }
        }

        foreach (var dbSkill in fromDb.Where(s => !codeSkills.ContainsKey(s.Id)).ToList())
        {
            fromDb.Remove(dbSkill);
        }
    }

    private async Task SynchronizeAttributes(CampaignTemplate templateFromDb,
        List<AttributeTemplate> fromCode,
        List<AttributeTemplate> fromDb, RoleRollsDbContext context)
    {
        var dbAttributes = fromDb.ToDictionary(a => a.Id);
        var codeAttributes = fromCode.ToDictionary(a => a.Id);

        foreach (var codeAttr in fromCode)
        {
            if (!dbAttributes.TryGetValue(codeAttr.Id, out var dbAttr))
            {
                await templateFromDb.AddAttributeAsync(new AttributeTemplateModel(codeAttr), context);
            }
            else
            {
                dbAttr.Update(new AttributeTemplateModel(codeAttr));
                dbAttr.Name = codeAttr.Name;
                context.AttributeTemplates.Update(dbAttr);
            }
        }

        foreach (var dbAttr in fromDb.Where(a => !codeAttributes.ContainsKey(a.Id)).ToList())
        {
            fromDb.Remove(dbAttr);
        }
    }

    // attribute-level skills synchronization removed; skills are synchronized at template level

    private async Task SynchronizeMinorSkills(SkillTemplate codeSkill, List<SpecificSkillTemplate> fromCode,
        List<SpecificSkillTemplate> fromDb, RoleRollsDbContext context)
    {
        var dbMinorSkills = fromDb.ToDictionary(ms => ms.Id);
        var codeMinorSkills = fromCode.ToDictionary(ms => ms.Id);
        foreach (var dbMinorSkill in fromDb.Where(ms => !codeMinorSkills.ContainsKey(ms.Id)).ToList())
        {
            fromDb.Remove(dbMinorSkill);
            context.MinorSkillTemplates.Remove(dbMinorSkill);
            await context.SaveChangesAsync();
        }

        foreach (var codeMinorSkill in fromCode)
        {
            if (!dbMinorSkills.TryGetValue(codeMinorSkill.Id, out var dbMinorSkill))
            {
                await codeSkill.AddMinorSkillAsync(codeMinorSkill, context);
            }
            else
            {
                dbMinorSkill.Name = codeMinorSkill.Name;
                dbMinorSkill.SkillTemplateId = codeMinorSkill.SkillTemplateId;
                dbMinorSkill.AttributeTemplateId = codeMinorSkill.AttributeTemplateId;
                context.MinorSkillTemplates.Update(dbMinorSkill);
            }
        }
    }

    private async Task SynchronizeItemConfiguration(CampaignTemplate templateFromDb,
        ItemConfiguration fromCode,
        ItemConfiguration fromDb, RoleRollsDbContext context)
    {
        if (fromDb == null)
        {
            templateFromDb.ItemConfiguration = fromCode;
            await context.ItemConfigurations.AddAsync(fromCode);
        }
        else
        {
            fromDb.CampaignTemplateId = fromCode.CampaignTemplateId;
            fromDb.Update(ItemConfigurationModel.FromConfiguration(fromCode));
            context.ItemConfigurations.Update(fromDb);
        }
    }

    private async Task SynchronizeCreatureConditions(
        CampaignTemplate templateFromDb,
        ICollection<CreatureCondition> fromCode,
        ICollection<CreatureCondition> fromDb,
        RoleRollsDbContext dbContext)
    {
        var dbConditions = fromDb.ToDictionary(condition => condition.Id);
        var codeConditions = fromCode.ToDictionary(condition => condition.Id);

        foreach (var codeCondition in fromCode)
        {
            if (!dbConditions.TryGetValue(codeCondition.Id, out var dbCondition))
            {
                await templateFromDb.AddCreatureConditionAsync(new CreatureConditionModel(codeCondition), dbContext);
                continue;
            }

            templateFromDb.UpdateCreatureCondition(codeCondition.Id, new CreatureConditionModel(codeCondition), dbContext);
        }

        foreach (var dbCondition in fromDb.Where(condition => !codeConditions.ContainsKey(condition.Id)).ToList())
        {
            templateFromDb.RemoveCreatureCondition(dbCondition.Id, dbContext);
        }
    }

    private async Task SynchronizeLives(
        CampaignTemplate creatureFromDb,
        ICollection<VitalityTemplate> fromCode,
        ICollection<VitalityTemplate> fromDb, RoleRollsDbContext dbContext)
    {
        var dbLives = fromDb.ToDictionary(l => l.Id);
        var codeLives = fromCode.ToDictionary(l => l.Id);

        foreach (var codeVitality in fromCode)
        {
            if (!dbLives.TryGetValue(codeVitality.Id, out var dbVitality))
            {
                await creatureFromDb.AddVitalityAsync(new VitalityTemplateModel(codeVitality), dbContext);
            }
            else
            {
                creatureFromDb.UpdateVitality(codeVitality.Id, new VitalityTemplateModel(codeVitality), dbContext);
                dbContext.VitalityTemplates.Update(dbVitality);
            }
        }

        foreach (var dbVitality in fromDb.Where(l => !codeLives.ContainsKey(l.Id)).ToList())
        {
            creatureFromDb.Vitalities.Remove(dbVitality);
        }
    }

    private async Task SynchronizeDefenses(
        CampaignTemplate templateFromDb,
        ICollection<DefenseTemplate>? fromCode,
        ICollection<DefenseTemplate> fromDb,
        RoleRollsDbContext dbContext)
    {
        var codeDefenses = (fromCode ?? Array.Empty<DefenseTemplate>()).ToDictionary(d => d.Id);
        var dbDefenses = fromDb.ToDictionary(d => d.Id);

        foreach (var codeDefense in codeDefenses.Values)
        {
            if (!dbDefenses.ContainsKey(codeDefense.Id))
            {
                await templateFromDb.AddDefenseAsync(new DefenseTemplateModel(codeDefense), dbContext);
            }
            else
            {
                templateFromDb.UpdateDefense(new DefenseTemplateModel(codeDefense), dbContext);
            }
        }

        foreach (var dbDefense in fromDb.Where(d => !codeDefenses.ContainsKey(d.Id)).ToList())
        {
            templateFromDb.Defenses.Remove(dbDefense);
            dbContext.DefenseTemplates.Remove(dbDefense);
        }
    }

    private async Task SynchronizeCreatureTypes(
        CampaignTemplate campaignFromDb,
        ICollection<CreatureType> fromCode,
        ICollection<CreatureType> fromDb,
        RoleRollsDbContext dbContext)
    {
        var dbCreatureTypes = fromDb.ToDictionary(c => c.Id);
        var codeCreatureTypes = fromCode.ToDictionary(c => c.Id);

        foreach (var codeCreature in fromCode)
        {
            if (!dbCreatureTypes.TryGetValue(codeCreature.Id, out var dbCreature))
            {
                codeCreature.CampaignTemplateId = campaignFromDb.Id;
                campaignFromDb.CreatureTypes.Add(codeCreature);
                await dbContext.CreatureTypes.AddAsync(codeCreature);
            }
            else
            {
                dbCreature.ExpansionId = codeCreature.ExpansionId;
                dbCreature.Name = codeCreature.Name;
                dbCreature.Description = codeCreature.Description;
                await campaignFromDb.UpdateCreatureType(codeCreature.Id, new CreatureTypeModel(codeCreature),
                    dbContext);
            }
        }

        foreach (var dbCreature in fromDb.Where(c => !codeCreatureTypes.ContainsKey(c.Id)).ToList())
        {
            campaignFromDb.CreatureTypes.Remove(dbCreature);
            dbContext.CreatureTypes.Remove(dbCreature);
        }
    }

    private async Task SynchronizeDamageTypes(CampaignTemplate creatureFromDb,
        ICollection<DamageType> fromCode,
        ICollection<DamageType> fromDb, RoleRollsDbContext context)
    {
        var dbDamageTypes = fromDb.ToDictionary(l => l.Id);
        var codeDamageTypes = fromCode.ToDictionary(l => l.Id);

        foreach (var codeDamageType in fromCode)
        {
            if (!dbDamageTypes.TryGetValue(codeDamageType.Id, out var dbDamageType))
            {
                await creatureFromDb.AddDamageTypeAsync(codeDamageType, context);
            }
            else
            {
                dbDamageType.Name = codeDamageType.Name;
                context.DamageTypes.Update(dbDamageType);
            }
        }

        foreach (var damageType in fromDb.Where(l => !codeDamageTypes.ContainsKey(l.Id)).ToList())
        {
            creatureFromDb.DamageTypes.Remove(damageType);
            context.DamageTypes.Remove(damageType);
        }
    }

    private async Task SynchronizeAllArchetypeSpells(CampaignTemplate templateFromDb,
        RoleRollsDbContext dbContext)
    {
        foreach (var archetype in templateFromDb.Archetypes)
        {
            var codeSpells = LandOfHeroesArchetypeSpells.GetForArchetype(archetype.Id)
                .Concat(LandOfHeroesExpansions.All.SelectMany(expansion => expansion.SpellsFor(archetype.Id)))
                .ToList();
            if (codeSpells.Count == 0) continue;
            await SynchronizeSpells(archetype, codeSpells, dbContext);
            var toUnlink = archetype.Spells.Select(s => s.Id).Where(id => !codeSpells.Select(cs => cs.Id).Contains(id)).ToList();
            if (toUnlink.Count > 0)
            {
                await dbContext.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM \"ArchetypeSpells\" WHERE \"ArchetypesId\" = {archetype.Id} AND \"SpellsId\" = ANY({toUnlink.ToArray()})");
            }
        }
    }

    private async Task SynchronizeSpells(Archetype archetypeFromDb, List<Spell> fromCode, RoleRollsDbContext context)
    {
        archetypeFromDb.Spells ??= [];
        var codeIds = new HashSet<Guid>();

        foreach (var codeSpell in fromCode)
        {
            // Spells defined in code may not carry stable IDs; try to reuse existing ones by Id or Name
            var existing = await context.Spells
                .Include(s => s.Circles)
                .FirstOrDefaultAsync(s => s.Id == codeSpell.Id);

            if (existing == null)
            {
                existing = archetypeFromDb.Spells.FirstOrDefault(s => s.Name == codeSpell.Name)
                           ?? await context.Spells
                               .Include(s => s.Circles)
                               .FirstOrDefaultAsync(s => s.Name == codeSpell.Name);

                if (existing != null)
                {
                    // Pin the in-code spell to the persisted Id so we don't try to change primary keys
                    codeSpell.Id = existing.Id;
                }
            }

            if (existing == null)
            {
                if (codeSpell.Id == Guid.Empty)
                {
                    throw new InvalidOperationException($"Spell '{codeSpell.Name}' must have a fixed Id in code.");
                }

                existing = codeSpell;
                await context.Spells.AddAsync(existing);
            }
            else
            {
                existing.Name = codeSpell.Name;
                existing.Description = codeSpell.Description;
                existing.ExpansionId = codeSpell.ExpansionId;
            }

            await SynchronizeSpellCircles(existing, codeSpell.Circles?.ToList() ?? new List<SpellCircle>(), context);
            if (!archetypeFromDb.Spells.Any(s => s.Id == existing.Id))
            {
                archetypeFromDb.Spells.Add(existing);
            }

            codeIds.Add(existing.Id);
        }

        foreach (var dbSpell in archetypeFromDb.Spells.Where(s => !codeIds.Contains(s.Id)).ToList())
        {
            archetypeFromDb.Spells.Remove(dbSpell);
        }
    }

    private async Task SynchronizeSpellCircles(Spell dbSpell, List<SpellCircle> codeCircles, RoleRollsDbContext context)
    {
        dbSpell.Circles ??= new List<SpellCircle>();
        var codeIds = new HashSet<Guid>();

        foreach (var codeCircle in codeCircles)
        {
            if (codeCircle.Id == Guid.Empty)
            {
                throw new InvalidOperationException(
                    $"Spell circle '{dbSpell.Name}' circle {codeCircle.Circle} must have a fixed Id in code.");
            }

            codeIds.Add(codeCircle.Id);

            var dbCircle = dbSpell.Circles.FirstOrDefault(c => c.Id == codeCircle.Id)
                           ?? await context.SpellCircles.FirstOrDefaultAsync(c => c.Id == codeCircle.Id);

            if (dbCircle == null)
            {
                codeCircle.SpellId = dbSpell.Id;
                dbSpell.Circles.Add(codeCircle);
                await context.SpellCircles.AddAsync(codeCircle);
            }
            else
            {
                dbCircle.Title = codeCircle.Title;
                dbCircle.InGameDescription = codeCircle.InGameDescription;
                dbCircle.EffectDescription = codeCircle.EffectDescription;
                dbCircle.CastingTime = codeCircle.CastingTime;
                dbCircle.Duration = codeCircle.Duration;
                dbCircle.AreaOfEffect = codeCircle.AreaOfEffect;
                dbCircle.Requirements = codeCircle.Requirements;

                // If the circle wasn't already tracked, mark it for update
                if (context.Entry(dbCircle).State == EntityState.Detached)
                {
                    context.SpellCircles.Attach(dbCircle);
                    context.Entry(dbCircle).State = EntityState.Modified;
                }
            }
        }

        foreach (var dbCircle in dbSpell.Circles.Where(c => !codeIds.Contains(c.Id)).ToList())
        {
            dbSpell.Circles.Remove(dbCircle);
            context.SpellCircles.Remove(dbCircle);
        }
    }
}


