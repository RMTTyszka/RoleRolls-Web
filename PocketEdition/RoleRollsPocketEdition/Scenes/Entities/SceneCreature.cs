using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.Creatures.Entities;

namespace RoleRollsPocketEdition.Scenes.Entities
{
    public class SceneCreature : Entity
    {
        public Guid SceneId { get; set; }
        public Scene Scene { get; set; }
        public Guid CreatureId { get; set; }

        public bool Hidden { get; set; }
        public CreatureCategory CreatureCategory { get; set; }
        /// <summary>Maneuver used in the creature's last action. Its evasion effects last until the next one.</summary>
        public Guid? ManeuverId { get; set; }
        public Guid? ManeuverAllyId { get; set; }
        /// <summary>Maneuver with a duration. It stays through other actions until it is ended.</summary>
        public Guid? LastingManeuverId { get; set; }
        public Guid? LastingManeuverAllyId { get; set; }
    }
}


