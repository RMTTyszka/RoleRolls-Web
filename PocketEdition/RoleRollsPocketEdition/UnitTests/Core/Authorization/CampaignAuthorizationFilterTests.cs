using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using NSubstitute;
using RoleRollsPocketEdition.Attacks.Models;
using RoleRollsPocketEdition.Core.Authentication.Application.Services;
using RoleRollsPocketEdition.Core.Authentication.Dtos;
using RoleRollsPocketEdition.Core.Authorization;
using RoleRollsPocketEdition.Scenes.Models;
using Xunit;

namespace RoleRollsPocketEdition.UnitTests.Core.Authorization;

public class CampaignAuthorizationFilterTests
{
    private static readonly Guid UserId = Guid.NewGuid();
    private static readonly Guid CampaignId = Guid.NewGuid();
    private static readonly Guid SceneId = Guid.NewGuid();
    private static readonly Guid CreatureId = Guid.NewGuid();
    private static readonly Guid TemplateId = Guid.NewGuid();

    private readonly ICampaignAccessService _access = Substitute.For<ICampaignAccessService>();

    public CampaignAuthorizationFilterTests()
    {
        _access.SceneBelongsToCampaignAsync(CampaignId, SceneId).Returns(true);
        _access.CreaturesBelongToCampaignAsync(CampaignId, Arg.Any<IReadOnlyCollection<Guid>>())
            .Returns(call => call.Arg<IReadOnlyCollection<Guid>>().All(id => id == CreatureId));
    }

    [Theory]
    [InlineData(null, null, 404)]
    [InlineData(CampaignRole.None, null, 403)]
    [InlineData(CampaignRole.Player, null, 200)]
    [InlineData(CampaignRole.Player, CampaignPermission.Master, 403)]
    [InlineData(CampaignRole.Master, CampaignPermission.Master, 200)]
    [InlineData(CampaignRole.Player, CampaignPermission.EditTemplate, 403)]
    [InlineData(CampaignRole.Master, CampaignPermission.EditTemplate, 200)]
    public async Task CampaignRoleDecidesAccess(CampaignRole? role, CampaignPermission? permission, int expected)
    {
        _access.GetRoleAsync(CampaignId, UserId).Returns(role);

        (await Run(permission, new { campaignId = CampaignId })).Should().Be(expected);
    }

    [Fact]
    public async Task DefaultTemplateCannotBeEditedEvenByTheMaster()
    {
        _access.GetRoleAsync(CampaignId, UserId).Returns(CampaignRole.Master);
        _access.IsDefaultTemplateOfCampaignAsync(CampaignId).Returns(true);

        (await Run(CampaignPermission.EditTemplate, new { campaignId = CampaignId })).Should().Be(403);
    }

    [Theory]
    [InlineData(CampaignRole.Player, true, 200)]
    [InlineData(CampaignRole.Player, false, 403)]
    [InlineData(CampaignRole.Master, false, 200)]
    public async Task CreatureIsControlledByItsOwnerOrTheMaster(CampaignRole role, bool owner, int expected)
    {
        _access.GetRoleAsync(CampaignId, UserId).Returns(role);
        _access.IsCreatureOwnerAsync(CreatureId, UserId).Returns(owner);

        (await Run(CampaignPermission.CreatureControl, new { campaignId = CampaignId, creatureId = CreatureId }))
            .Should().Be(expected);
        (await Run(CampaignPermission.CreatureControl, new { campaignId = CampaignId, defenderId = CreatureId }))
            .Should().Be(expected);
    }

    [Theory]
    [InlineData("sceneId")]
    [InlineData("encounterId")]
    [InlineData("creatureId")]
    public async Task IdsFromAnotherCampaignAreNotFound(string key)
    {
        _access.GetRoleAsync(CampaignId, UserId).Returns(CampaignRole.Master);
        var route = new RouteValueDictionary { ["campaignId"] = CampaignId, [key] = Guid.NewGuid() };

        (await Run(null, route)).Should().Be(404);
    }

    [Fact]
    public async Task CreaturesInTheBodyMustBelongToTheCampaign()
    {
        _access.GetRoleAsync(CampaignId, UserId).Returns(CampaignRole.Master);
        var route = new { campaignId = CampaignId, sceneId = SceneId };

        (await Run(null, route, new BasicAttackInput { TargetId = CreatureId })).Should().Be(200);
        (await Run(null, route, new BasicAttackInput { TargetId = Guid.NewGuid() })).Should().Be(404);
        (await Run(null, route, new List<SceneCreatureModel>
        {
            new() { CreatureId = CreatureId },
            new() { CreatureId = Guid.NewGuid() }
        })).Should().Be(404);
    }

    [Theory]
    [InlineData(true, CampaignRole.None, 200, 403)]
    [InlineData(true, CampaignRole.Master, 200, 403)]
    [InlineData(false, CampaignRole.None, 403, 403)]
    [InlineData(false, CampaignRole.Player, 200, 403)]
    [InlineData(false, CampaignRole.Master, 200, 200)]
    public async Task TemplateAccessFollowsTheCampaignsThatUseIt(bool isDefault, CampaignRole role, int read, int edit)
    {
        _access.GetTemplateAccessAsync(TemplateId, UserId).Returns(new TemplateAccess(isDefault, true, role));

        (await Run(null, new { templateId = TemplateId })).Should().Be(read);
        (await Run(CampaignPermission.EditTemplate, new { templateId = TemplateId })).Should().Be(edit);
    }

    private async Task<int> Run(CampaignPermission? permission, object route, object? body = null)
    {
        var descriptor = new ActionDescriptor
        {
            EndpointMetadata = permission is null ? [] : [new RequirePermissionAttribute(permission.Value)]
        };
        var actionContext = new ActionContext(new DefaultHttpContext(),
            new RouteData(new RouteValueDictionary(route)), descriptor);
        var arguments = new Dictionary<string, object?>();
        if (body is not null)
            arguments["input"] = body;
        var context = new ActionExecutingContext(actionContext, new List<IFilterMetadata>(), arguments, new object());
        var called = false;

        await new CampaignAuthorizationFilter(_access, new CurrentUser { User = new UserModel { Id = UserId } })
            .OnActionExecutionAsync(context, () =>
            {
                called = true;
                return Task.FromResult(new ActionExecutedContext(actionContext, [], new object()));
            });

        called.Should().Be(context.Result is null);
        return context.Result is null ? 200 : ((StatusCodeResult)context.Result).StatusCode;
    }
}
