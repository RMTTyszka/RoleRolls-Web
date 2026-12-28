using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RoleRollsPocketEdition.Core.Authentication.Application.Services;

namespace RoleRollsPocketEdition.Core.Authorization;

/// <summary>
/// Global filter that checks the ids in the route (campaign, scene, encounter, creature, template) and the
/// creatures in the body against the current user. Without <see cref="RequirePermissionAttribute"/> a campaign
/// route still requires the user to be a member.
/// </summary>
public class CampaignAuthorizationFilter : IAsyncActionFilter
{
    private readonly ICampaignAccessService _accessService;
    private readonly ICurrentUser _currentUser;

    public CampaignAuthorizationFilter(ICampaignAccessService accessService, ICurrentUser currentUser)
    {
        _accessService = accessService;
        _currentUser = currentUser;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var permission = context.ActionDescriptor.EndpointMetadata
            .OfType<RequirePermissionAttribute>()
            .LastOrDefault()?.Permission ?? CampaignPermission.Member;

        var result = context.RouteData.Values.ContainsKey("campaignId")
            ? await AuthorizeCampaignAsync(context, permission)
            : context.RouteData.Values.ContainsKey("templateId")
                ? await AuthorizeTemplateAsync(context, permission)
                : null;

        if (result is not null)
        {
            context.Result = result;
            return;
        }

        await next();
    }

    private async Task<IActionResult?> AuthorizeCampaignAsync(ActionExecutingContext context,
        CampaignPermission permission)
    {
        var userId = _currentUser.User.Id;
        if (!TryGetId(context, "campaignId", out var campaignId))
            return new NotFoundResult();

        var role = await _accessService.GetRoleAsync(campaignId, userId);
        if (role is null)
            return new NotFoundResult();
        if (role == CampaignRole.None)
            return Forbidden();

        if (HasId(context, "sceneId") &&
            (!TryGetId(context, "sceneId", out var sceneId) ||
             !await _accessService.SceneBelongsToCampaignAsync(campaignId, sceneId)))
            return new NotFoundResult();

        if (HasId(context, "encounterId") &&
            (!TryGetId(context, "encounterId", out var encounterId) ||
             !await _accessService.EncounterBelongsToCampaignAsync(campaignId, encounterId)))
            return new NotFoundResult();

        // The evade route names the acting creature "defenderId".
        var creatureKey = HasId(context, "defenderId") ? "defenderId" : "creatureId";
        var creatureId = Guid.Empty;
        if (HasId(context, creatureKey) &&
            (!TryGetId(context, creatureKey, out creatureId) ||
             !await _accessService.CreaturesBelongToCampaignAsync(campaignId, [creatureId])))
            return new NotFoundResult();

        var allowed = permission switch
        {
            CampaignPermission.Member => true,
            CampaignPermission.Master => role == CampaignRole.Master,
            CampaignPermission.CreatureControl => role == CampaignRole.Master ||
                                                  await _accessService.IsCreatureOwnerAsync(creatureId, userId),
            CampaignPermission.EditTemplate => role == CampaignRole.Master &&
                                               !await _accessService.IsDefaultTemplateOfCampaignAsync(campaignId),
            _ => false
        };
        if (!allowed)
            return Forbidden();

        var referencedCreatures = GetReferencedCreatures(context);
        if (referencedCreatures.Count > 0 &&
            !await _accessService.CreaturesBelongToCampaignAsync(campaignId, referencedCreatures))
            return new NotFoundResult();

        return null;
    }

    private async Task<IActionResult?> AuthorizeTemplateAsync(ActionExecutingContext context,
        CampaignPermission permission)
    {
        if (!TryGetId(context, "templateId", out var templateId))
            return new NotFoundResult();

        var access = await _accessService.GetTemplateAccessAsync(templateId, _currentUser.User.Id);
        if (access is null)
            return new NotFoundResult();

        var allowed = permission == CampaignPermission.Member ? access.CanRead : access.CanEdit;
        return allowed ? null : Forbidden();
    }

    private static List<Guid> GetReferencedCreatures(ActionExecutingContext context)
    {
        return context.ActionArguments.Values
            .SelectMany(argument => argument switch
            {
                ICreatureReference reference => [reference],
                IEnumerable<ICreatureReference> references => references,
                _ => []
            })
            .Select(reference => reference.GetReferencedCreatureId())
            .ToList();
    }

    private static bool HasId(ActionExecutingContext context, string key) =>
        context.RouteData.Values.ContainsKey(key);

    private static bool TryGetId(ActionExecutingContext context, string key, out Guid id) =>
        Guid.TryParse(context.RouteData.Values[key]?.ToString(), out id);

    public static IActionResult Forbidden() => new StatusCodeResult(StatusCodes.Status403Forbidden);
}
