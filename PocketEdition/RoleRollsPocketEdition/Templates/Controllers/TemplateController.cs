using RoleRollsPocketEdition.Core.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleRollsPocketEdition.Core.Dtos;
using RoleRollsPocketEdition.Templates.Dtos;
using RoleRollsPocketEdition.Templates.Services;

namespace RoleRollsPocketEdition.Templates.Controllers
{
    [ApiController]
    [Route("campaign-templates")]
    public class TemplateController : ControllerBase
    {

        private readonly ICreatureTemplateService _creatureTemplateService;

        public TemplateController(ICreatureTemplateService creatureTemplateService)
        {
            _creatureTemplateService = creatureTemplateService;
        }

        [HttpGet("{templateId}")]
        public async Task<CampaignTemplateModel> GetAsync(Guid templateId) 
        {
            return await _creatureTemplateService.Get(templateId);
        }      
        [HttpGet("defaults")]
        public async Task<List<CampaignTemplateModel>> GetDefault(PagedRequestInput input) 
        {
            return await _creatureTemplateService.GetDefaults(input);
        }
        [HttpPost("")]
        public async Task<IActionResult> Create([FromBody] CampaignTemplateModel template)
        {
            var result = await _creatureTemplateService.Create(template);
            if (result != CreatureTemplateValidationResult.Ok)
            {
                return new UnprocessableEntityObjectResult(result);
            }
            return Ok();
        }      
        [RequirePermission(CampaignPermission.EditTemplate)]
        [HttpPut("{templateId}")]
        public async Task<IActionResult>Update([FromRoute] Guid templateId, [FromBody] CampaignTemplateModel template) 
        {
            var result = await _creatureTemplateService.UpdateAsync(templateId, template);
            if (result != CreatureTemplateValidationResult.Ok)
            {
                return new UnprocessableEntityObjectResult(result);
            }
            return Ok();
        }
    }
}
