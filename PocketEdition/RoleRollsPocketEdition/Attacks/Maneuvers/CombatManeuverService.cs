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

    /// <summary>What the creature's lasting maneuver changes in every attack it makes.</summary>
    Task<RollModifiers> LastingHitModifiers(Guid campaignId, Guid sceneId, Guid creatureId);

    /// <summary>
    /// Records the creature's action: ends the maneuver of the previous one and keeps the lasting one. Call after
    /// the action is resolved.
    /// </summary>
    Task RegisterAction(Guid sceneId, Guid creatureId, PowerTemplate? maneuver, Guid? allyId);

    /// <summary>Takes a full action maneuver, or ends the creature's maneuvers when none is given.</summary>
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
        var sceneCreatures = await _context.SceneCreatures
            .AsNoTracking()
            .Where(creature => creature.SceneId == sceneId &&
                               (creature.ManeuverId != null || creature.LastingManeuverId != null))
            .ToListAsync();
        var stances = sceneCreatures
            .SelectMany(creature => Stances(creature))
            .DistinctBy(stance => (stance.CreatureId, stance.ManeuverId))
            .ToList();

        return new CombatManeuversModel
        {
            Maneuvers = maneuvers
                .Select(maneuver => new CombatManeuverModel
                {
                    Id = maneuver.Id,
                    Name = maneuver.Name,
                    IsFullAction = maneuver.IsFullAction(),
                    NeedsAlly = maneuver.NeedsAlly(),
                    RequiresRangedWeapon = maneuver.RequiresRangedWeapon,
                    IsLasting = maneuver.IsLasting(),
                    Hit = maneuver.Hit(),
                    Evasion = maneuver.OwnEvasion(),
                    AllyEvasion = maneuver.AllyEvasion()
                })
                .OrderBy(maneuver => maneuver.Name)
                .ToList(),
            Stances = stances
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

        if (maneuver.RequiresRangedWeapon && !rangedWeapon)
        {
            throw new CombatManeuverException($"{maneuver.Name} needs a ranged weapon.");
        }

        await CheckAlly(sceneId, attackerId, maneuver, allyId);
        return maneuver;
    }

    public async Task<RollModifiers> EvasionModifiers(Guid campaignId, Guid sceneId, Guid creatureId)
    {
        var sceneCreatures = await _context.SceneCreatures
            .AsNoTracking()
            .Where(creature => creature.SceneId == sceneId &&
                               (creature.ManeuverId != null || creature.LastingManeuverId != null) &&
                               (creature.CreatureId == creatureId || creature.ManeuverAllyId == creatureId ||
                                creature.LastingManeuverAllyId == creatureId))
            .ToListAsync();
        if (sceneCreatures.Count == 0)
        {
            return default;
        }

        var maneuvers = (await LoadManeuvers(campaignId)).ToDictionary(maneuver => maneuver.Id);
        var modifiers = new RollModifiers();
        var stances = sceneCreatures
            .SelectMany(creature => Stances(creature))
            .DistinctBy(stance => (stance.CreatureId, stance.ManeuverId));
        foreach (var stance in stances)
        {
            if (!maneuvers.TryGetValue(stance.ManeuverId, out var maneuver))
            {
                continue;
            }

            if (stance.CreatureId == creatureId)
            {
                modifiers = modifiers.Combine(maneuver.OwnEvasion());
            }
            else if (stance.AllyId == creatureId)
            {
                modifiers = modifiers.Combine(maneuver.AllyEvasion());
            }
        }

        return modifiers;
    }

    public async Task<RollModifiers> LastingHitModifiers(Guid campaignId, Guid sceneId, Guid creatureId)
    {
        var maneuverId = await SceneCreatures(sceneId, creatureId)
            .AsNoTracking()
            .Where(creature => creature.LastingManeuverId != null)
            .Select(creature => creature.LastingManeuverId)
            .FirstOrDefaultAsync();
        if (maneuverId is null)
        {
            return default;
        }

        var maneuvers = await LoadManeuvers(campaignId);
        return maneuvers.FirstOrDefault(maneuver => maneuver.Id == maneuverId).Hit();
    }

    public async Task RegisterAction(Guid sceneId, Guid creatureId, PowerTemplate? maneuver, Guid? allyId)
    {
        var lasting = maneuver is not null && maneuver.IsLasting();
        var ally = maneuver is not null && maneuver.NeedsAlly() ? allyId : null;
        foreach (var sceneCreature in await SceneCreatures(sceneId, creatureId).ToListAsync())
        {
            sceneCreature.ManeuverId = lasting ? null : maneuver?.Id;
            sceneCreature.ManeuverAllyId = lasting ? null : ally;
            if (lasting)
            {
                sceneCreature.LastingManeuverId = maneuver!.Id;
                sceneCreature.LastingManeuverAllyId = ally;
            }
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

        if (maneuver is null)
        {
            await EndManeuvers(sceneId, creatureId);
        }
        else
        {
            await RegisterAction(sceneId, creatureId, maneuver, input.AllyId);
        }

        return maneuver?.Name;
    }

    private async Task EndManeuvers(Guid sceneId, Guid creatureId)
    {
        foreach (var sceneCreature in await SceneCreatures(sceneId, creatureId).ToListAsync())
        {
            sceneCreature.ManeuverId = null;
            sceneCreature.ManeuverAllyId = null;
            sceneCreature.LastingManeuverId = null;
            sceneCreature.LastingManeuverAllyId = null;
        }

        await _context.SaveChangesAsync();
    }

    private static IEnumerable<CombatManeuverStanceModel> Stances(SceneCreature creature)
    {
        if (creature.ManeuverId is { } maneuverId)
        {
            yield return new CombatManeuverStanceModel
            {
                CreatureId = creature.CreatureId,
                ManeuverId = maneuverId,
                AllyId = creature.ManeuverAllyId
            };
        }

        if (creature.LastingManeuverId is { } lastingId)
        {
            yield return new CombatManeuverStanceModel
            {
                CreatureId = creature.CreatureId,
                ManeuverId = lastingId,
                AllyId = creature.LastingManeuverAllyId
            };
        }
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
