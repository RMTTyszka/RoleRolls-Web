using RoleRollsPocketEdition.Core.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleRollsPocketEdition.Creatures.Dtos;
using RoleRollsPocketEdition.Creatures.Services;
using RoleRollsPocketEdition.Itens;

namespace RoleRollsPocketEdition.Creatures.Controllers;

[RequirePermission(CampaignPermission.CreatureControl)]
[Route("campaigns/{campaignId}/creatures/{creatureId}/equipments")]
public class CreatureEquipmentController : ControllerBase
{
    private readonly ICreatureEquipmentService _itemService;

    public CreatureEquipmentController(ICreatureEquipmentService itemService)
    {
        _itemService = itemService;
    }


    [HttpPost("")]
    public async Task Equip([FromRoute] Guid campaignId, [FromRoute] Guid creatureId, [FromBody] EquipItemInput input)
    {
        await _itemService.Equip(campaignId, creatureId, input);
    }    
    [HttpDelete("slots/{slot}")]
    public async Task Unequip([FromRoute] Guid campaignId, [FromRoute] Guid creatureId, [FromRoute] EquipableSlot slot)
    {
        await _itemService.Unequip(campaignId, creatureId, slot);
    }   

}