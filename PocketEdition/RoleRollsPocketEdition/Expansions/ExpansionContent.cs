namespace RoleRollsPocketEdition.Expansions;

public static class ExpansionContent
{
    /// <summary>Content without an expansion belongs to the base template and is always available.</summary>
    public static bool IsAvailable(Guid? expansionId, IReadOnlyCollection<Guid> activeExpansionIds) =>
        expansionId is null || activeExpansionIds.Contains(expansionId.Value);
}
