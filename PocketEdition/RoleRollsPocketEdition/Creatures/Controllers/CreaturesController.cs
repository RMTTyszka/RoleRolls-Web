using RoleRollsPocketEdition.Core.Authentication.Application.Services;
using RoleRollsPocketEdition.Core.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleRollsPocketEdition.Core.Dtos;
using RoleRollsPocketEdition.Creatures.Dtos;
using RoleRollsPocketEdition.Creatures.Entities;
using RoleRollsPocketEdition.Creatures.Models;
using RoleRollsPocketEdition.Creatures.Services;

namespace RoleRollsPocketEdition.Creatures.Controllers
{
    [Route("campaigns/{campaignId}/creatures")]
    [ApiController]
    public class CreaturesController : ControllerBase
    {

        private readonly ICreatureService _creatureService;
        private readonly ICampaignAccessService _accessService;
        private readonly ICurrentUser _currentUser;

        public CreaturesController(ICreatureService creatureService, ICampaignAccessService accessService,
            ICurrentUser currentUser)
        {
            _creatureService = creatureService;
            _accessService = accessService;
            _currentUser = currentUser;
        }

        [RequirePermission(CampaignPermission.CreatureControl)]
        [HttpGet("{creatureId}")]
        public async Task<ActionResult<CreatureModel>> GetAsync([FromRoute] Guid campaignId, [FromRoute] Guid creatureId)
        {
            var creature = await _creatureService.GetAsync(creatureId);
            if (creature is null)
            {
                return NotFound();
            }

            return Ok(creature);
        }    
        [HttpGet("")]
        public async Task<PagedResult<CreatureModel>> GetListAsync([FromRoute] Guid campaignId, [FromQuery] GetAllCampaignCreaturesInput input)
        {
            var creatures = await _creatureService.GetAllAsync(campaignId, input);
            return creatures;
        }     
        [HttpGet("new")]
        public async Task<ActionResult<CreatureModel>> NewAsync([FromRoute] Guid campaignId, [FromQuery] CreatureCategory creatureCategory)
        {
            var creature = await _creatureService.InstantiateFromTemplate(campaignId, creatureCategory, false);
            return Ok(creature);
        }  
        [HttpPost("")]
        public async Task<IActionResult> CreateAsync([FromRoute] Guid campaignId, [FromBody] CreatureModel creatureModel)
        {
            var isPlayerHero = creatureModel.Category == CreatureCategory.Hero && !creatureModel.IsTemplate;
            if (!isPlayerHero &&
                await _accessService.GetRoleAsync(campaignId, _currentUser.User.Id) != CampaignRole.Master)
            {
                return StatusCode(StatusCodes.Status403Forbidden);
            }

            var result = await _creatureService.CreateAsync(campaignId, creatureModel);
            if (result.Validation == CreatureUpdateValidation.Ok)
            {
                Response.Headers.AccessControlAllowHeaders = "Location";
                Response.Headers.AccessControlExposeHeaders = "Location";
                return CreatedAtAction(nameof(GetAsync), new { campaignId, creatureId = result.Creature.Id }, null);
            }

            return new UnprocessableEntityObjectResult(result);

        }      
        [RequirePermission(CampaignPermission.CreatureControl)]
        [HttpPut("{creatureId}")]
        public async Task<IActionResult> UpdateAsync([FromRoute] Guid campaignId, [FromRoute] Guid creatureId, [FromBody] CreatureModel creatureModel)
        {
            var result = await _creatureService.UpdateAsync(creatureId, creatureModel);
            if (result.Validation == CreatureUpdateValidation.Ok)
            {
                return Ok();
            }

            return new UnprocessableEntityObjectResult(result);
        }

        [RequirePermission(CampaignPermission.CreatureControl)]
        [HttpPost("{creatureId}/level-up")]
        public async Task<ActionResult<CreatureModel>> LevelUpAsync([FromRoute] Guid campaignId, [FromRoute] Guid creatureId)
        {
            var result = await _creatureService.LevelUpAsync(creatureId);
            if (result.Validation == CreatureUpdateValidation.Ok)
            {
                return Ok(new CreatureModel(result.Creature));
            }

            return new UnprocessableEntityObjectResult(result);
        }
    }
}
