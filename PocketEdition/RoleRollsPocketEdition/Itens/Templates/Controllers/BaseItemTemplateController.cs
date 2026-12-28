using RoleRollsPocketEdition.Core.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleRollsPocketEdition.Core.Dtos;
using RoleRollsPocketEdition.Itens.Dtos.Templates;
using RoleRollsPocketEdition.Itens.Templates.Models;
using RoleRollsPocketEdition.Itens.Templates.Services;

namespace RoleRollsPocketEdition.Itens.Templates.Controllers;

[TypeFilter(typeof(ItemTemplateAuthorizationFilter))]
public class BaseItemTemplateController<T, TEntity> : ControllerBase where T : ItemTemplateModel, new()
where TEntity : ItemTemplate
{
    protected readonly IItemTemplateService _itemTemplateService;

    public BaseItemTemplateController(IItemTemplateService itemTemplateService)
    {
        _itemTemplateService = itemTemplateService;
    }

    [HttpGet("")]
    public async Task<PagedResult<T>> GetItemsAsync([FromQuery] Guid? campaignId, [FromQuery] GetAllItensTemplateInput input)
    {
        return await _itemTemplateService.GetItemsAsync<T, TEntity>(campaignId, input);
    }    
    [HttpGet("{id}")]
    public async Task<T?> GetItemAsync(Guid id)
    {
        return await _itemTemplateService.GetItemAsync<T>(id);

    }
    
}
