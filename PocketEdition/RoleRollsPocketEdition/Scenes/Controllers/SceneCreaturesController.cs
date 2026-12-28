using RoleRollsPocketEdition.Core.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleRollsPocketEdition.Attacks.Maneuvers;
using RoleRollsPocketEdition.Attacks.Models;
using RoleRollsPocketEdition.Attacks.Services;
using RoleRollsPocketEdition.Creatures.Entities;
using RoleRollsPocketEdition.Creatures.Models;
using RoleRollsPocketEdition.Scenes.Models;
using RoleRollsPocketEdition.Scenes.Services;

namespace RoleRollsPocketEdition.Scenes.Controllers;

[Route("campaigns/{campaignId}/scenes/{sceneId}/creatures")]
[CombatManeuverExceptionFilter]
public class SceneCreaturesController : ControllerBase
{
    private readonly ILogger<SceneCreaturesController> _logger;
    private readonly IBasicAttackService _basicAttackService;
    private readonly ISpecialAttackService _specialAttackService;
    private readonly IEvadeService _evadeService;
    private readonly IScenesService _scenesService;
    private readonly ICombatManeuverService _maneuvers;

    public SceneCreaturesController(
        ILogger<SceneCreaturesController> logger,
        IBasicAttackService basicAttackService,
        ISpecialAttackService specialAttackService,
        IEvadeService evadeService,
        IScenesService scenesService,
        ICombatManeuverService maneuvers)
    {
        _logger = logger;
        _basicAttackService = basicAttackService;
        _specialAttackService = specialAttackService;
        _evadeService = evadeService;
        _scenesService = scenesService;
        _maneuvers = maneuvers;
    }
    [HttpGet]

    public async Task<List<CreatureModel>> GetCreatures([FromRoute] Guid campaignId, [FromRoute] Guid sceneId, [FromQuery] CreatureCategory creatureCategory)
    {
        return await _scenesService.GetCreatures(campaignId, sceneId, creatureCategory);
    }        
    [RequirePermission(CampaignPermission.Master)]
    [HttpPost]

    public async Task AddHeroes([FromRoute] Guid campaignId, [FromRoute] Guid sceneId, [FromBody] List<SceneCreatureModel> creatureModels)
    {
        if (creatureModels.Select(e => e.CreatureCategory).First() == CreatureCategory.Hero)
        {
            await _scenesService.AddHero(campaignId, sceneId, creatureModels);
        }
        else
        {
            await _scenesService.AddMonster(campaignId, sceneId, creatureModels);
        }

    }       

    [RequirePermission(CampaignPermission.Master)]
    [HttpDelete("{creatureId}")]
    public async Task<IActionResult> RemoveCreature([FromRoute] Guid campaignId, [FromRoute] Guid sceneId, [FromRoute] Guid creatureId)
    {
        return await _scenesService.RemoveCreature(campaignId, sceneId, creatureId)
            ? NoContent()
            : NotFound();
    }

    [RequirePermission(CampaignPermission.CreatureControl)]
    [HttpPost("{creatureId}/basic-attacks")]
    public async Task<BasicAttackResponse> BasicAttack(
        [FromRoute] Guid campaignId,
        [FromRoute] Guid sceneId,
        [FromRoute] Guid creatureId,
        [FromBody] BasicAttackInput input)
    {
        return await _basicAttackService.Attack(campaignId, sceneId, creatureId, input);
    }

    [RequirePermission(CampaignPermission.CreatureControl)]
    [HttpPost("{creatureId}/special-attacks")]
    public async Task<SpecialAttackResponse> SpecialAttack(
        [FromRoute] Guid campaignId,
        [FromRoute] Guid sceneId,
        [FromRoute] Guid creatureId,
        [FromBody] SpecialAttackInput input)
    {
        return await _specialAttackService.Attack(campaignId, sceneId, creatureId, input);
    }

    [RequirePermission(CampaignPermission.CreatureControl)]
    [HttpPost("{defenderId}/evades")]
    public async Task<EvadeResponse> Evade(
        [FromRoute] Guid campaignId,
        [FromRoute] Guid sceneId,
        [FromRoute] Guid defenderId,
        [FromBody] EvadeInput input)
    {
        return await _evadeService.Evade(campaignId, sceneId, defenderId, input);
    }

    [HttpGet("~/campaigns/{campaignId}/scenes/{sceneId}/maneuvers")]
    public async Task<CombatManeuversModel> GetManeuvers([FromRoute] Guid campaignId, [FromRoute] Guid sceneId)
    {
        return await _maneuvers.Get(campaignId, sceneId);
    }

    /// <summary>Takes a full action maneuver, or drops the current maneuver when the body has none.</summary>
    [RequirePermission(CampaignPermission.CreatureControl)]
    [HttpPut("{creatureId}/maneuver")]
    public async Task<IActionResult> UseManeuver(
        [FromRoute] Guid campaignId,
        [FromRoute] Guid sceneId,
        [FromRoute] Guid creatureId,
        [FromBody] CombatManeuverInput input)
    {
        var name = await _maneuvers.Use(campaignId, sceneId, creatureId, input);
        if (name is not null)
        {
            await _scenesService.ProcessManeuverAction(sceneId, creatureId, name);
        }

        return NoContent();
    }

    [RequirePermission(CampaignPermission.CreatureControl)]
    [HttpPost("{creatureId}/attacks")]
    public async Task<BasicAttackResponse> Attack(
        [FromRoute] Guid campaignId,
        [FromRoute] Guid sceneId,
        [FromRoute] Guid creatureId,
        [FromBody] BasicAttackInput input)
    {
        return await _basicAttackService.Attack(campaignId, sceneId, creatureId, input);
    }
}
