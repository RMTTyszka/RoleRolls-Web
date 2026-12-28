using RoleRollsPocketEdition.Campaigns.Entities;
using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.Rolls.Entities;
using RoleRollsPocketEdition.Scenes.Models;

namespace RoleRollsPocketEdition.Scenes.Entities
{
    public class Scene : Entity
    {
        public Scene()
        {
        }

        public Scene(Guid campaignId, SceneModel sceneModel)
        {
            CampaignId = campaignId;
            Id = sceneModel.Id;
            Name = sceneModel.Name;
        }

        public Guid CampaignId { get; set; }
        public Campaign Campaign { get; set; }
        public ICollection<SceneAction> Actions { get; set; } = new List<SceneAction>();
        public SceneBoard? Board { get; set; }
        public ICollection<SceneCreature> Creatures { get; set; } = new List<SceneCreature>();
        public ICollection<SceneInitiativeEntry> Initiative { get; set; } = new List<SceneInitiativeEntry>();
        public ICollection<Roll> Rolls { get; set; } = new List<Roll>();

        public string Name { get; set; }
        public SceneStatus Status { get; set; }

        public void Update(SceneModel sceneModel)
        {
            Name = sceneModel.Name;
        }

        public bool RemoveCreature(Guid creatureId)
        {
            var sceneCreatures = Creatures.Where(creature => creature.CreatureId == creatureId).ToList();
            if (sceneCreatures.Count == 0)
                return false;

            foreach (var sceneCreature in sceneCreatures)
            {
                Creatures.Remove(sceneCreature);
            }

            RemoveFromInitiative(creatureId);
            return true;
        }

        public bool RemoveFromInitiative(Guid creatureId)
        {
            var entry = Initiative.SingleOrDefault(entry => entry.CreatureId == creatureId);
            if (entry is null)
                return false;

            Initiative.Remove(entry);
            foreach (var (remainingEntry, index) in Initiative
                         .OrderBy(remainingEntry => remainingEntry.Position)
                         .Select((remainingEntry, index) => (remainingEntry, index)))
            {
                remainingEntry.Position = index + 1;
            }

            return true;
        }
    }

    public enum SceneStatus
    {
        Active = 0,
        Hidden = 1,
        Finalized = 2,
    }
}


