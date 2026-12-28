using RoleRollsPocketEdition.Bonuses;

namespace RoleRollsPocketEdition.Attacks.Maneuvers;

/// <summary>
/// Advantage and disadvantage add or remove dice, buff and debuff add or subtract from the value.
/// Dice grades from different sources do not stack: the highest one counts.
/// </summary>
public readonly record struct RollModifiers(int Advantage = 0, int Disadvantage = 0, int Buff = 0, int Debuff = 0)
{
    public int Dice => Advantage - Disadvantage;

    public int Value => Buff - Debuff;

    public RollModifiers Combine(RollModifiers other) => new(
        Math.Max(Advantage, other.Advantage),
        Math.Max(Disadvantage, other.Disadvantage),
        Buff + other.Buff,
        Debuff + other.Debuff);

    /// <summary>The die grade picked by the player: negative means disadvantage.</summary>
    public static RollModifiers FromDice(int grade) => new(Math.Max(grade, 0), Math.Max(-grade, 0));

    public static RollModifiers From(IEnumerable<Bonus> bonuses, BonusApplication application)
    {
        var applicable = bonuses.Where(bonus => bonus.Application == application).ToList();
        int Sum(BonusType type) =>
            applicable.Where(bonus => bonus.Type == type).ToList().SumBonus(application, null);

        return new RollModifiers(
            Sum(BonusType.Advantage),
            Sum(BonusType.Disadvantage),
            Sum(BonusType.Buff),
            Sum(BonusType.Debuff));
    }
}
