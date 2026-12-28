using FluentAssertions;
using RoleRollsPocketEdition.Scenes.Entities;
using Xunit;

namespace RoleRollsPocketEdition.UnitTests.Scenes.Entities;

public class SceneRemoveCreatureTests
{
    private readonly Guid _first = Guid.NewGuid();
    private readonly Guid _second = Guid.NewGuid();
    private readonly Guid _third = Guid.NewGuid();

    [Fact]
    public void RemoveCreatureShouldRemoveItFromSceneAndInitiativeAndCloseTheGap()
    {
        var scene = CreateScene();

        scene.RemoveCreature(_second).Should().BeTrue();

        scene.Creatures.Select(creature => creature.CreatureId).Should().Equal(_first, _third);
        scene.Initiative.Select(entry => (entry.CreatureId, entry.Position))
            .Should().Equal((_first, 1), (_third, 2));
    }

    [Fact]
    public void RemoveCreatureShouldWorkBeforeInitiativeIsRolled()
    {
        var scene = CreateScene();
        scene.Initiative.Clear();

        scene.RemoveCreature(_second).Should().BeTrue();

        scene.Creatures.Should().HaveCount(2);
    }

    [Fact]
    public void RemoveCreatureShouldChangeNothingWhenCreatureIsNotInScene()
    {
        var scene = CreateScene();

        scene.RemoveCreature(Guid.NewGuid()).Should().BeFalse();

        scene.Creatures.Should().HaveCount(3);
        scene.Initiative.Select(entry => entry.Position).Should().Equal(1, 2, 3);
    }

    [Fact]
    public void RemoveFromInitiativeShouldKeepCreatureInScene()
    {
        var scene = CreateScene();

        scene.RemoveFromInitiative(_first).Should().BeTrue();

        scene.Creatures.Should().HaveCount(3);
        scene.Initiative.Select(entry => (entry.CreatureId, entry.Position))
            .Should().Equal((_second, 1), (_third, 2));
    }

    private Scene CreateScene()
    {
        var scene = new Scene { Id = Guid.NewGuid() };
        foreach (var (creatureId, index) in new[] { _first, _second, _third }.Select((id, index) => (id, index)))
        {
            scene.Creatures.Add(new SceneCreature { SceneId = scene.Id, CreatureId = creatureId });
            scene.Initiative.Add(new SceneInitiativeEntry
            {
                SceneId = scene.Id,
                CreatureId = creatureId,
                Position = index + 1
            });
        }

        return scene;
    }
}
