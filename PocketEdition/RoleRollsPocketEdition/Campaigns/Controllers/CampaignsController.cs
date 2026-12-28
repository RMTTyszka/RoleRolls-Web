using RoleRollsPocketEdition.Core.Authentication.Application.Services;
using RoleRollsPocketEdition.Core.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleRollsPocketEdition.Campaigns.ApplicationServices;
using RoleRollsPocketEdition.Campaigns.Dtos;
using RoleRollsPocketEdition.Campaigns.Models;
using RoleRollsPocketEdition.Core.Authentication;
using RoleRollsPocketEdition.Core.Dtos;

namespace RoleRollsPocketEdition.Campaigns.Controllers
{
        [Authorize]
    [ApiController]
    [Route("campaigns")]
    public class CampaignsController : ControllerBase
    {

        private readonly ICampaignsService _campaignsService;
        private readonly ICampaignAccessService _accessService;
        private readonly ICurrentUser _currentUser;

        public CampaignsController(ICampaignsService campaignsService, ICampaignAccessService accessService,
            ICurrentUser currentUser)
        {
            _campaignsService = campaignsService;
            _accessService = accessService;
            _currentUser = currentUser;
        }


        [HttpGet("{campaignId}")]
        public async Task<CampaignModel> GetAsync(Guid campaignId)
        {
            return await _campaignsService.GetAsync(campaignId);
        }    
        [HttpGet]
        public async Task<PagedResult<CampainView>> GetListAsync([FromQuery] PagedRequestInput input)
        {
            return await _campaignsService.GetListAsync(input);
        }
        [HttpPost("")]
        public async Task<IActionResult> Create([FromBody] CampaignCreateInput template)
        {
            template.MasterId = _currentUser.User.Id;
            if (template.CampaignTemplateId.HasValue)
            {
                var access = await _accessService.GetTemplateAccessAsync(template.CampaignTemplateId.Value,
                    _currentUser.User.Id);
                if (access is null)
                    return NotFound();
                if (!access.CanAttach)
                    return StatusCode(StatusCodes.Status403Forbidden);
            }

            await _campaignsService.CreateAsync(template);
            return Ok();
        }
        [RequirePermission(CampaignPermission.Master)]
        [HttpPut("{campaignId}")]
        public async Task<IActionResult> Update([FromRoute] Guid campaignId, [FromBody] CampaignUpdateInput campaignModel)
        {

            await _campaignsService.UpdateAsync(campaignId, campaignModel);
            return Ok();
        }
        [RequirePermission(CampaignPermission.Master)]
        [HttpDelete("{campaignId}")]
        public async Task<IActionResult> Delete([FromRoute] Guid campaignId)
        {
            await _campaignsService.DeleteAsync(campaignId);
            return Ok();
        }   
        [HttpPost("import")]
        public async Task<IActionResult> ImportTemplate([FromRoute] Guid campaignId)
        {
            await _campaignsService.DeleteAsync(campaignId);
            return Ok();
        }
    }
}
