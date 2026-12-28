using RoleRollsPocketEdition.Core.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleRollsPocketEdition.Core.Dtos;
using RoleRollsPocketEdition.Creatures.Models;
using RoleRollsPocketEdition.Encounters.Models;
using RoleRollsPocketEdition.Encounters.Services;

namespace RoleRollsPocketEdition.Encounters.Controllers;

[RequirePermission(CampaignPermission.Master)]
[Route("campaigns/{campaignId}/encounters")]
public class EncounterController : ControllerBase
{
    private readonly IEncounterService _encounterService;

    public EncounterController(IEncounterService encounterService)
    {
        _encounterService = encounterService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(Guid campaignId, [FromQuery] PagedRequestInput input)
    {
        var encounters = await _encounterService.GetAllAsync(campaignId, input);
        return Ok(encounters);
    }

    [HttpGet("{encounterId}")]
    public async Task<IActionResult> Get(Guid campaignId, Guid encounterId)
    {
        var encounter = await _encounterService.GetAsync(campaignId, encounterId);
        
        if (encounter == null)
            return NotFound();
            
        return Ok(encounter);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Guid campaignId, [FromBody] EnconterModel encounter)
    {
        await _encounterService.CreateAsync(campaignId, encounter);
        return CreatedAtAction(nameof(Get), new { campaignId, encounterId = encounter.Id }, encounter);
    }

    [HttpPut("{encounterId}")]
    public async Task<IActionResult> Update(Guid campaignId, Guid encounterId, [FromBody] EnconterModel encounter)
    {
        if (encounterId != encounter.Id)
            return BadRequest("ID no caminho não corresponde ao ID do modelo");
            
        await _encounterService.UpdateAsync(campaignId, encounter);
        return NoContent();
    }

    [HttpDelete("{encounterId}")]
    public async Task<IActionResult> Delete(Guid encounterId)
    {
        var result = await _encounterService.DeleteAsync(encounterId);

        if (!result.Success)
            return UnprocessableEntity();
        return NoContent();
    }

    [HttpGet("{encounterId}/creatures")]
    public async Task<PagedResult<CreatureModel>> GetAllCreaturesAsync(Guid campaignId, Guid encounterId, PagedRequestInput input)
    {
        return await _encounterService.GetAllCreaturesAsync(campaignId, encounterId, input);
    }

    [HttpPost("{encounterId}/creatures")]
    public async Task<IActionResult> AddCreature(Guid campaignId, Guid encounterId, [FromBody] CreatureModel creature)
    {
        var result = await _encounterService.AddCreatureAsync(campaignId, encounterId, creature);
        
        if (!result.Success)
            return UnprocessableEntity();
            
        return CreatedAtAction(nameof(Get), new { campaignId, encounterId }, null);
    }

    [HttpDelete("{encounterId}/creatures/{creatureId}")]
    public async Task<IActionResult> RemoveCreature(Guid encounterId, Guid creatureId, [FromQuery] bool delete = false)
    {
        var result = await _encounterService.RemoveCreatureAsync(encounterId, creatureId, delete);
        
        if (!result.Success)
            return UnprocessableEntity();
            
        return NoContent();
    }
}