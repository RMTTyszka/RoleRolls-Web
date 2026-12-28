using Microsoft.EntityFrameworkCore;
using RoleRollsPocketEdition.Core.Abstractions;
using RoleRollsPocketEdition.Core.Authentication.Application.Services;
using RoleRollsPocketEdition.Expansions.Models;
using RoleRollsPocketEdition.Infrastructure;

namespace RoleRollsPocketEdition.Expansions.Services;

public enum ExpansionChangeStatus
{
    Ok,
    NotFound,
    InUse
}

public record ExpansionChange(ExpansionChangeStatus Status, List<string>? UsedBy = null);

public interface IExpansionService
{
    Task<List<ExpansionModel>> GetListAsync(Guid campaignId);

    /// <summary>An expansion cannot be turned off while a creature of the campaign uses its content.</summary>
    Task<ExpansionChange> SetActiveAsync(Guid campaignId, Guid expansionId, bool active);

    /// <summary>
    /// Expansions that open extra content of a template for the current user. Empty without a campaign, so
    /// that only the base content is listed.
    /// </summary>
    Task<List<Guid>> GetActiveIdsAsync(Guid templateId, Guid? campaignId);
}

public class ExpansionService : IExpansionService, ITransientDependency
{
    private readonly RoleRollsDbContext _dbContext;
    private readonly ICurrentUser _currentUser;

    public ExpansionService(RoleRollsDbContext dbContext, ICurrentUser currentUser)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
    }

    public async Task<List<ExpansionModel>> GetListAsync(Guid campaignId)
    {
        var expansions = await _dbContext.Expansions
            .AsNoTracking()
            .Where(expansion => _dbContext.Campaigns.Any(campaign =>
                campaign.Id == campaignId && campaign.CampaignTemplateId == expansion.CampaignTemplateId))
            .OrderBy(expansion => expansion.Name)
            .Select(expansion => new ExpansionModel
            {
                Id = expansion.Id,
                Name = expansion.Name,
                Description = expansion.Description,
                Active = expansion.Campaigns.Any(campaign => campaign.Id == campaignId)
            })
            .ToListAsync();

        foreach (var expansion in expansions)
        {
            expansion.CreatureTypes = await _dbContext.CreatureTypes
                .Where(creatureType => creatureType.ExpansionId == expansion.Id)
                .Select(creatureType => creatureType.Name)
                .OrderBy(name => name)
                .ToListAsync();
            expansion.Archetypes = await _dbContext.Archetypes
                .Where(archetype => archetype.ExpansionId == expansion.Id)
                .Select(archetype => archetype.Name)
                .OrderBy(name => name)
                .ToListAsync();
            var powers = await _dbContext.ArchertypePowerDescriptions
                .Where(power => power.ExpansionId == expansion.Id)
                .Select(power => power.Name)
                .ToListAsync();
            var spells = await _dbContext.Spells
                .Where(spell => spell.ExpansionId == expansion.Id)
                .Select(spell => spell.Name)
                .ToListAsync();
            expansion.Powers = powers.Concat(spells).OrderBy(name => name).ToList();
        }

        return expansions;
    }

    public async Task<ExpansionChange> SetActiveAsync(Guid campaignId, Guid expansionId, bool active)
    {
        var campaign = await _dbContext.Campaigns
            .Include(campaign => campaign.Expansions)
            .FirstAsync(campaign => campaign.Id == campaignId);
        var expansion = await _dbContext.Expansions.FirstOrDefaultAsync(expansion =>
            expansion.Id == expansionId && expansion.CampaignTemplateId == campaign.CampaignTemplateId);
        if (expansion is null)
        {
            return new ExpansionChange(ExpansionChangeStatus.NotFound);
        }

        if (!active)
        {
            var usedBy = await _dbContext.Creatures
                // Also a base archetype that received powers or spells from the expansion, at any level.
                .Where(creature => creature.CampaignId == campaignId &&
                                   (creature.Archetype!.ExpansionId == expansionId ||
                                    creature.Archetype!.PowerDescriptions.Any(power =>
                                        power.ExpansionId == expansionId) ||
                                    creature.Archetype!.Spells.Any(spell => spell.ExpansionId == expansionId) ||
                                    creature.CreatureType!.ExpansionId == expansionId))
                .Select(creature => creature.Name)
                .OrderBy(name => name)
                .ToListAsync();
            if (usedBy.Count > 0)
            {
                return new ExpansionChange(ExpansionChangeStatus.InUse, usedBy);
            }

            campaign.Expansions.Remove(expansion);
        }
        else if (!campaign.Expansions.Contains(expansion))
        {
            campaign.Expansions.Add(expansion);
        }

        await _dbContext.SaveChangesAsync();
        return new ExpansionChange(ExpansionChangeStatus.Ok);
    }

    public async Task<List<Guid>> GetActiveIdsAsync(Guid templateId, Guid? campaignId)
    {
        if (campaignId is null)
        {
            return [];
        }

        var userId = _currentUser.User.Id;
        return await _dbContext.Campaigns
            .Where(campaign => campaign.Id == campaignId && campaign.CampaignTemplateId == templateId &&
                               (campaign.MasterId == userId || _dbContext.CampaignPlayers.Any(player =>
                                   player.CampaignId == campaign.Id && player.PlayerId == userId)))
            .SelectMany(campaign => campaign.Expansions)
            .Select(expansion => expansion.Id)
            .ToListAsync();
    }
}
