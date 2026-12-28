using RoleRollsPocketEdition.Core.Authentication;
using Microsoft.AspNetCore.Mvc;
using RoleRollsPocketEdition.Core.Authorization;
using RoleRollsPocketEdition.Expansions.Models;
using RoleRollsPocketEdition.Expansions.Services;

namespace RoleRollsPocketEdition.Expansions.Controllers;

[Authorize]
[ApiController]
[Route("campaigns/{campaignId:guid}/expansions")]
public class CampaignExpansionsController : ControllerBase
{
    private readonly IExpansionService _expansionService;

    public CampaignExpansionsController(IExpansionService expansionService)
    {
        _expansionService = expansionService;
    }

    [HttpGet("")]
    public Task<List<ExpansionModel>> GetListAsync([FromRoute] Guid campaignId)
    {
        return _expansionService.GetListAsync(campaignId);
    }

    [RequirePermission(CampaignPermission.Master)]
    [HttpPut("{expansionId:guid}")]
    public Task<IActionResult> Activate([FromRoute] Guid campaignId, [FromRoute] Guid expansionId)
    {
        return SetActiveAsync(campaignId, expansionId, true);
    }

    [RequirePermission(CampaignPermission.Master)]
    [HttpDelete("{expansionId:guid}")]
    public Task<IActionResult> Deactivate([FromRoute] Guid campaignId, [FromRoute] Guid expansionId)
    {
        return SetActiveAsync(campaignId, expansionId, false);
    }

    private async Task<IActionResult> SetActiveAsync(Guid campaignId, Guid expansionId, bool active)
    {
        var change = await _expansionService.SetActiveAsync(campaignId, expansionId, active);
        return change.Status switch
        {
            ExpansionChangeStatus.NotFound => NotFound(),
            ExpansionChangeStatus.InUse => UnprocessableEntity(new { usedBy = change.UsedBy }),
            _ => Ok()
        };
    }
}
