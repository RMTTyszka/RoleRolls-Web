using RoleRollsPocketEdition.Expansions;

namespace RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates.Expansions;

public static class OfLordsAndLaborsExpansion
{
    // The classes have no bonuses or powers yet: they are only added when the game's author defines them.
    public static ExpansionDefinition Definition => new()
    {
        Id = Guid.Parse("c95a899d-b75a-4c93-994d-71bf348a2ae3"),
        Name = "Of Lords and Labors",
        Archetypes =
        [
            new() { Id = Guid.Parse("428ab35b-f044-42d3-a97f-e7985cf465b7"), Name = "Blacksmith", Description = "", Details = "" },
            new() { Id = Guid.Parse("839a97b9-6a36-4313-b46c-b167fcb4836e"), Name = "Cooker", Description = "", Details = "" },
            new() { Id = Guid.Parse("d88bdc8c-198e-498e-b103-ac6e6fc51bc8"), Name = "Carpenter", Description = "", Details = "" },
            new() { Id = Guid.Parse("f353559b-0221-4e59-90b6-3fcdc83c1caf"), Name = "Alchemist", Description = "", Details = "" },
            new() { Id = Guid.Parse("44d09887-f350-4c2c-9063-7a44abe15aef"), Name = "Animal Handler", Description = "", Details = "" },
            new() { Id = Guid.Parse("9b293746-5524-46db-9683-292676ac1cfa"), Name = "Merchant", Description = "", Details = "" },
            new() { Id = Guid.Parse("0b568bed-1a43-4e0c-8ac7-0a91595d02f2"), Name = "Noble", Description = "", Details = "" },
            new() { Id = Guid.Parse("cc4eb005-f7d8-444c-ac78-ce65ace0a038"), Name = "Entertainer", Description = "", Details = "" }
        ]
    };
}
