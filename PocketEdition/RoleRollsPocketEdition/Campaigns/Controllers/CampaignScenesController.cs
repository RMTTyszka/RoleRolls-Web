using RoleRollsPocketEdition.Core.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleRollsPocketEdition.Creatures.Entities;
using RoleRollsPocketEdition.Campaigns.ApplicationServices;
using RoleRollsPocketEdition.Core.Authentication;
using RoleRollsPocketEdition.Core.Dtos;
using RoleRollsPocketEdition.Creatures.Dtos;
using RoleRollsPocketEdition.Creatures.Services;
using RoleRollsPocketEdition.Rolls;

namespace RoleRollsPocketEdition.Campaigns.Controllers
{
        [Authorize]
    [ApiController]
    [Route("campaigns/{campaignId}/scenes")]
    public class CampaignScenesController : ControllerBase
    {

        private readonly ICreatureService _creatureService;
        private readonly IRollService _rollService;
        private readonly ICampaignSceneHistoryBuilderService _campaignSceneHistoryBuilderService;
        private readonly ICreatureActionsService _creatureActionsService;

        public CampaignScenesController(IRollService rollService, ICreatureService creatureService, ICampaignSceneHistoryBuilderService campaignSceneHistoryBuilderService, ICreatureActionsService creatureActionsService)
        {
            _rollService = rollService;
            _creatureService = creatureService;
            _campaignSceneHistoryBuilderService = campaignSceneHistoryBuilderService;
            _creatureActionsService = creatureActionsService;
        }

        [HttpGet("{sceneId}/rolls")]
        public async Task<IActionResult> GetRolls([FromRoute] Guid sceneId, [FromRoute] Guid campaignId, [FromQuery] PagedRequestInput input)
        {
            var result = await _rollService.GetAsync(campaignId, sceneId, input);
            return Ok(result);
        }  
        [HttpGet("{sceneId}/history")]
        public async Task<IActionResult> GetHistory([FromRoute] Guid sceneId, [FromRoute] Guid campaignId)
        {
            var result = await _campaignSceneHistoryBuilderService.GetListV2(campaignId, sceneId);
            return Ok(result.Select(e => (object)e));
        }      
        [HttpGet("{sceneId}/rolls/{rollId}")]
        public async Task<IActionResult> GetRoll([FromRoute] Guid campaignId, [FromRoute] Guid sceneId, [FromRoute] Guid rollId, [FromQuery] PagedRequestInput input)
        {
            var result = await _rollService.GetAsync(campaignId, sceneId, rollId);
            if (result is null) 
            {
                return NotFound();
            }
            return Ok(result);
        }
        [RequirePermission(CampaignPermission.Master)]
        [HttpPost("{sceneId}/rolls")]
        public async Task<IActionResult> RollDice([FromRoute] Guid campaignId, [FromRoute] Guid sceneId, [FromBody] RollInput input)
        {
            var result = await _rollService.RollAsync(campaignId, sceneId, input);
            Response.Headers.AccessControlAllowHeaders = "Location";
            Response.Headers.AccessControlExposeHeaders = "Location";
            return CreatedAtAction(nameof(GetRoll), new { campaignId, id = result.Id, sceneId }, result);
        }    
        [RequirePermission(CampaignPermission.CreatureControl)]
        [SkillAttributeRequiredExceptionFilter]
        [HttpPost("{sceneId}/creatures/{creatureId}/rolls")]
        public async Task<IActionResult> RollDiceForCreature([FromRoute] Guid campaignId, [FromRoute] Guid sceneId, [FromRoute] Guid creatureId, [FromBody] RollInput input)
        {
            var result = await _rollService.RollAsync(campaignId, sceneId, creatureId, input);
            Response.Headers.AccessControlAllowHeaders = "Location";
            Response.Headers.AccessControlExposeHeaders = "Location";
            return CreatedAtAction(nameof(GetRoll), new { campaignId, rollId = result.Id , sceneId }, result);
        }        
        [RequirePermission(CampaignPermission.Master)]
        [SkillAttributeRequiredExceptionFilter]
        [HttpPost("{sceneId}/creatures/{creatureId}/roll-simulations")]
        public async Task<IActionResult> SimulateCd([FromRoute] Guid campaignId, [FromRoute] Guid sceneId, [FromRoute] Guid creatureId, [FromBody] SimulateCdInput input)
        {
            var result = await _creatureService.SimulateCd(campaignId, sceneId, creatureId, input);
            return Ok(result);
        }       
        [RequirePermission(CampaignPermission.CreatureControl)]
        [HttpPost("{sceneId}/creatures/{creatureId}/damage")]
        public async Task<IActionResult> TakeDamage([FromRoute] Guid campaignId, [FromRoute] Guid sceneId, [FromRoute] Guid creatureId, [FromBody] UpdateVitalityInput input)
        {
            await _creatureActionsService.TakeDamage(campaignId, sceneId, creatureId, input);
            return Ok();
        }      
        [RequirePermission(CampaignPermission.CreatureControl)]
        [HttpPost("{sceneId}/creatures/{creatureId}/heal")]
        public async Task<IActionResult> Heal([FromRoute] Guid campaignId, [FromRoute] Guid sceneId, [FromRoute] Guid creatureId, [FromBody] UpdateVitalityInput input)
        {
            await _creatureActionsService.Heal(campaignId, sceneId, creatureId, input);
            return Ok();
        }

    }
}
