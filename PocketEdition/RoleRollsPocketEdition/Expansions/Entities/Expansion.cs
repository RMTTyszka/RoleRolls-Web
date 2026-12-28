using RoleRollsPocketEdition.Campaigns.Entities;
using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.Templates.Entities;

namespace RoleRollsPocketEdition.Expansions.Entities;

/// <summary>
/// Extra content of a campaign template. Races, archetypes, power descriptions and spells that point to an
/// expansion are only available in the campaigns that activated it.
/// </summary>
public class Expansion : Entity
{
    public Guid CampaignTemplateId { get; set; }
    public CampaignTemplate CampaignTemplate { get; set; } = null!;
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public ICollection<Campaign> Campaigns { get; set; } = new List<Campaign>();
}
