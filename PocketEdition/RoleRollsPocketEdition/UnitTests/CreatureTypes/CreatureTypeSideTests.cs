using FluentAssertions;
using RoleRollsPocketEdition.Creatures.Entities;
using RoleRollsPocketEdition.CreatureTypes.Entities;
using Xunit;

namespace RoleRollsPocketEdition.UnitTests.CreatureTypes;

public class CreatureTypeSideTests
{
    [Theory]
    [InlineData(true, false, true, false)]
    [InlineData(false, true, false, true)]
    [InlineData(true, true, true, true)]
    [InlineData(false, false, true, true)]
    public void Heroes_pick_ally_types_and_monsters_pick_enemy_types(bool ally, bool enemy, bool hero, bool monster)
    {
        var type = new CreatureType { CanBeAlly = ally, CanBeEnemy = enemy };

        type.CanBeChosenBy(CreatureCategory.Hero).Should().Be(hero);
        type.CanBeChosenBy(CreatureCategory.Monster).Should().Be(monster);
    }
}
