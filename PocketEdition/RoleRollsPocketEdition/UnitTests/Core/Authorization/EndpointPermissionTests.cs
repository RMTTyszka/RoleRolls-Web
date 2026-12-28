using System.Reflection;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using RoleRollsPocketEdition.Core.Authentication.Application.Controllers;
using RoleRollsPocketEdition.Core.Authorization;
using RoleRollsPocketEdition.Itens.Templates.Controllers;
using Xunit;

namespace RoleRollsPocketEdition.UnitTests.Core.Authorization;

public class EndpointPermissionTests
{
    // Writes that any member of the campaign may do. Anything else must declare who can do it.
    private static readonly string[] MemberWrites =
    [
        "SceneBoardController.AddStrokeAsync",
        "SceneBoardController.RemoveStrokeAsync",
        "SceneBoardController.UpsertTokenAsync",
        "SceneBoardController.MoveTokenAsync",
        "SceneBoardController.RenameTokenAsync",
        "SceneBoardController.SetTokenLockedAsync",
        "SceneBoardController.RemoveTokenAsync",
        "CreaturesController.CreateAsync"
    ];

    // Writes that are not under a campaign or template route.
    private static readonly string[] UnscopedWrites =
    [
        "CampaignsController.Create",
        "CampaignsController.ImportTemplate",
        "CampaignInvitationController.AcceptInvitationAsync",
        "TemplateController.Create"
    ];

    [Fact]
    public void WritesWithoutExplicitPermissionAreOnlyTheKnownOnes()
    {
        var unprotected = Actions()
            .Where(action => action.Http.All(http => http is not HttpGetAttribute))
            .Where(action => !IsAnonymous(action.Controller) && !IsItemTemplate(action.Controller))
            .Where(action => action.Method.GetCustomAttribute<RequirePermissionAttribute>() is null &&
                             action.Controller.GetCustomAttribute<RequirePermissionAttribute>() is null)
            .Select(action => $"{action.Controller.Name}.{action.Method.Name}");

        unprotected.Should().BeEquivalentTo(MemberWrites.Concat(UnscopedWrites));
    }

    [Fact]
    public void PermissionsAreOnlyDeclaredWhereTheFilterCanEnforceThem()
    {
        var declared = Actions()
            .Where(action => action.Method.GetCustomAttribute<RequirePermissionAttribute>() is not null ||
                             action.Controller.GetCustomAttribute<RequirePermissionAttribute>() is not null)
            .ToList();

        declared.Should().NotBeEmpty();
        foreach (var action in declared)
        {
            var permission = (action.Method.GetCustomAttribute<RequirePermissionAttribute>() ??
                              action.Controller.GetCustomAttribute<RequirePermissionAttribute>())!.Permission;
            var route = action.Controller.GetCustomAttribute<RouteAttribute>()!.Template + "/" +
                        action.Http.Single().Template;
            var name = $"{action.Controller.Name}.{action.Method.Name}";

            route.Should().MatchRegex(@"\{(campaignId|templateId)(:guid)?\}", name);
            if (permission == CampaignPermission.CreatureControl)
                route.Should().MatchRegex(@"\{(creatureId|defenderId)\}", name);
        }
    }

    [Fact]
    public void OnlyUserRegistrationAndLoginAreAnonymous()
    {
        Actions()
            .Where(action => IsAnonymous(action.Controller) ||
                             action.Method.GetCustomAttribute<AllowAnonymousAttribute>() is not null)
            .Select(action => action.Controller)
            .Distinct()
            .Should().Equal(typeof(UserController));
    }

    private static bool IsAnonymous(Type controller) =>
        controller.GetCustomAttribute<AllowAnonymousAttribute>() is not null;

    private static bool IsItemTemplate(Type controller) =>
        controller.BaseType is { IsGenericType: true } baseType &&
        baseType.GetGenericTypeDefinition() == typeof(BaseItemTemplateController<,>);

    private static IEnumerable<(Type Controller, MethodInfo Method, HttpMethodAttribute[] Http)> Actions()
    {
        return typeof(RequirePermissionAttribute).Assembly.GetTypes()
            .Where(type => typeof(ControllerBase).IsAssignableFrom(type) && !type.IsAbstract &&
                           !type.IsGenericTypeDefinition)
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Select(method => (type, method, method.GetCustomAttributes<HttpMethodAttribute>().ToArray())))
            .Where(action => action.Item3.Length > 0);
    }
}
