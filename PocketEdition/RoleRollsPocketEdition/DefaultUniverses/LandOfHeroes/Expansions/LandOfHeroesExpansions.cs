using RoleRollsPocketEdition.Expansions;

namespace RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates.Expansions;

public static class LandOfHeroesExpansions
{
    // Add one ExpansionDefinition per expansion here; the loader creates and updates it on startup.
    public static List<ExpansionDefinition> All => [OfLordsAndLaborsExpansion.Definition];
}
