using RoleRollsPocketEdition.Archetypes.Models;
using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.Expansions.Entities;

namespace RoleRollsPocketEdition.Archetypes.Entities;

public class ArchertypePowerDescription : Entity
{
    public Guid ArchetypeId { get; set; }
    public Archetype Archetype { get; set; }
    public Guid? ExpansionId { get; set; }
    public Expansion? Expansion { get; set; }
    
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string GameDescription { get; set; } = "";
    public int RequiredLevel { get; set; } = 1;

    public ArchertypePowerDescription()
    {
        
    }

    public ArchertypePowerDescription(PowerDescriptionModel model)
    {
        Id = model.Id;
        Name = model.Name;
        Description = model.Description;
        GameDescription = model.GameDescription;
        RequiredLevel = model.Level;
    }

    public void Update(PowerDescriptionModel model)
    {
        Name = model.Name;
        Description = model.Description;
        GameDescription = model.GameDescription;
        RequiredLevel = model.Level;
    }
}


