using Microsoft.EntityFrameworkCore;
using RoleRollsPocketEdition.Attacks.Maneuvers;
using RoleRollsPocketEdition.Attacks.Models;
using RoleRollsPocketEdition.Campaigns.Repositories;
using RoleRollsPocketEdition.Core.Abstractions;
using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.Creatures.Entities;
using RoleRollsPocketEdition.Creatures.Models;
using RoleRollsPocketEdition.Infrastructure;
using RoleRollsPocketEdition.Itens;
using RoleRollsPocketEdition.Itens.Configurations;
using RoleRollsPocketEdition.Rolls.Services;
using RoleRollsPocketEdition.Scenes.Services;

namespace RoleRollsPocketEdition.Attacks.Services;

public interface IEvadeService
{
    Task<EvadeResponse> Evade(Guid campaignId, Guid sceneId, Guid defenderId, EvadeInput input);
}

public class EvadeService : IEvadeService, ITransientDependency
{
    private readonly RoleRollsDbContext _context;
    private readonly ICreatureRepository _creatureRepository;
    private readonly IScenesService _scenesService;
    private readonly IDiceRoller _diceRoller;
    private readonly ICombatManeuverService _maneuvers;

    public EvadeService(
        RoleRollsDbContext context,
        ICreatureRepository creatureRepository,
        IScenesService scenesService,
        IDiceRoller diceRoller,
        ICombatManeuverService maneuvers)
    {
        _context = context;
        _creatureRepository = creatureRepository;
        _scenesService = scenesService;
        _diceRoller = diceRoller;
        _maneuvers = maneuvers;
    }

    public async Task<EvadeResponse> Evade(Guid campaignId, Guid sceneId, Guid defenderId, EvadeInput input)
    {
        var defender = await LoadCreature(defenderId);
        var attacker = await LoadCreature(input.AttackerId);
        var itemConfiguration = await LoadItemConfiguration(campaignId);
        var maneuver = await _maneuvers.ForAttack(campaignId, sceneId, input.AttackerId, input.ManeuverId,
            input.ManeuverAllyId, attacker.UsesRangedWeapon(input.WeaponSlot));
        var command = new EvadeCommand
        {
            WeaponSlot = input.WeaponSlot,
            UnarmedCategory = input.UnarmedCategory,
            ItemConfiguration = itemConfiguration,
            VitalityId = input.VitalityId,
            Luck = input.Luck,
            Advantage = input.Advantage,
            AttackerHitModifiers = maneuver.Hit()
                .Combine(await _maneuvers.LastingHitModifiers(campaignId, sceneId, input.AttackerId)),
            EvasionModifiers = await _maneuvers.EvasionModifiers(campaignId, sceneId, defenderId)
        };
        var evadeResult = defender.Evade(attacker, command, _diceRoller);
        evadeResult.ManeuverName = maneuver?.Name;
        await _maneuvers.RegisterAction(sceneId, input.AttackerId, maneuver, input.ManeuverAllyId);

        await _scenesService.ProcessEvadeAction(sceneId, evadeResult);
        return EvadeResponse.From(evadeResult);
    }

    private async Task<Creature> LoadCreature(Guid creatureId)
    {
        var creature = await _creatureRepository.GetFullCreature(creatureId);
        if (creature is null)
        {
            throw new InvalidOperationException($"Creature not found: {creatureId}");
        }

        return creature;
    }

    private async Task<ItemConfiguration> LoadItemConfiguration(Guid campaignId)
    {
        return await _context.Campaigns
            .AsNoTracking()
            .Include(campaign => campaign.CampaignTemplate)
            .ThenInclude(template => template.ItemConfiguration)
            .Where(campaign => campaign.Id == campaignId)
            .Select(campaign => campaign.CampaignTemplate.ItemConfiguration)
            .FirstAsync();
    }
}

public class EvadeCommand
{
    public EquipableSlot WeaponSlot { get; set; }
    /// <summary>Light, medium or heavy: how the attacker fights when no hand holds a weapon.</summary>
    public WeaponCategory? UnarmedCategory { get; set; }
    public ItemConfiguration ItemConfiguration { get; set; } = null!;
    public Property? VitalityId { get; set; }
    public int Luck { get; set; }
    public int Advantage { get; set; }
    public RollModifiers AttackerHitModifiers { get; set; }
    public RollModifiers EvasionModifiers { get; set; }
}

public class EvadeResult
{
    public Creature Attacker { get; set; } = null!;
    public Creature Defender { get; set; } = null!;
    public ItemInstance Weapon { get; set; } = null!;
    public EquipableSlot WeaponSlot { get; set; }
    public bool Success { get; set; }
    public int BaseDice { get; set; }
    public int Difficulty { get; set; }
    public int EvadeBonus { get; set; }
    public int Luck { get; set; }
    public int Advantage { get; set; }
    public string RolledDices { get; set; } = string.Empty;
    public List<int> KeptResults { get; set; } = [];
    public List<int> Excesses { get; set; } = [];
    public int NumberOfHits { get; set; }
    public int Block { get; set; }
    public int DamageBonus { get; set; }
    public int TotalDamage { get; set; }
    public List<CreatureTakeDamageResult> VitalityDamage { get; set; } = [];
    public string? ManeuverName { get; set; }
}
