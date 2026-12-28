using Microsoft.AspNetCore.SignalR;
using RoleRollsPocketEdition.Campaigns.Dtos;
using RoleRollsPocketEdition.Core.Authorization;
using RoleRollsPocketEdition.Scenes.Models;

namespace RoleRollsPocketEdition.Core.NotificationUpdate;

public class SceneHub : Hub<ISceneHub>
{
    public const string Path = "/sceneHub";
    private const string SceneGroupPrefix = "SceneGroup_";
    private readonly ICampaignAccessService _accessService;

    public SceneHub(ICampaignAccessService accessService)
    {
        _accessService = accessService;
    }

    public static string SceneGroup(Guid sceneId) => $"{SceneGroupPrefix}{sceneId}";

    public async Task JoinGroup(string groupName)
    {
        if (!Guid.TryParse(Context.UserIdentifier, out var userId) ||
            !groupName.StartsWith(SceneGroupPrefix) ||
            !Guid.TryParse(groupName[SceneGroupPrefix.Length..], out var sceneId) ||
            await _accessService.GetSceneRoleAsync(sceneId, userId) is null or CampaignRole.None)
        {
            throw new HubException("You do not have access to this scene.");
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, SceneGroup(sceneId));
    }

    public async Task LeaveGroup(string groupName)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
    }
}   

public interface ISceneHub  
{
    Task UpdateHistory(SceneHistory message);
    Task BoardOperationApplied(BoardOperationEnvelope message);
}
