using RoleRollsPocketEdition.Core.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleRollsPocketEdition.Campaigns.ApplicationServices;
using RoleRollsPocketEdition.Core.Authentication;
using RoleRollsPocketEdition.Templates.Dtos;

namespace RoleRollsPocketEdition.Campaigns.Controllers
{
        [Authorize]
    [ApiController]
    [RequirePermission(CampaignPermission.EditTemplate)]
    [Route("campaigns/{campaignId}/defenses")]
    public class CampaignDefencesController : ControllerBase
    {

        private readonly ICampaignsService _campaignsService;

        public CampaignDefencesController(ICampaignsService campaignsService)
        {
            _campaignsService = campaignsService;
        }


        [HttpPost("")]
        public async Task<IActionResult> AddDefense([FromRoute] Guid campaignId, [FromBody] DefenseTemplateModel defense)
        {
            await _campaignsService.AddDefense(campaignId, defense);
            return Ok();
        }
        [HttpDelete("{defenseId}")]
        public async Task<IActionResult> RemoveDefense([FromRoute] Guid campaignId, [FromRoute] Guid defenseId)
        {
            await _campaignsService.RemoveDefense(campaignId, defenseId);
            return Ok();
        }
        [HttpPut("{defenseId}")]
        public async Task<IActionResult> UpdateDefense([FromRoute] Guid campaignId, [FromRoute] Guid defenseId, [FromBody] DefenseTemplateModel defense)
        {
            await _campaignsService.UpdateDefense(campaignId, defenseId, defense);
            return Ok();
        }

    }
}
