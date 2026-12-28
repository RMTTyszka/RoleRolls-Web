using RoleRollsPocketEdition.Core.Authentication.Application.Services;
using RoleRollsPocketEdition.Core.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleRollsPocketEdition.Itens.Dtos;
using RoleRollsPocketEdition.Itens.Services;

namespace RoleRollsPocketEdition.Itens.Controllers;

[Route("itens")]
public class ItemController : ControllerBase
{
    private readonly IItemService _itemService;
    private readonly ICampaignAccessService _accessService;
    private readonly ICurrentUser _currentUser;

    public ItemController(IItemService itemService, ICampaignAccessService accessService, ICurrentUser currentUser)
    {
        _itemService = itemService;
        _accessService = accessService;
        _currentUser = currentUser;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ItemModel?>> GetItemAsync(Guid id)
    {
        if (!await _accessService.CanReadItemAsync(id, _currentUser.User.Id))
            return NotFound();

        return await _itemService.GetAsync(id);

    }
}