using RoleRollsPocketEdition.Archetypes.Entities;
using RoleRollsPocketEdition.Bonuses;
using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates.Skills;
using RoleRollsPocketEdition.Expansions;

namespace RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates.Expansions;

public static class OfLordsAndLaborsExpansion
{
    // Bonuses and powers are only added when the game's author defines them.
    public static ExpansionDefinition Definition => new()
    {
        Id = Guid.Parse("c95a899d-b75a-4c93-994d-71bf348a2ae3"),
        Name = "Of Lords and Labors",
        Archetypes =
        [
            Blacksmith,
            new() { Id = Guid.Parse("839a97b9-6a36-4313-b46c-b167fcb4836e"), Name = "Cooker", Description = "", Details = "" },
            new() { Id = Guid.Parse("d88bdc8c-198e-498e-b103-ac6e6fc51bc8"), Name = "Carpenter", Description = "", Details = "" },
            new() { Id = Guid.Parse("f353559b-0221-4e59-90b6-3fcdc83c1caf"), Name = "Alchemist", Description = "", Details = "" },
            new() { Id = Guid.Parse("44d09887-f350-4c2c-9063-7a44abe15aef"), Name = "Animal Handler", Description = "", Details = "" },
            new() { Id = Guid.Parse("9b293746-5524-46db-9683-292676ac1cfa"), Name = "Merchant", Description = "", Details = "" },
            new() { Id = Guid.Parse("0b568bed-1a43-4e0c-8ac7-0a91595d02f2"), Name = "Noble", Description = "", Details = "" },
            new() { Id = Guid.Parse("cc4eb005-f7d8-444c-ac78-ce65ace0a038"), Name = "Entertainer", Description = "", Details = "" }
        ]
    };

    private static Archetype Blacksmith => new()
    {
        Id = Guid.Parse("428ab35b-f044-42d3-a97f-e7985cf465b7"),
        Name = "Blacksmith",
        Description = "Cada poder pode ser escolhido duas vezes; a segunda aumenta o número de usos.",
        Details = "",
        Bonuses =
        [
            new Bonus
            {
                Id = Guid.Parse("edf6221c-4a83-41e9-b50b-e19ebb1bf51c"),
                Value = 1,
                Property = new Property(LandOfHeroesSkills.SkillIds[LandOfHeroesSkill.Resistance], PropertyType.Skill),
                Application = BonusApplication.Property,
                Origin = BonusOrigin.Innate,
                Type = BonusType.Buff
            }
        ],
        // Powers have no minimum level.
        PowerDescriptions =
        [
            Power("634ae623-2924-4123-a23a-23179a6b21c9", "Amolar",
                "Faz um Teste de Poder. Amola x armas, dando +1 no acerto. Duração: 2 combates. 1/dia."),
            Power("676f32b1-a90b-4681-92d2-5d006eabd61f", "Achatamento",
                "Ação de ataque total. Realiza um ataque normal e, adicionalmente, um ataque especial com Força e Causar Ferimento, contra a resistência do alvo, para deixá-lo atordoado. 1/combate."),
            Power("0bb26c78-c98e-46f0-8d68-68415cb0a349", "Fundir",
                "Desfere um ataque em área, em um cone. 1/combate."),
            Power("a11e94cc-9996-4361-9f52-2c2b7f3f998b", "Endurecer",
                "Recebe um bônus de proteção por x turnos. 1/dia."),
            Power("850b4251-c27d-4308-8910-42d56fc78f21", "Pinçar",
                "Como o Achatamento, mas impede a criatura de sair do seu alcance. 1/combate."),
            Power("5550ef54-a075-4912-88e9-a40b91859b3e", "Liga Metálica",
                "Como o Amolar, mas mexe nas armaduras e dá um bônus de Esquiva. 1/dia."),
            Power("0761c146-ce86-45fd-bbda-7eb2307c0161", "Clangor",
                "Se uma criatura passar a 4,5 m do ferreiro, ele bate seu martelo, causando Clangor e desviando a atenção da criatura, o que dá oportunidade para se aproximar dela e interromper seu movimento. Similar ao poder do Guerreiro. 1/combate."),
            Power("e9767a81-1d1e-41b5-95d3-442432739342", "Arremesso de Ferramenta",
                "Desfere um ataque à distância com sua arma corpo a corpo, sem perder a arma. 1/combate.")
        ]
    };

    private static ArchertypePowerDescription Power(string id, string name, string text) =>
        new() { Id = Guid.Parse(id), RequiredLevel = 1, Name = name, GameDescription = text };
}
