using System.Text;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RoleRollsPocketEdition.Archetypes.Entities;
using RoleRollsPocketEdition.Bonuses;
using RoleRollsPocketEdition.Campaigns.Entities;
using RoleRollsPocketEdition.Core.Authentication.Users;
using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.Creatures.Entities;
using RoleRollsPocketEdition.CreatureTypes.Entities;
using RoleRollsPocketEdition.Damages.Entities;
using RoleRollsPocketEdition.Encounters.Entities;
using RoleRollsPocketEdition.Expansions.Entities;
using RoleRollsPocketEdition.Itens;
using RoleRollsPocketEdition.Itens.Configurations;
using RoleRollsPocketEdition.Itens.Templates;
using RoleRollsPocketEdition.Powers.Entities;
using RoleRollsPocketEdition.Rolls.Entities;
using RoleRollsPocketEdition.Scenes.Entities;
using RoleRollsPocketEdition.Scenes.Models;
using RoleRollsPocketEdition.Spells.Entities;
using RoleRollsPocketEdition.Templates.Entities;
using RoleRollsPocketEdition.Templates.Entities.Json;
using Attribute = RoleRollsPocketEdition.Creatures.Entities.Attribute;

namespace RoleRollsPocketEdition.Infrastructure
{
    public class RoleRollsDbContext : DbContext
    {
        public DbSet<Creature> Creatures { get; set; }
        public DbSet<Attribute> Attributes { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<SpecificSkill> MinorSkills { get; set; }
        public DbSet<Vitality> Vitalities { get; set; }
        public DbSet<CreaturePower> CreaturePowers { get; set; }
        public DbSet<CampaignTemplate> CampaignTemplates { get; set; }
        public DbSet<AttributeTemplate> AttributeTemplates { get; set; }
        public DbSet<SkillTemplate> SkillTemplates { get; set; }
        public DbSet<SpecificSkillTemplate> MinorSkillTemplates { get; set; }
        public DbSet<VitalityTemplate> VitalityTemplates { get; set; }
        public DbSet<CreatureCondition> CreatureConditions { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<Roll> Rolls { get; set; }
        public DbSet<Scene> CampaignScenes { get; set; }
        public DbSet<SceneBoard> SceneBoards { get; set; }
        public DbSet<SceneCreature> SceneCreatures { get; set; }
        public DbSet<SceneInitiativeEntry> SceneInitiativeEntries { get; set; }
        public DbSet<CampaignPlayer> CampaignPlayers { get; set; }
        public DbSet<PowerTemplate> PowerTemplates { get; set; }
        public DbSet<Defense> Defenses { get; set; }
        public DbSet<DefenseTemplate> DefenseTemplates { get; set; }
        public DbSet<SceneAction> SceneActions { get; set; }
        public DbSet<ItemTemplate> ItemTemplates { get; set; }
        public DbSet<WeaponTemplate> WeaponTemplates { get; set; }
        public DbSet<ConsumableTemplate> ConsumableTemplates { get; set; }
        public DbSet<ArmorTemplate> ArmorTemplates { get; set; }
        public DbSet<ItemInstance> ItemInstances { get; set; }
        public DbSet<Inventory> Inventory { get; set; }
        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<ItemConfiguration> ItemConfigurations { get; set; }
        public DbSet<DamageType> DamageTypes { get; set; }
        public DbSet<Archetype> Archetypes { get; set; }
        public DbSet<CreatureType> CreatureTypes { get; set; }
        public DbSet<Bonus> Bonus { get; set; }
        public DbSet<Encounter> Encounters { get; set; }
        public DbSet<ArchertypePowerDescription> ArchertypePowerDescriptions { get; set; }
        public DbSet<Spell> Spells { get; set; }
        public DbSet<SpellCircle> SpellCircles { get; set; }
        public DbSet<Expansion> Expansions { get; set; }

        private readonly IConfiguration _configuration;

        public RoleRollsDbContext(DbContextOptions<RoleRollsDbContext> options, IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.EnableSensitiveDataLogging()
                .LogTo(Console.WriteLine, LogLevel.Error)
                .EnableDetailedErrors();
            optionsBuilder.UseNpgsql(_configuration.GetConnectionString("RoleRolls") ?? string.Empty);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Ignore<FormulaToken>();
            modelBuilder.Ignore<SceneBoardState>();
            modelBuilder.Ignore<SceneBoardStroke>();
            modelBuilder.Ignore<SceneBoardToken>();
            modelBuilder.Ignore<SceneBoardViewport>();
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(Entity).IsAssignableFrom(entityType.ClrType) && entityType.BaseType is null)
                {
                    modelBuilder.Entity(entityType.ClrType).HasKey("Id");
                }
                else
                {
                    Console.WriteLine($"Entity type {entityType.ClrType} is not supported");
                }

                var stringProperties = entityType.ClrType.GetProperties()
                    .Where(p => p.PropertyType == typeof(string) &&
                                !p.IsDefined(typeof(NotMappedAttribute), inherit: true));

                foreach (var property in stringProperties)
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .Property(property.Name)
                        .IsRequired(false)
                        .HasMaxLength(450);
                }
            }

            base.OnModelCreating(modelBuilder);
            ModelCreature(modelBuilder);
            ModelArchetype(modelBuilder);
            ModelExpansion(modelBuilder);
            ModelSpells(modelBuilder);
            modelBuilder.Owned<Property>();

            var formulaTokensJsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            formulaTokensJsonOptions.Converters.Add(new FormulaTokenTypeJsonConverter());

            var serializeFormulaTokens = (Func<List<FormulaToken>?, string>)(tokens =>
                JsonSerializer.Serialize(tokens ?? new List<FormulaToken>(), formulaTokensJsonOptions));

            var formulaTokensConverter = new ValueConverter<List<FormulaToken>, string>(
                v => serializeFormulaTokens(v),
                v => string.IsNullOrWhiteSpace(v)
                    ? new List<FormulaToken>()
                    : JsonSerializer.Deserialize<List<FormulaToken>>(v, formulaTokensJsonOptions) ??
                      new List<FormulaToken>());

            var formulaTokensComparer = new ValueComparer<List<FormulaToken>>(
                (c1, c2) => serializeFormulaTokens(c1) == serializeFormulaTokens(c2),
                c => serializeFormulaTokens(c).GetHashCode(),
                c => JsonSerializer.Deserialize<List<FormulaToken>>(serializeFormulaTokens(c),
                    formulaTokensJsonOptions) ?? new List<FormulaToken>());

            var sceneBoardJsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            var serializeSceneBoardState = (Func<SceneBoardState?, string>)(state =>
                JsonSerializer.Serialize(state ?? SceneBoardState.CreateEmpty(), sceneBoardJsonOptions));

            var sceneBoardStateConverter = new ValueConverter<SceneBoardState, string>(
                value => serializeSceneBoardState(value),
                value => string.IsNullOrWhiteSpace(value)
                    ? SceneBoardState.CreateEmpty()
                    : JsonSerializer.Deserialize<SceneBoardState>(value, sceneBoardJsonOptions) ??
                      SceneBoardState.CreateEmpty());

            var sceneBoardStateComparer = new ValueComparer<SceneBoardState>(
                (left, right) => serializeSceneBoardState(left) == serializeSceneBoardState(right),
                value => serializeSceneBoardState(value).GetHashCode(),
                value => JsonSerializer.Deserialize<SceneBoardState>(serializeSceneBoardState(value),
                    sceneBoardJsonOptions) ?? SceneBoardState.CreateEmpty());

            modelBuilder.Entity<Defense>()
                .Property(d => d.FormulaTokens)
                .HasColumnType("jsonb")
                .HasConversion(formulaTokensConverter)
                .Metadata.SetValueComparer(formulaTokensComparer);

            modelBuilder.Entity<DefenseTemplate>()
                .Property(d => d.FormulaTokens)
                .HasColumnType("jsonb")
                .HasConversion(formulaTokensConverter)
                .Metadata.SetValueComparer(formulaTokensComparer);

            modelBuilder.Entity<VitalityTemplate>()
                .Property(v => v.FormulaTokens)
                .HasColumnType("jsonb")
                .HasConversion(formulaTokensConverter)
                .Metadata.SetValueComparer(formulaTokensComparer);

            modelBuilder.Entity<SceneBoard>(entity =>
            {
                entity.Property(board => board.Version)
                    .IsConcurrencyToken();
                entity.Property(board => board.State)
                    .HasColumnType("jsonb")
                    .HasConversion(sceneBoardStateConverter)
                    .Metadata.SetValueComparer(sceneBoardStateComparer);
                entity.HasOne(board => board.Scene)
                    .WithOne(scene => scene.Board)
                    .HasForeignKey<SceneBoard>(board => board.SceneId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(board => board.SceneId)
                    .IsUnique();
            });

            modelBuilder.Entity<SceneInitiativeEntry>(entity =>
            {
                entity.Property(entry => entry.DiceResults)
                    .IsRequired();
                entity.HasOne(entry => entry.Scene)
                    .WithMany(scene => scene.Initiative)
                    .HasForeignKey(entry => entry.SceneId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(entry => new { entry.SceneId, entry.CreatureId })
                    .IsUnique();
            });

            modelBuilder.Entity<AttributeTemplate>(e =>
            {
                // AttributeTemplate no longer owns skills or specific skills navigations
            });

            modelBuilder.Entity<Campaign>(e => { });
            modelBuilder.Entity<CampaignTemplate>(e =>
            {
                e.HasMany(c => c.CombatManeuvers)
                    .WithOne(p => p.CampaignTemplate)
                    .HasForeignKey(p => p.CampaignTemplateId)
                    .OnDelete(DeleteBehavior.Cascade);
                // CampaignTemplate now owns SkillTemplates collection
                e.HasMany<SkillTemplate>(p => p.Skills)
                    .WithOne(s => s.CampaignTemplate)
                    .HasForeignKey(s => s.CampaignTemplateId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasMany(c => c.CreatureConditions)
                    .WithOne(condition => condition.CampaignTemplate)
                    .HasForeignKey(condition => condition.CampaignTemplateId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<CreatureCondition>(e =>
            {
                e.Navigation(condition => condition.Bonuses).AutoInclude();
                e.HasMany(condition => condition.Bonuses)
                    .WithOne()
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Encounter>(e =>
            {
                e.HasMany<Creature>(p => p.Creatures)
                    .WithOne(c => c.Encounter)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<CreatureType>(e =>
            {
                e.Navigation(c => c.Bonuses).AutoInclude();
                e.HasMany(ct => ct.Bonuses)
                    .WithOne()
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasMany<Creature>(p => p.Creatures)
                    .WithOne(p => p.CreatureType)
                    .OnDelete(DeleteBehavior.SetNull);
            });
            modelBuilder.Entity<SkillTemplate>(skill =>
            {
                skill.Navigation(c => c.SpecificSkillTemplates).AutoInclude();
            });


            modelBuilder.Entity<ItemInstance>(e =>
            {
                e.HasDiscriminator<string>("ItemType")
                    .HasValue<ItemInstance>("Item");
                e.HasOne<Equipment>()
                    .WithOne(e => e.Neck)
                    .HasForeignKey<Equipment>(e => e.NeckId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne<PowerInstance>(p => p.PowerInstance)
                    .WithMany(p => p.ItemInstances)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<ItemTemplate>(e =>
            {
                e.HasDiscriminator<string>("ItemType")
                    .HasValue<ArmorTemplate>("Armor")
                    .HasValue<WeaponTemplate>("Weapon")
                    .HasValue<ConsumableTemplate>("Consumable")
                    .HasValue<ItemTemplate>("Item");
                e.HasOne<PowerTemplate>(p => p.Power)
                    .WithMany(p => p.ItemTemplates)
                    .OnDelete(DeleteBehavior.SetNull);
            });


            modelBuilder.Entity<Inventory>()
                .HasMany<ItemInstance>(e => e.Items)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Equipment>(equipment =>
            {
                equipment.HasOne<ItemInstance>(e => e.Arms)
                    .WithOne()
                    .HasForeignKey<Equipment>(e => e.ArmsId)
                    .OnDelete(DeleteBehavior.SetNull);

                equipment.HasOne<ItemInstance>(e => e.Chest)
                    .WithOne()
                    .HasForeignKey<Equipment>(e => e.ChestId)
                    .OnDelete(DeleteBehavior.SetNull);

                equipment.HasOne<ItemInstance>(e => e.Feet)
                    .WithOne()
                    .HasForeignKey<Equipment>(e => e.FeetId)
                    .OnDelete(DeleteBehavior.SetNull);

                equipment.HasOne<ItemInstance>(e => e.Hands)
                    .WithOne()
                    .HasForeignKey<Equipment>(e => e.HandsId)
                    .OnDelete(DeleteBehavior.SetNull);

                equipment.HasOne<ItemInstance>(e => e.Head)
                    .WithOne()
                    .HasForeignKey<Equipment>(e => e.HeadId)
                    .OnDelete(DeleteBehavior.SetNull);

                equipment.HasOne<ItemInstance>(e => e.LeftRing)
                    .WithOne()
                    .HasForeignKey<Equipment>(e => e.LeftRingId)
                    .OnDelete(DeleteBehavior.SetNull);

                equipment.HasOne<ItemInstance>(e => e.MainHand)
                    .WithOne()
                    .HasForeignKey<Equipment>(e => e.MainHandId)
                    .OnDelete(DeleteBehavior.SetNull);

                equipment.HasOne<ItemInstance>(e => e.Neck)
                    .WithOne()
                    .HasForeignKey<Equipment>(e => e.NeckId)
                    .OnDelete(DeleteBehavior.Cascade);

                equipment.HasOne<ItemInstance>(e => e.OffHand)
                    .WithOne()
                    .HasForeignKey<Equipment>(e => e.OffHandId)
                    .OnDelete(DeleteBehavior.SetNull);

                equipment.HasOne<ItemInstance>(e => e.RightRing)
                    .WithOne()
                    .HasForeignKey<Equipment>(e => e.RightRingId)
                    .OnDelete(DeleteBehavior.SetNull);

                equipment.HasOne<ItemInstance>(e => e.Waist)
                    .WithOne()
                    .HasForeignKey<Equipment>(e => e.WaistId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }

        private void ModelExpansion(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Expansion>(e =>
            {
                e.HasOne(x => x.CampaignTemplate)
                    .WithMany(t => t.Expansions)
                    .HasForeignKey(x => x.CampaignTemplateId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasMany(x => x.Campaigns)
                    .WithMany(c => c.Expansions)
                    .UsingEntity(j => j.ToTable("CampaignExpansions"));
            });
            // Cascade: content of a removed expansion must not turn into base content.
            modelBuilder.Entity<Archetype>()
                .HasOne(x => x.Expansion).WithMany()
                .HasForeignKey(x => x.ExpansionId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<CreatureType>()
                .HasOne(x => x.Expansion).WithMany()
                .HasForeignKey(x => x.ExpansionId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ArchertypePowerDescription>()
                .HasOne(x => x.Expansion).WithMany()
                .HasForeignKey(x => x.ExpansionId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Spell>()
                .HasOne(x => x.Expansion).WithMany()
                .HasForeignKey(x => x.ExpansionId).OnDelete(DeleteBehavior.Cascade);
        }

        private void ModelArchetype(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Archetype>(e =>
            {
                e.Navigation(c => c.Bonuses).AutoInclude();
                e.HasMany(a => a.Bonuses)
                    .WithOne()
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasMany<Creature>(p => p.Creatures)
                    .WithOne(p => p.Archetype)
                    .OnDelete(DeleteBehavior.SetNull);
                e.HasMany<Spell>(a => a.Spells)
                    .WithMany(s => s.Archetypes)
                    .UsingEntity(j => j.ToTable("ArchetypeSpells"));
                e.Property(p => p.Details)
                    .HasConversion(
                        v => Encoding.UTF8.GetBytes(v),
                        v => Encoding.UTF8.GetString(v))
                    .Metadata.SetMaxLength(null);
            });
            modelBuilder.Entity<ArchertypePowerDescription>(e =>
            {
                e.Property(p => p.Description)
                    .HasConversion(
                        v => Encoding.UTF8.GetBytes(v),
                        v => Encoding.UTF8.GetString(v))
                    .Metadata.SetMaxLength(null);
                e.Property(p => p.GameDescription)
                    .HasConversion(
                        v => Encoding.UTF8.GetBytes(v),
                        v => Encoding.UTF8.GetString(v))
                    .Metadata.SetMaxLength(null);
            });
        }

        private void ModelCreature(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Attribute>(e =>
            {
                e.HasMany<SpecificSkill>(p => p.SpecificSkills)
                    .WithOne(p => p.Attribute)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<Skill>(e =>
            {
                e.HasMany<SpecificSkill>(p => p.SpecificSkills)
                    .WithOne(p => p.Skill)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ModelSpells(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Spell>(e =>
            {
                e.HasMany(s => s.Circles)
                    .WithOne(c => c.Spell)
                    .HasForeignKey(c => c.SpellId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.Property(p => p.Description)
                    .HasConversion(
                        v => Encoding.UTF8.GetBytes(v),
                        v => Encoding.UTF8.GetString(v))
                    .Metadata.SetMaxLength(null);
            });

            modelBuilder.Entity<SpellCircle>(e =>
            {
                e.Property(p => p.InGameDescription)
                    .HasConversion(
                        v => Encoding.UTF8.GetBytes(v),
                        v => Encoding.UTF8.GetString(v))
                    .Metadata.SetMaxLength(null);
                e.Property(p => p.EffectDescription)
                    .HasConversion(
                        v => Encoding.UTF8.GetBytes(v),
                        v => Encoding.UTF8.GetString(v))
                    .Metadata.SetMaxLength(null);
                e.Property(p => p.CastingTime)
                    .HasConversion(
                        v => Encoding.UTF8.GetBytes(v),
                        v => Encoding.UTF8.GetString(v))
                    .Metadata.SetMaxLength(null);
                e.Property(p => p.Duration)
                    .HasConversion(
                        v => Encoding.UTF8.GetBytes(v),
                        v => Encoding.UTF8.GetString(v))
                    .Metadata.SetMaxLength(null);
                e.Property(p => p.AreaOfEffect)
                    .HasConversion(
                        v => Encoding.UTF8.GetBytes(v),
                        v => Encoding.UTF8.GetString(v))
                    .Metadata.SetMaxLength(null);
                e.Property(p => p.Requirements)
                    .HasConversion(
                        v => Encoding.UTF8.GetBytes(v),
                        v => Encoding.UTF8.GetString(v))
                    .Metadata.SetMaxLength(null);
            });
        }
    }
}
