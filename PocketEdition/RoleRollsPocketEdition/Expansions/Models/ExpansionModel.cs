namespace RoleRollsPocketEdition.Expansions.Models;

public class ExpansionModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public bool Active { get; set; }
    public List<string> CreatureTypes { get; set; } = [];
    public List<string> Archetypes { get; set; } = [];
    /// <summary>Power descriptions and spells, including the ones added to base archetypes.</summary>
    public List<string> Powers { get; set; } = [];
}
