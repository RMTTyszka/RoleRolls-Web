using Microsoft.EntityFrameworkCore;
using RoleRollsPocketEdition.Archetypes.Models;
using RoleRollsPocketEdition.Archetypes.Validations;
using RoleRollsPocketEdition.Bonuses;
using RoleRollsPocketEdition.Bonuses.Models;
using RoleRollsPocketEdition.Core.Abstractions;
using RoleRollsPocketEdition.Core.Dtos;
using RoleRollsPocketEdition.Expansions.Services;
using RoleRollsPocketEdition.Archetypes.Entities;
using RoleRollsPocketEdition.Infrastructure;

namespace RoleRollsPocketEdition.Archetypes.Services;

public interface IArchetypeService
{
    Task<ArchetypeModel> GetAsync(Guid campaignTemplateId, Guid id, Guid? campaignId = null);
    Task<PagedResult<ArchetypeModel>> GetListAsync(Guid campaignTemplateId, PagedRequestInput input,
        Guid? campaignId = null);
    Task<ArchetypeValidationResult> CreateAsync(Guid campaignTemplateId, ArchetypeModel model);
    Task<ArchetypeValidationResult> UpdateAsync(Guid templateId, Guid archetypeId, ArchetypeModel model);
    Task<ArchetypeValidationResult> RemoveAsync(Guid campaignTemplateId, Guid archetypeId);

    public Task<ArchetypeValidationResult> AddBonus(Guid templateId, Guid archetypeId, BonusModel bonus);

    public Task<ArchetypeValidationResult> UpdateBonus(Guid templateId, Guid archetypeId, BonusModel bonus);

    public Task<ArchetypeValidationResult> RemoveBonus(Guid templateId, Guid archetypeId, Guid bonusId);

    Task<ArchetypeValidationResult> AddPowerDescription(Guid templateId, Guid archetypeId,
        PowerDescriptionModel powerDescription);

    Task<ArchetypeValidationResult> UpdatePowerDescription(Guid templateId, Guid archetypeId,
        PowerDescriptionModel powerDescription);
    Task<ArchetypeValidationResult> RemovePowerDescription(Guid templateId, Guid archetypeId, Guid powerDescriptionId);
}


public class ArchetypeService : IArchetypeService, ITransientDependency
{
    private readonly RoleRollsDbContext _dbContext;

    private readonly IExpansionService _expansionService;

    public ArchetypeService(RoleRollsDbContext dbContext, IExpansionService expansionService)
    {
        _dbContext = dbContext;
        _expansionService = expansionService;
    }

    public async Task<ArchetypeModel> GetAsync(Guid campaignTemplateId, Guid id, Guid? campaignId = null)
    {
        var active = await _expansionService.GetActiveIdsAsync(campaignTemplateId, campaignId);
        var archetype = await QueryAvailable(campaignTemplateId, active)
            .FirstAsync(archetype => archetype.Id == id);

        return new ArchetypeModel(archetype, active);
    }

    public async Task<PagedResult<ArchetypeModel>> GetListAsync(Guid campaignTemplateId, PagedRequestInput input,
        Guid? campaignId = null)
    {
        var active = await _expansionService.GetActiveIdsAsync(campaignTemplateId, campaignId);
        var query = QueryAvailable(campaignTemplateId, active);

        if (!string.IsNullOrEmpty(input.Filter))
        {
            query = query.Where(archetype => archetype.Name.Contains(input.Filter));
        }

        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(archetype => archetype.Name)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount)
            .ToListAsync();

        return new PagedResult<ArchetypeModel>
        {
            Items = items.Select(archetype => new ArchetypeModel(archetype, active)).ToList(),
            TotalCount = totalCount
        };
    }

    private IQueryable<Archetype> QueryAvailable(Guid campaignTemplateId, List<Guid> activeExpansionIds)
    {
        return _dbContext.Archetypes
            .AsNoTracking()
            .AsSplitQuery()
            .Include(archetype => archetype.PowerDescriptions)
            .Include(archetype => archetype.Spells)
            .ThenInclude(spell => spell.Circles)
            .Where(archetype => archetype.CampaignTemplateId == campaignTemplateId &&
                                (archetype.ExpansionId == null ||
                                 activeExpansionIds.Contains(archetype.ExpansionId.Value)));
    }

    public async Task<ArchetypeValidationResult> CreateAsync(Guid campaignTemplateId, ArchetypeModel model)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.Archetypes)
            .FirstAsync(template => template.Id == campaignTemplateId);

        await template.AddArchetypeAsync(model, _dbContext);
        _dbContext.CampaignTemplates.Update(template);
        await _dbContext.SaveChangesAsync();
        return ArchetypeValidationResult.Ok;
    }

    public async Task<ArchetypeValidationResult> UpdateAsync(Guid templateId, Guid archetypeId, ArchetypeModel model)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.Archetypes)
            .FirstAsync(template => template.Id == templateId);
        
        await template.UpdateArchetypeAsync(model, _dbContext);
        _dbContext.CampaignTemplates.Update(template);
        await _dbContext.SaveChangesAsync();
        return ArchetypeValidationResult.Ok;
    }

    public async Task<ArchetypeValidationResult> RemoveAsync(Guid campaignTemplateId, Guid archetypeId)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.Archetypes)
            .FirstAsync(template => template.Id == campaignTemplateId);
        template.RemoveArchetype(archetypeId, _dbContext);
        _dbContext.CampaignTemplates.Update(template);
        await _dbContext.SaveChangesAsync();
        return ArchetypeValidationResult.Ok;
    }
    public async Task<ArchetypeValidationResult> AddBonus(Guid templateId, Guid archetypeId, BonusModel bonus)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.Archetypes)
            .FirstAsync(template => template.Id == templateId);
        var archetype = template.Archetypes.First(t => t.Id == archetypeId);
        await archetype.AddBonus(bonus, _dbContext);
        await _dbContext.SaveChangesAsync();
        return ArchetypeValidationResult.Ok;
    }   
    public async Task<ArchetypeValidationResult> UpdateBonus(Guid templateId, Guid archetypeId, BonusModel bonus)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.Archetypes)
            .FirstAsync(template => template.Id == templateId);
        var archetype = template.Archetypes.First(t => t.Id == archetypeId);
        archetype.UpdateBonus(bonus);
        await _dbContext.SaveChangesAsync();
        return ArchetypeValidationResult.Ok;
    }    
    public async Task<ArchetypeValidationResult> RemoveBonus(Guid templateId, Guid archetypeId, Guid bonusId)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.Archetypes)
            .FirstAsync(template => template.Id == templateId);
        var archetype = template.Archetypes.First(t => t.Id == archetypeId);
        archetype.RemoveBonus(bonusId);
        await _dbContext.SaveChangesAsync();
        return ArchetypeValidationResult.Ok;
    }
    public async Task<ArchetypeValidationResult> AddPowerDescription(Guid templateId, Guid archetypeId, PowerDescriptionModel powerDescription)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.Archetypes)
            .ThenInclude(e => e.PowerDescriptions)
            .FirstAsync(template => template.Id == templateId);
        var archetype = template.Archetypes.First(t => t.Id == archetypeId);
        await archetype.AddPowerDescription(powerDescription, _dbContext);
        await _dbContext.SaveChangesAsync();
        return ArchetypeValidationResult.Ok;
    }   
    public async Task<ArchetypeValidationResult> UpdatePowerDescription(Guid templateId, Guid archetypeId, PowerDescriptionModel powerDescription)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.Archetypes)
            .ThenInclude(e => e.PowerDescriptions)
            .FirstAsync(template => template.Id == templateId);
        var archetype = template.Archetypes.First(t => t.Id == archetypeId);
        archetype.UpdatePowerDescription(powerDescription);
        await _dbContext.SaveChangesAsync();
        return ArchetypeValidationResult.Ok;
    }    
    public async Task<ArchetypeValidationResult> RemovePowerDescription(Guid templateId, Guid archetypeId, Guid powerDescriptionId)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.Archetypes)
            .ThenInclude(e => e.PowerDescriptions)
            .FirstAsync(template => template.Id == templateId);
        var archetype = template.Archetypes.First(t => t.Id == archetypeId);
        archetype.RemovePowerDescription(powerDescriptionId);
        await _dbContext.SaveChangesAsync();
        return ArchetypeValidationResult.Ok;
    }
}
