using Microsoft.EntityFrameworkCore;
using RoleRollsPocketEdition.Bonuses.Models;
using RoleRollsPocketEdition.Core.Abstractions;
using RoleRollsPocketEdition.Core.Dtos;
using RoleRollsPocketEdition.CreatureTypes.Models;
using RoleRollsPocketEdition.CreatureTypes.Entities;
using RoleRollsPocketEdition.Expansions.Services;
using RoleRollsPocketEdition.CreatureTypes.Validations;
using RoleRollsPocketEdition.Infrastructure;

namespace RoleRollsPocketEdition.CreatureTypes.Services;

public interface ICreatureTypeService
{
    Task<CreatureTypeModel> GetAsync(Guid campaignTemplateId, Guid id, Guid? campaignId = null);
    Task<PagedResult<CreatureTypeModel>> GetListAsync(Guid campaignTemplateId, PagedRequestInput input,
        Guid? campaignId = null);
    Task<CreatureTypeValidationResult> CreateAsync(Guid campaignTemplateId, CreatureTypeModel model);
    Task<CreatureTypeValidationResult> UpdateAsync(Guid templateId, Guid creatureTypeId, CreatureTypeModel model);
    Task<CreatureTypeValidationResult> RemoveAsync(Guid campaignTemplateId, Guid creatureTypeId);

    public Task<CreatureTypeValidationResult> AddBonus(Guid templateId, Guid creatureTypeId, BonusModel bonus);

    public Task<CreatureTypeValidationResult> UpdateBonus(Guid templateId, Guid creatureTypeId, BonusModel bonus);

    public Task<CreatureTypeValidationResult> RemoveBonus(Guid templateId, Guid creatureTypeId, Guid bonusId);
}

public class CreatureTypeService : ICreatureTypeService, ITransientDependency
{
    private readonly RoleRollsDbContext _dbContext;

    private readonly IExpansionService _expansionService;

    public CreatureTypeService(RoleRollsDbContext dbContext, IExpansionService expansionService)
    {
        _dbContext = dbContext;
        _expansionService = expansionService;
    }

    public async Task<CreatureTypeModel> GetAsync(Guid campaignTemplateId, Guid id, Guid? campaignId = null)
    {
        var active = await _expansionService.GetActiveIdsAsync(campaignTemplateId, campaignId);
        var creatureType = await QueryAvailable(campaignTemplateId, active)
            .FirstAsync(creatureType => creatureType.Id == id);

        return new CreatureTypeModel(creatureType);
    }

    public async Task<PagedResult<CreatureTypeModel>> GetListAsync(Guid campaignTemplateId, PagedRequestInput input,
        Guid? campaignId = null)
    {
        var active = await _expansionService.GetActiveIdsAsync(campaignTemplateId, campaignId);
        var query = QueryAvailable(campaignTemplateId, active);

        if (!string.IsNullOrEmpty(input.Filter))
        {
            query = query.Where(creatureType => creatureType.Name.Contains(input.Filter));
        }

        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(creatureType => creatureType.Name)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount)
            .ToListAsync();

        return new PagedResult<CreatureTypeModel>
        {
            Items = items.Select(creatureType => new CreatureTypeModel(creatureType)).ToList(),
            TotalCount = totalCount
        };
    }

    private IQueryable<CreatureType> QueryAvailable(Guid campaignTemplateId, List<Guid> activeExpansionIds)
    {
        return _dbContext.CreatureTypes
            .AsNoTracking()
            .Where(creatureType => creatureType.CampaignTemplateId == campaignTemplateId &&
                                   (creatureType.ExpansionId == null ||
                                    activeExpansionIds.Contains(creatureType.ExpansionId.Value)));
    }

    public async Task<CreatureTypeValidationResult> CreateAsync(Guid campaignTemplateId, CreatureTypeModel model)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.CreatureTypes)
            .FirstAsync(template => template.Id == campaignTemplateId);

        await template.AddCreatureTypeAsync(model, _dbContext);
        _dbContext.CampaignTemplates.Update(template);
        await _dbContext.SaveChangesAsync();
        return CreatureTypeValidationResult.Ok;
    }

    public async Task<CreatureTypeValidationResult> UpdateAsync(Guid templateId, Guid creatureTypeId, CreatureTypeModel model)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.CreatureTypes)
            .FirstAsync(template => template.Id == templateId);
        
        await template.UpdateCreatureType(creatureTypeId, model, _dbContext);
        _dbContext.CampaignTemplates.Update(template);
        await _dbContext.SaveChangesAsync();
        return CreatureTypeValidationResult.Ok;
    }

    public async Task<CreatureTypeValidationResult> RemoveAsync(Guid campaignTemplateId, Guid creatureTypeId)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.CreatureTypes)
            .FirstAsync(template => template.Id == campaignTemplateId);
        template.RemoveCreatureType(creatureTypeId, _dbContext);
        _dbContext.CampaignTemplates.Update(template);
        await _dbContext.SaveChangesAsync();
        return CreatureTypeValidationResult.Ok;
    }
    public async Task<CreatureTypeValidationResult> AddBonus(Guid templateId, Guid creatureTypeId, BonusModel bonus)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.CreatureTypes)
            .FirstAsync(template => template.Id == templateId);
        var creatureType = template.CreatureTypes.First(t => t.Id == creatureTypeId);
        await creatureType.AddBonus(bonus, _dbContext);
        await _dbContext.SaveChangesAsync();
        return CreatureTypeValidationResult.Ok;
    }   
    public async Task<CreatureTypeValidationResult> UpdateBonus(Guid templateId, Guid creatureTypeId, BonusModel bonus)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.CreatureTypes)
            .FirstAsync(template => template.Id == templateId);
        var creatureType = template.CreatureTypes.First(t => t.Id == creatureTypeId);
        creatureType.UpdateBonus(bonus);
        await _dbContext.SaveChangesAsync();
        return CreatureTypeValidationResult.Ok;
    }    
    public async Task<CreatureTypeValidationResult> RemoveBonus(Guid templateId, Guid creatureTypeId, Guid bonusId)
    {
        var template = await _dbContext.CampaignTemplates
            .Include(template => template.CreatureTypes)
            .FirstAsync(template => template.Id == templateId);
        var creatureType = template.CreatureTypes.First(t => t.Id == creatureTypeId);
        creatureType.RemoveBonus(bonusId);
        await _dbContext.SaveChangesAsync();
        return CreatureTypeValidationResult.Ok;
    }
}
