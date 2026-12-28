using RoleRollsPocketEdition.Core.Authorization;
using RoleRollsPocketEdition.Creatures.Entities;

namespace RoleRollsPocketEdition.Scenes.Models
{
    public class SceneCreatureModel : ICreatureReference
    {
        public Guid CreatureId { get; set; }
        public CreatureCategory CreatureCategory { get; set; }
        public bool Hidden { get; set; }

        public Guid GetReferencedCreatureId() => CreatureId;
    }
}


