using Microsoft.EntityFrameworkCore;
using RoleRollsPocketEdition.Core.Abstractions;
using RoleRollsPocketEdition.Infrastructure;
using RoleRollsPocketEdition.Powers.Entities;
using RoleRollsPocketEdition.Scenes.Entities;

namespace RoleRollsPocketEdition.Attacks.Maneuvers;

public interface ICombatManeuverService
{
    Task<CombatManeuversModel> Get(Guid campaignId, Guid sceneId);

    /// <summary>The maneuver chosen for an attack, already checked. Null when none was chosen.</summary>
    Task<PowerTemplate?> ForAttack(Guid campaignId, Guid sceneId, Guid attackerId, Guid? maneuverId, Guid? allyId,
        bool rangedWeapon);

    /// <summary>What the maneuvers in the scene change in the evasion of a creature.</summary>
    Task<RollModifiers> EvasionModifiers(Guid campaignId, Guid sceneId, Guid creatureId);

    /// <summary>Replaces the creature's maneuver. Call after its action is resolved.</summary>
    Task SetStance(Guid sceneId, Guid creatureId, PowerTemplate? maneuver, Guid? allyId);

    /// <summary>Takes a full action maneuver, or drops the current maneuver when none is given.</summary>
    Task<string?> Use(Guid campaignId, Guid sceneId, Guid creatureId, CombatManeuverInput input);
}

public class CombatManeuverService : ICombatManeuverService, ITransientDependency
{
    private readonly RoleRollsDbContext _context;

    public CombatManeuverService(RoleRollsDbContext context)
    {
        _context = context;
    }

    public async Task<CombatManeuversModel> Get(Guid campaignId, Guid sceneId)
    {
        var maneuvers = await LoadManeuvers(campaignId);
        var stances = await _context.SceneCreatures
            .AsNoTracking()
            .Where(creature => creature.SceneId == sceneId && creature.ManeuverId != null)
            .Select(creature => new CombatManeuverStanceModel
            {
                CreatureId = creature.CreatureId,
                ManeuverId = creature.ManeuverId!.Value,
                AllyId = creature.ManeuverAllyId
            })
            .ToListAsync();

        return new CombatManeuversModel
        {
            Maneuvers = maneuvers
                .Select(maneuver => new CombatManeuverModel
                {
                    Id = maneuver.Id,
                    Name = maneuver.Name,
                    IsFullAction = maneuver.IsFullAction(),
                    NeedsAlly = maneuver.NeedsAlly(),
                    RequiresRangedWeapon = maneuver.RequiresRangedWeapon(),
                    Hit = maneuver.Hit(),
                    Evasion = maneuver.OwnEvasion(),
                    AllyEvasion = maneuver.AllyEvasion()
                })
                .OrderBy(maneuver => maneuver.Name)
                .ToList(),
            Stances = stances.DistinctBy(stance => stance.CreatureId).ToList()
        };
    }

    public async Task<PowerTemplate?> ForAttack(Guid campaignId, Guid sceneId, Guid attackerId, Guid? maneuverId,
        Guid? allyId, bool rangedWeapon)
    {
        if (maneuverId is null)
        {
            return null;
        }

        var maneuver = await Find(campaignId, maneuverId.Value);
        if (maneuver.IsFullAction())
        {
            throw new CombatManeuverException($"{maneuver.Name} takes a full action: it cannot be used with an attack.");
        }

        if (maneuver.RequiresRangedWeapon() && !rangedWeapon)
        {
            throw new CombatManeuverException($"{maneuver.Name} needs a ranged weapon.");
        }

        await CheckAlly(sceneId, attackerId, maneuver, allyId);
        return maneuver;
    }

    public async Task<RollModifiers> EvasionModifiers(Guid campaignId, Guid sceneId, Guid creatureId)
    {
        var sources = await _context.SceneCreatures
            .AsNoTracking()
            .Where(creature => creature.SceneId == sceneId && creature.ManeuverId != null &&
                               (creature.CreatureId == creatureId || creature.ManeuverAllyId == creatureId))
            .Select(creature => new { creature.CreatureId, ManeuverId = creature.ManeuverId!.Value, creature.ManeuverAllyId })
            .ToListAsync();
        if (sources.Count == 0)
        {
            return default;
        }

        var maneuvers = (await LoadManeuvers(campaignId)).ToDictionary(maneuver => maneuver.Id);
        var modifiers = new RollModifiers();
        foreach (var source in sources.Distinct())
        {
            if (!maneuvers.TryGetValue(source.ManeuverId, out var maneuver))
            {
                continue;
            }

            modifiers = modifiers.Combine(source.CreatureId == creatureId
                ? maneuver.OwnEvasion()
                : maneuver.AllyEvasion());
        }

        return modifiers;
    }

    public async Task SetStance(Guid sceneId, Guid creatureId, PowerTemplate? maneuver, Guid? allyId)
    {
        var sceneCreatures = await SceneCreatures(sceneId, creatureId).ToListAsync();
        foreach (var sceneCreature in sceneCreatures)
        {
            sceneCreature.ManeuverId = maneuver?.Id;
            sceneCreature.ManeuverAllyId = maneuver is not null && maneuver.NeedsAlly() ? allyId : null;
        }

        await _context.SaveChangesAsync();
    }

    public async Task<string?> Use(Guid campaignId, Guid sceneId, Guid creatureId, CombatManeuverInput input)
    {
        if (!await SceneCreatures(sceneId, creatureId).AnyAsync())
        {
            throw new CombatManeuverException("The creature is not in this scene.");
        }

        PowerTemplate? maneuver = null;
        if (input.ManeuverId is not null)
        {
            maneuver = await Find(campaignId, input.ManeuverId.Value);
            if (!maneuver.IsFullAction())
            {
                throw new CombatManeuverException($"{maneuver.Name} is chosen together with an attack.");
            }

            await CheckAlly(sceneId, creatureId, maneuver, input.AllyId);
        }

        await SetStance(sceneId, creatureId, maneuver, input.AllyId);
        return maneuver?.Name;
    }

    private IQueryable<SceneCreature> SceneCreatures(Guid sceneId, Guid creatureId) =>
        _context.SceneCreatures.Where(creature => creature.SceneId == sceneId && creature.CreatureId == creatureId);

    private async Task CheckAlly(Guid sceneId, Guid creatureId, PowerTemplate maneuver, Guid? allyId)
    {
        if (!maneuver.NeedsAlly())
        {
            return;
        }

        if (allyId is null || allyId == creatureId || !await SceneCreatures(sceneId, allyId.Value).AnyAsync())
        {
            throw new CombatManeuverException($"{maneuver.Name} needs an ally in this scene.");
        }
    }

    private async Task<PowerTemplate> Find(Guid campaignId, Guid maneuverId) =>
        (await LoadManeuvers(campaignId)).FirstOrDefault(maneuver => maneuver.Id == maneuverId) ??
        throw new CombatManeuverException("This campaign does not have that maneuver.");

    private Task<List<PowerTemplate>> LoadManeuvers(Guid campaignId) =>
        _context.Campaigns
            .AsNoTracking()
            .Where(campaign => campaign.Id == campaignId)
            .SelectMany(campaign => campaign.CampaignTemplate.CombatManeuvers)
            .Include(maneuver => maneuver.Bonuses)
            .ToListAsync();
}
