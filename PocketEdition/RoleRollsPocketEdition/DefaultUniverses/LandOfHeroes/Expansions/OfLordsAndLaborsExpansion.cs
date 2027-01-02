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
            Cook,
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

    private static Archetype Cook => new()
    {
        Id = Guid.Parse("839a97b9-6a36-4313-b46c-b167fcb4836e"),
        Name = "Cook",
        Description = "",
        Details = "",
        // Powers have no minimum level.
        PowerDescriptions =
        [
            Power("e6595fa1-0f99-4b2c-9b55-b6336e9f9807", "Flambar",
                "Ataque em cone que causa dano de fogo."),
            Power("c2883a16-8dfe-45eb-940e-aff611a845f8", "Biscoitos",
                "Leva um descanso curto para fazer. Teste com Intuição, na Complexidade que você escolher: cada sucesso faz um biscoito que cura x, e quanto mais alta a Complexidade, mais ele cura. A cura recupera Vida e depois Moral. 1/dia."),
            Power("f6712ffe-90e5-4b04-9e76-524f92ec4a02", "Picar Cebola",
                "Ação total. Arremessa a até 9 m, em uma área de 1,5 m de raio. Faz uma única rolagem para toda a área, com a especialidade de ataque da sua arma, contra Resistir Veneno ou Doença. A náusea causa −2 em Acerto e em ataques especiais e dura 1 turno por sucesso. 1/combate."),
            Power("d6aed2cc-a402-4100-bd7f-c3cd706a7157", "Preparar Filé",
                "Dá um bônus de dano por acerto."),
            Power("79be1618-b0a5-4a04-8c93-8e36f0ac0d72", "Ovo Cozido",
                "Dá um bônus de Bloqueio."),
            Power("1b789506-084c-4c9e-b42a-2d84eb6c081a", "Adicionar Picância",
                "Dá um bônus em Ataque Especial."),
            Power("4f1f8d55-cbcd-4618-92b6-ba7c129ce975", "Picotar",
                "Realiza um ataque extra nesta rodada."),
            Power("3a9bdae0-f994-4ad8-a789-5782646b0839", "Amassar",
                "Realiza um ataque normal, que faz o alvo perder Bloqueio."),
            Power("baafaa09-9a40-4a5e-b7f4-8dc21ae09ec1", "Temperar",
                "Só pode ser usado em criaturas sangrando. É uma ação livre e tira Resistências do alvo."),
            Power("fad7c87d-eece-4693-96c1-ee07b0ca54fd", "Banquete",
                "Usado somente fora de combate. Cura todo mundo."),
            Power("8c18d9fc-daac-4bd3-a889-49e0980f3b85", "Suco de Espinafre",
                "Dá um bônus de Resistências.")
        ]
    };

    private static ArchertypePowerDescription Power(string id, string name, string text) =>
        new() { Id = Guid.Parse(id), RequiredLevel = 1, Name = name, GameDescription = text };
}
