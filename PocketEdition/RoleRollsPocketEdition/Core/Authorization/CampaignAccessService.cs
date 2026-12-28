using Microsoft.EntityFrameworkCore;
using RoleRollsPocketEdition.Core.Abstractions;
using RoleRollsPocketEdition.Infrastructure;

namespace RoleRollsPocketEdition.Core.Authorization;

public enum CampaignRole
{
    None = 0,
    Player = 1,
    Master = 2
}

public interface ICampaignAccessService
{
    /// <summary>Returns null when the campaign does not exist.</summary>
    Task<CampaignRole?> GetRoleAsync(Guid campaignId, Guid userId);
    Task<CampaignRole?> GetSceneRoleAsync(Guid sceneId, Guid userId);
    Task<bool> SceneBelongsToCampaignAsync(Guid campaignId, Guid sceneId);
    Task<bool> EncounterBelongsToCampaignAsync(Guid campaignId, Guid encounterId);
    Task<bool> CreaturesBelongToCampaignAsync(Guid campaignId, IReadOnlyCollection<Guid> creatureIds);
    Task<bool> IsCreatureOwnerAsync(Guid creatureId, Guid userId);
    Task<bool> IsDefaultTemplateOfCampaignAsync(Guid campaignId);
    Task<TemplateAccess?> GetTemplateAccessAsync(Guid templateId, Guid userId);
    Task<Guid?> GetItemTemplateCampaignIdAsync(Guid itemTemplateId);
    Task<bool> CanReadItemAsync(Guid itemId, Guid userId);
}

public record TemplateAccess(bool IsDefault, bool IsInUse, CampaignRole Role)
{
    public bool CanRead => IsDefault || Role != CampaignRole.None;

    // Default templates are shared by every campaign and are maintained by the seed only.
    public bool CanEdit => !IsDefault && Role == CampaignRole.Master;

    // Templates have no owner of their own: until a campaign uses one, whoever knows its id may adopt it.
    public bool CanAttach => IsDefault || !IsInUse || Role == CampaignRole.Master;
}

public class CampaignAccessService : ICampaignAccessService, ITransientDependency
{
    private readonly RoleRollsDbContext _dbContext;

    public CampaignAccessService(RoleRollsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CampaignRole?> GetRoleAsync(Guid campaignId, Guid userId)
    {
        var campaign = await _dbContext.Campaigns
            .Where(campaign => campaign.Id == campaignId)
            .Select(campaign => new
            {
                IsMaster = campaign.MasterId == userId,
                IsPlayer = _dbContext.CampaignPlayers.Any(player =>
                    player.CampaignId == campaign.Id && player.PlayerId == userId)
            })
            .FirstOrDefaultAsync();

        return campaign is null ? null : ToRole(campaign.IsMaster, campaign.IsPlayer);
    }

    public async Task<CampaignRole?> GetSceneRoleAsync(Guid sceneId, Guid userId)
    {
        var campaignId = await _dbContext.CampaignScenes
            .Where(scene => scene.Id == sceneId)
            .Select(scene => (Guid?)scene.CampaignId)
            .FirstOrDefaultAsync();

        return campaignId is null ? null : await GetRoleAsync(campaignId.Value, userId);
    }

    public Task<bool> SceneBelongsToCampaignAsync(Guid campaignId, Guid sceneId)
    {
        return _dbContext.CampaignScenes.AnyAsync(scene => scene.Id == sceneId && scene.CampaignId == campaignId);
    }

    public Task<bool> EncounterBelongsToCampaignAsync(Guid campaignId, Guid encounterId)
    {
        return _dbContext.Encounters.AnyAsync(encounter =>
            encounter.Id == encounterId && encounter.Campaign.Id == campaignId);
    }

    public async Task<bool> CreaturesBelongToCampaignAsync(Guid campaignId, IReadOnlyCollection<Guid> creatureIds)
    {
        var distinctIds = creatureIds.Distinct().ToList();
        var found = await _dbContext.Creatures.CountAsync(creature =>
            distinctIds.Contains(creature.Id) && creature.CampaignId == campaignId);
        return found == distinctIds.Count;
    }

    public Task<bool> IsCreatureOwnerAsync(Guid creatureId, Guid userId)
    {
        return _dbContext.Creatures.AnyAsync(creature => creature.Id == creatureId && creature.OwnerId == userId);
    }

    public Task<bool> IsDefaultTemplateOfCampaignAsync(Guid campaignId)
    {
        return _dbContext.Campaigns.AnyAsync(campaign =>
            campaign.Id == campaignId && campaign.CampaignTemplate.Default);
    }

    public async Task<TemplateAccess?> GetTemplateAccessAsync(Guid templateId, Guid userId)
    {
        var template = await _dbContext.CampaignTemplates
            .Where(template => template.Id == templateId)
            .Select(template => new
            {
                template.Default,
                IsInUse = _dbContext.Campaigns.Any(campaign => campaign.CampaignTemplateId == template.Id),
                IsMaster = _dbContext.Campaigns.Any(campaign =>
                    campaign.CampaignTemplateId == template.Id && campaign.MasterId == userId),
                IsPlayer = _dbContext.Campaigns.Any(campaign =>
                    campaign.CampaignTemplateId == template.Id &&
                    _dbContext.CampaignPlayers.Any(player =>
                        player.CampaignId == campaign.Id && player.PlayerId == userId))
            })
            .FirstOrDefaultAsync();

        return template is null
            ? null
            : new TemplateAccess(template.Default, template.IsInUse, ToRole(template.IsMaster, template.IsPlayer));
    }

    public Task<Guid?> GetItemTemplateCampaignIdAsync(Guid itemTemplateId)
    {
        return _dbContext.ItemTemplates
            .Where(template => template.Id == itemTemplateId)
            .Select(template => (Guid?)template.CampaignId)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CanReadItemAsync(Guid itemId, Guid userId)
    {
        var creatureId = await _dbContext.Inventory
            .Where(inventory => inventory.Items.Any(item => item.Id == itemId))
            .Select(inventory => (Guid?)inventory.CreatureId)
            .FirstOrDefaultAsync()
            ?? await _dbContext.Equipment
                .Where(equipment => equipment.MainHandId == itemId || equipment.OffHandId == itemId ||
                                    equipment.HeadId == itemId || equipment.ChestId == itemId ||
                                    equipment.FeetId == itemId || equipment.ArmsId == itemId ||
                                    equipment.HandsId == itemId || equipment.WaistId == itemId ||
                                    equipment.NeckId == itemId || equipment.LeftRingId == itemId ||
                                    equipment.RightRingId == itemId)
                .Select(equipment => (Guid?)equipment.CreatureId)
                .FirstOrDefaultAsync();

        return creatureId is not null && await _dbContext.Creatures.AnyAsync(creature =>
            creature.Id == creatureId && (creature.OwnerId == userId || creature.Campaign.MasterId == userId));
    }

    private static CampaignRole ToRole(bool isMaster, bool isPlayer)
    {
        if (isMaster)
            return CampaignRole.Master;

        return isPlayer ? CampaignRole.Player : CampaignRole.None;
    }
}
