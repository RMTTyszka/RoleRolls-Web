using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RoleRollsPocketEdition.Core.Authentication.Application.Services;
using RoleRollsPocketEdition.Itens.Templates.Models;

namespace RoleRollsPocketEdition.Core.Authorization;

/// <summary>
/// Item template routes carry no campaign: it comes from the query (list), the body (insert) or the stored
/// template. Members of that campaign can read and only its master can write.
/// </summary>
public class ItemTemplateAuthorizationFilter : IAsyncActionFilter
{
    private readonly ICampaignAccessService _accessService;
    private readonly ICurrentUser _currentUser;

    public ItemTemplateAuthorizationFilter(ICampaignAccessService accessService, ICurrentUser currentUser)
    {
        _accessService = accessService;
        _currentUser = currentUser;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var isRead = HttpMethods.IsGet(context.HttpContext.Request.Method);
        Guid? campaignId;
        if (context.RouteData.Values.TryGetValue("id", out var routeId))
        {
            campaignId = Guid.TryParse(routeId?.ToString(), out var id)
                ? await _accessService.GetItemTemplateCampaignIdAsync(id)
                : null;
        }
        else if (isRead)
        {
            context.ActionArguments.TryGetValue("campaignId", out var queryCampaignId);
            campaignId = queryCampaignId as Guid?;
            if (campaignId is null)
            {
                context.Result = new BadRequestObjectResult("campaignId is required.");
                return;
            }
        }
        else
        {
            campaignId = context.ActionArguments.Values.OfType<ItemTemplateModel>().FirstOrDefault()?.CampaignId;
        }

        var role = campaignId is null
            ? null
            : await _accessService.GetRoleAsync(campaignId.Value, _currentUser.User.Id);
        if (role is null)
        {
            context.Result = new NotFoundResult();
            return;
        }

        if (role != CampaignRole.Master && !(isRead && role == CampaignRole.Player))
        {
            context.Result = CampaignAuthorizationFilter.Forbidden();
            return;
        }

        await next();
    }
}
