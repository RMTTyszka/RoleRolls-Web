using Microsoft.EntityFrameworkCore;
using RoleRollsPocketEdition.Campaigns;
using RoleRollsPocketEdition.Core.Abstractions;
using RoleRollsPocketEdition.Core.Authentication.Application.Services;
using RoleRollsPocketEdition.Creatures.Entities;
using RoleRollsPocketEdition.Creatures.Models;
using RoleRollsPocketEdition.Expansions;
using RoleRollsPocketEdition.Infrastructure;

namespace RoleRollsPocketEdition.Creatures.Services;

public interface ICreatureBuilderService
{
    Task<CreatureUpdateValidationResult> BuildCreature(Guid campaignId, CreatureModel creatureModel);
    /// <summary>Copies of existing creatures, which keep their level and points even above today's limits.</summary>
    Task<List<CreatureUpdateValidationResult>> BuildCopies(Guid campaignId, List<CreatureModel> creatureModels);

    /// <summary>
    /// Gives the creature the race/type and class of the model, when it has none yet. Only content of its
    /// campaign can be chosen: the base one and that of active expansions.
    /// </summary>
    Task<CreatureUpdateValidationResult> ChooseRaceAndClass(Creature creature, CreatureModel creatureModel);
}

public class CreatureBuilderService : ICreatureBuilderService, ITransientDependency
{
    private readonly ICurrentUser _currentUser;
    private readonly RoleRollsDbContext _dbContext;
    private readonly ICampaignRepository _campaignRepository;

    public CreatureBuilderService(ICurrentUser currentUser, RoleRollsDbContext dbContext, ICampaignRepository campaignRepository)
    {
        _currentUser = currentUser;
        _dbContext = dbContext;
        _campaignRepository = campaignRepository;
    }

    public async Task<CreatureUpdateValidationResult> BuildCreature(Guid campaignId, CreatureModel creatureModel)
    {
        var ownerId = _currentUser.User.Id;
        var campaign = await _dbContext.Campaigns.FindAsync(campaignId)
                      ?? throw new InvalidOperationException($"Campaign {campaignId} was not found.");
        var creatureTemplate = await _campaignRepository.GetCreatureTemplateAggregateAsync(campaign.CampaignTemplateId);
        var creature = creatureTemplate.InstantiateCreature(creatureModel.Name, creatureModel.Id, campaignId, creatureModel.Category,
            ownerId, creatureModel.IsTemplate);
        var result = creature.Update(creatureModel);
        if (result.Validation == CreatureUpdateValidation.Ok)
        {
            var choice = await ChooseRaceAndClass(creature, creatureModel);
            if (choice.Validation != CreatureUpdateValidation.Ok)
            {
                return choice;
            }

            creature.FullRestore();
            return new CreatureUpdateValidationResult(CreatureUpdateValidation.Ok, null)
            {
                Creature = creature,
            };
        }

        return result;

    }
    public async Task<List<CreatureUpdateValidationResult>> BuildCopies(Guid campaignId, List<CreatureModel> creatureModels)
    {
        var output = new List<CreatureUpdateValidationResult>();
        var ownerId = _currentUser.User.Id;
        var campaign = await _dbContext.Campaigns.FindAsync(campaignId)
                      ?? throw new InvalidOperationException($"Campaign {campaignId} was not found.");
        var creatureTemplate = await _campaignRepository.GetCreatureTemplateAggregateAsync(campaign.CampaignTemplateId);
        var creatures = creatureModels.Select(c => creatureTemplate.InstantiateCreature(c.Name, c.Id, campaignId, c.Category,
            ownerId, c.IsTemplate)).ToList();
        foreach (var creature in creatures)
        {
            var model = creatureModels.First(c => c.Id == creature.Id);
            creature.CopyProgression(model);
            var result = creature.Update(model);
            if (result.Validation == CreatureUpdateValidation.Ok)
            {
                // A copy keeps what its source already is, whatever side it is copied to.
                var choice = await Choose(creature, model, campaignId, checkCategory: false);
                if (choice.Validation != CreatureUpdateValidation.Ok)
                {
                    continue;
                }

                creature.FullRestore();
                output.Add(new CreatureUpdateValidationResult(CreatureUpdateValidation.Ok, null)
                {
                    Creature = creature,
                });
            }
        }
        return output;

    }

    public Task<CreatureUpdateValidationResult> ChooseRaceAndClass(Creature creature, CreatureModel creatureModel) =>
        Choose(creature, creatureModel, creature.CampaignId, checkCategory: true);

    private async Task<CreatureUpdateValidationResult> Choose(Creature creature, CreatureModel creatureModel,
        Guid campaignId, bool checkCategory)
    {
        var newType = creature.CreatureType is null ? creatureModel.CreatureType?.Id : null;
        var newArchetype = creature.Archetype is null ? creatureModel.Archetype?.Id : null;
        if (newType is null && newArchetype is null)
        {
            return new CreatureUpdateValidationResult(CreatureUpdateValidation.Ok, null);
        }

        var campaign = await _dbContext.Campaigns
            .Where(campaign => campaign.Id == campaignId)
            .Select(campaign => new
            {
                campaign.CampaignTemplateId,
                ExpansionIds = campaign.Expansions.Select(expansion => expansion.Id).ToList()
            })
            .FirstAsync();

        if (newType is not null)
        {
            var creatureType = await _dbContext.CreatureTypes.FirstOrDefaultAsync(type =>
                type.Id == newType && type.CampaignTemplateId == campaign.CampaignTemplateId);
            if (creatureType is null ||
                !ExpansionContent.IsAvailable(creatureType.ExpansionId, campaign.ExpansionIds) ||
                (checkCategory && !creatureType.CanBeChosenBy(creature.Category)))
            {
                return new CreatureUpdateValidationResult(CreatureUpdateValidation.InvalidModel, "CreatureType");
            }

            creature.CreatureType = creatureType;
        }

        if (newArchetype is not null)
        {
            var archetype = await _dbContext.Archetypes.FirstOrDefaultAsync(archetype =>
                archetype.Id == newArchetype && archetype.CampaignTemplateId == campaign.CampaignTemplateId);
            if (archetype is null || !ExpansionContent.IsAvailable(archetype.ExpansionId, campaign.ExpansionIds))
            {
                return new CreatureUpdateValidationResult(CreatureUpdateValidation.InvalidModel, "Archetype");
            }

            creature.Archetype = archetype;
        }

        return new CreatureUpdateValidationResult(CreatureUpdateValidation.Ok, null);
    }
}
