using RoleRollsPocketEdition.Archetypes.Entities;
using RoleRollsPocketEdition.Bonuses;
using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates.Skills;
using RoleRollsPocketEdition.Expansions;

namespace RoleRollsPocketEdition.DefaultUniverses.LandOfHeroes.CampaignTemplates.Expansions;

public static class OfLordsAndLaborsExpansion
{
    // Rule of thumb for these powers: none of them changes hit, weapon damage, evasion or block,
    // so they leave the balance between weapon and armor categories untouched.
    // The texts are repeated in the Land of Heroes rulebook; change both together.
    public static ExpansionDefinition Definition => new()
    {
        Id = Guid.Parse("c95a899d-b75a-4c93-994d-71bf348a2ae3"),
        Name = "Of Lords and Labors",
        Archetypes =
        [
            Class("428ab35b-f044-42d3-a97f-e7985cf465b7", "Blacksmith",
                "Vive da forja e cuida do equipamento do grupo.",
                LandOfHeroesSkill.Athletics, "160bbb29-ef66-48ee-94d2-3b89bc4f0cff",
                Power("4b160ad0-f1df-471b-b762-29db628e3857", 1, "Smith's Eye",
                    "Conserta objetos de metal. Ao examinar uma arma, armadura ou escudo, sabe o nível e os defeitos."),
                Power("35275d2f-8c03-4650-8b31-c4eb74a63c0e", 3, "Forge",
                    "Com forja e material, faz em uma semana uma arma, armadura ou escudo de nível até o seu."),
                Power("fd79c667-ea38-4fb9-90d1-69b094fe88a6", 6, "Forge Skin",
                    "Vantagem I para Resistir Ferimento."),
                Power("afc6afba-0c38-48ae-b2ba-aba4fc1e2d6e", 9, "Iron Breaker",
                    "Arromba fechaduras, grades e correntes de metal em alguns minutos, sem teste."),
                Power("dc6a839d-81db-423a-a9c7-9368ac632fe9", 12, "Master Smith",
                    "Forja em um dia o que levava uma semana. O que você forja não quebra."),
                Power("a1d3661c-d5ff-4d7e-9336-561b8b531572", 18, "Legendary Work",
                    "Uma vez na campanha, forja uma obra lendária, com um efeito combinado com o mestre.")),
            Class("839a97b9-6a36-4313-b46c-b167fcb4836e", "Cooker",
                "Mantém o grupo alimentado e de pé.",
                LandOfHeroesSkill.Survival, "d4c1463e-c397-4965-bca9-0ee2818cddfd",
                Power("639a3858-df55-40c6-96f8-2bd93bb5652c", 1, "Hot Meal",
                    "1 vez por dia, cozinha por uma hora para até 6 pessoas. Cada uma recupera Moral igual a 2 + 2 × seu nível."),
                Power("1c31c42e-b2a7-45a2-b73d-78cc4eb62435", 3, "Road Rations",
                    "Onde houver o que caçar ou colher, o grupo não passa fome."),
                Power("58a811fe-9ad0-4548-ba72-2efbda18de22", 6, "House Special",
                    "Quem comeu a sua refeição tem Vantagem I em testes de Resistência até o dia seguinte."),
                Power("d646adf2-48b4-4cdb-b495-d495b0984e2c", 9, "Quick Bite",
                    "3 vezes por dia. Gasta a Ação de Ataque: um aliado ao seu lado recupera Moral igual a 2 + 2 × seu nível."),
                Power("7c439a0d-8d5e-4846-8d3d-29c28fdbc0a8", 12, "Hearty Stew",
                    "A Hot Meal também recupera Vida, no mesmo valor."),
                Power("f95e7637-824a-4425-9eb5-f0adfc0df0f9", 18, "Royal Banquet",
                    "1 vez por semana, a refeição recupera toda a Vida, Moral e Mana de até 6 pessoas.")),
            Class("d88bdc8c-198e-498e-b103-ac6e6fc51bc8", "Carpenter",
                "Constrói, escora, derruba e arma ciladas.",
                LandOfHeroesSkill.Athletics, "2d74aef0-07a8-4853-87ce-dc30ab1f7d0d",
                Power("bd9e568c-f291-4ec5-8940-2bf95d8f74b7", 1, "Woodwork",
                    "Conserta e constrói objetos de madeira. Vantagem II para achar falhas e passagens em construções."),
                Power("735b84b7-7496-4e86-9fd0-ff4850f7f0ef", 3, "Barricade",
                    "Gasta a Ação de Ataque: fecha uma passagem de até 3 m com o que houver à mão. Atravessar custa uma Ação de Movimento."),
                Power("aaae259e-4df3-472b-8cda-62160621dc92", 6, "Snare",
                    "Monta uma armadilha em 10 minutos. Quem passar sofre um ataque especial seu com Observar. Se acertar, fica preso até gastar uma Ação de Movimento."),
                Power("1b245eaa-019b-4ad4-9e7a-ba59acf55ba6", 9, "Field Builder",
                    "Em uma hora, ergue um abrigo, uma ponte ou uma escada."),
                Power("253e44c5-4f71-42d4-bf44-f42668723517", 12, "Collapse",
                    "Com alguns minutos de preparo, derruba uma estrutura de madeira ou uma escora."),
                Power("4b9d9f83-5099-4cc0-8cf3-0f24277e0148", 18, "Stronghold",
                    "Com trabalhadores e material, ergue em um mês uma sede fortificada para o grupo.")),
            Class("f353559b-0221-4e59-90b6-3fcdc83c1caf", "Alchemist",
                "Prepara poções, antídotos e frascos perigosos.",
                LandOfHeroesSkill.Treatment, "d2502dda-2425-4234-a1eb-f5e91a0fa23d",
                Power("d31e906a-75b1-4e1d-82b3-19f213eea706", 1, "Healing Draught",
                    "Prepara 2 poções por dia. Gasta a Ação de Ataque para usar ou dar uma: quem bebe recupera Vida igual a 2 + 2 × seu nível. Poções não usadas estragam no dia seguinte."),
                Power("ca1ed078-60d9-4542-aac7-b07040b021ac", 3, "Antidote",
                    "No lugar de uma poção, faz um antídoto. Quem bebe refaz o teste contra um veneno ou doença, com Vantagem II."),
                Power("d435dae4-13cd-4d6e-9f52-3794cf853382", 6, "Fire Flask",
                    "No lugar de uma poção, faz um frasco de fogo. Gasta a Ação de Ataque: arremessa o frasco como um ataque especial com Causar Ferimento. Se acertar, causa dano de Fogo igual a 2 + 2 × seu nível, sem bloqueio."),
                Power("fc02bae9-1cab-41e6-af74-2dcc1e04111a", 9, "Analyze",
                    "Identifica poções, venenos, substâncias e sinais de magia."),
                Power("0a309aaa-9cc1-42f0-bc64-2c30bdd0b707", 12, "Mana Tonic",
                    "No lugar de uma poção, faz um tônico que recupera 1 Mana."),
                Power("f29e41fd-4271-4d54-ad09-7670a0f922fc", 18, "Elixir of Life",
                    "1 vez por semana, uma criatura recupera toda a Vida e Moral, mesmo com Vida 0.")),
            Class("44d09887-f350-4c2c-9063-7a44abe15aef", "Animal Handler",
                "Viaja e luta ao lado de um animal.",
                LandOfHeroesSkill.Awareness, "f3be3f80-2236-427d-9e06-bb21393a3a98",
                Power("f08428d8-ec47-497a-b705-7ef383a988a5", 1, "Companion",
                    "Tem um animal companheiro do seu nível, como um lobo. Ele só ataca quando você gasta a sua Ação de Ataque para isso."),
                Power("3f2285b5-24d7-43ed-8f8b-4e7c9d4b5abc", 3, "Beast Speech",
                    "Usa Diplomacia com animais, com Vantagem I."),
                Power("1f27eb20-d299-4f79-91f5-ce2982121b24", 6, "Tracker",
                    "Com o companheiro por perto, Vantagem II para procurar e seguir rastros."),
                Power("6888aef6-e46d-4cf7-a7f6-296b94705851", 9, "Calm Beast",
                    "Gasta a Ação de Ataque: ataque especial com Sentir contra um animal hostil. Se acertar, ele para de atacar até ser ferido."),
                Power("e24f290b-5a36-4d95-8be7-4b036a22c8f4", 12, "Pack",
                    "Pode ter dois companheiros. Cada Ação de Ataque comanda só um deles."),
                Power("1abf3c61-94ae-42c4-874e-57ee9b072e84", 18, "Great Beast",
                    "O companheiro pode ser uma fera grande ou uma montaria voadora, combinada com o mestre.")),
            Class("9b293746-5524-46db-9683-292676ac1cfa", "Merchant",
                "Resolve com dinheiro, contatos e boa conversa.",
                LandOfHeroesSkill.Empathy, "e6669656-1dae-40c8-8d89-798e733d209e",
                Power("505f00be-1fd8-46b9-8551-b131bcd3c3f3", 1, "Haggle",
                    "Vantagem II para negociar. Sabe o valor do que examina e se é verdadeiro."),
                Power("27bb3620-f07f-4158-bc28-a40394e43a2d", 3, "Contacts",
                    "Em qualquer cidade, acha quem venda ou compre o que não for lendário."),
                Power("22dd0f20-4ffb-4e6f-977b-9489ec792a0e", 6, "I Have That",
                    "1 vez por dia, tira da mochila um item comum que não estava anotado."),
                Power("c6138340-4817-4942-885b-ba6226d2358a", 9, "Everyone Has a Price",
                    "Com um pagamento e um teste de Diplomacia, faz um inimigo capaz de negociar desistir da luta."),
                Power("62f9aab1-7e61-427b-a79b-153b2bc945d9", 12, "Caravan",
                    "Tem carroças e empregados que levam carga e guardam os bens do grupo. Eles não lutam."),
                Power("aa6571be-95e3-4d19-89a9-cef8d18aa0ee", 18, "Trade Empire",
                    "1 vez por sessão, consegue um item raro ou um grande favor em troca de dinheiro.")),
            Class("0b568bed-1a43-4e0c-8ac7-0a91595d02f2", "Noble",
                "Abre portas e sustenta o ânimo de quem o segue.",
                LandOfHeroesSkill.Knowledge, "940c3de8-e2b0-479e-bd8a-f5790d16a131",
                Power("4391307e-d683-4031-8e9d-fccf5fc0bb5a", 1, "Title",
                    "É recebido por autoridades e consegue hospedagem para o grupo."),
                Power("eae4e0a6-4bf0-425b-9970-1c062f048242", 3, "Retinue",
                    "Tem um criado fiel que carrega bagagem e leva recados. Ele não luta."),
                Power("1760f5be-f545-4c7f-a2ae-10383e7ab177", 6, "Rally",
                    "1 vez por dia. Gasta a Ação de Ataque: cada aliado que ouvir recupera Moral igual a 2 + 2 × seu nível."),
                Power("78c08608-13aa-42cf-a1e1-053d62b0288f", 9, "Courtier",
                    "Vantagem II em Diplomacia, Blefe e História em cortes e palácios."),
                Power("e5abf324-8f39-4639-b8c3-e7ab05fc2a96", 12, "Commanding Presence",
                    "Gasta a Ação de Ataque: ataque especial com Diplomacia. Se acertar, o alvo não pode atacar você até o seu próximo turno. 1 vez por alvo em cada cena."),
                Power("1b06ab74-b818-473d-bb2b-376f8b84f758", 18, "Call to Arms",
                    "1 vez por semana, convoca tropas ou um grande favor de quem lhe deve lealdade.")),
            Class("cc4eb005-f7d8-444c-ac78-ce65ace0a038", "Entertainer",
                "Acrobata, ator e ilusionista de feira.",
                LandOfHeroesSkill.Nimbleness, "0bf837b5-a974-46ac-82f6-0f6348818dbe",
                Power("0e325902-4b19-420e-bd1e-a3076ae7f23b", 1, "Showtime",
                    "Junta uma plateia e consegue hospedagem e trocados. Vantagem II para prender a atenção de quem assiste."),
                Power("44d0e59c-3cb0-4b79-b33c-1a7340033854", 3, "Mimicry",
                    "Imita vozes e monta disfarces, com Vantagem II em Blefe para se passar por outra pessoa."),
                Power("33394a97-95ce-4f20-8b18-b79ef9ef16e4", 6, "Encore",
                    "1 vez por dia, um show de uma hora faz cada aliado recuperar 1 Mana."),
                Power("2965e970-a6c2-4d01-a761-1f268978361c", 9, "Misdirection",
                    "Gasta a Ação de Ataque: ataque especial com Blefe. Se acertar, o alvo não usa Ação Imediata nem faz ataque de oportunidade até o seu próximo turno."),
                Power("09c03305-83f4-4bb7-b7aa-ccadf751312d", 12, "Mockery",
                    "Gasta a Ação de Ataque: ataque especial com Blefe. Se acertar, causa dano na Moral igual a 2 + 2 × seu nível."),
                Power("310caf8e-ae6d-4f88-ae9d-679e4d83d64b", 18, "Living Legend",
                    "É reconhecido em toda parte. 1 vez por sessão, uma multidão age a seu favor."))
        ]
    };

    private static Archetype Class(string id, string name, string description, LandOfHeroesSkill skill,
        string bonusId, params ArchertypePowerDescription[] powers) =>
        new()
        {
            Id = Guid.Parse(id),
            Name = name,
            Description = description,
            Details = "",
            Bonuses =
            [
                new Bonus
                {
                    Id = Guid.Parse(bonusId),
                    Value = 1,
                    Property = new Property(LandOfHeroesSkills.SkillIds[skill], PropertyType.Skill),
                    Application = BonusApplication.Property,
                    Origin = BonusOrigin.Innate,
                    Type = BonusType.Buff
                }
            ],
            PowerDescriptions = [.. powers]
        };

    private static ArchertypePowerDescription Power(string id, int level, string name, string rule) =>
        new() { Id = Guid.Parse(id), RequiredLevel = level, Name = name, GameDescription = rule };
}
