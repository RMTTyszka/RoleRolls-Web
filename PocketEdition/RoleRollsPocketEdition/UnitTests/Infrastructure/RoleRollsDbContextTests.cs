using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.Configuration;
using RoleRollsPocketEdition.Creatures.Entities;
using RoleRollsPocketEdition.Infrastructure;
using Xunit;

namespace RoleRollsPocketEdition.UnitTests.Infrastructure;

public class RoleRollsDbContextTests
{
    [Fact]
    public void ModelShouldIgnoreCalculatedVitalityStatuses()
    {
        using var context = CreateContext();

        var vitality = context.Model.FindEntityType(typeof(Vitality));

        vitality.Should().NotBeNull();
        vitality!.FindProperty(nameof(Vitality.CurrentStatus)).Should().BeNull();
        vitality.FindProperty(nameof(Vitality.CurrentStatusDescription)).Should().BeNull();
        vitality.FindProperty(nameof(Vitality.CurrentStatusConditionId)).Should().BeNull();
    }

    [Fact]
    public void ModelShouldPreservePersistedStringConfiguration()
    {
        using var context = CreateContext();

        var name = context.Model.FindEntityType(typeof(Vitality))!
            .FindProperty(nameof(Vitality.Name));

        name.Should().NotBeNull();
        name!.GetMaxLength().Should().Be(450);
        name.IsNullable.Should().BeTrue();
    }

    [Fact]
    public void ModelShouldMatchMigrationSnapshot()
    {
        using var context = CreateContext();
        var snapshot = context.GetService<IMigrationsAssembly>().ModelSnapshot;
        snapshot.Should().NotBeNull();

        var snapshotModel = context.GetService<IModelRuntimeInitializer>()
            .Initialize(snapshot!.Model, designTime: true);
        var currentModel = context.GetService<IDesignTimeModel>().Model;
        var differences = context.GetService<IMigrationsModelDiffer>().GetDifferences(
            snapshotModel.GetRelationalModel(), currentModel.GetRelationalModel());

        differences.Select(operation => operation switch
        {
            AlterColumnOperation column =>
                $"AlterColumn {column.Table}.{column.Name}: " +
                $"{column.OldColumn.ColumnType} (nullable={column.OldColumn.IsNullable}) -> " +
                $"{column.ColumnType} (nullable={column.IsNullable})",
            ColumnOperation column => $"{column.GetType().Name} {column.Table}.{column.Name}",
            TableOperation table => $"{table.GetType().Name} {table.Name}",
            _ => operation.GetType().Name
        }).Should().BeEmpty("the backend must not start with unrecorded schema changes");
    }

    private static RoleRollsDbContext CreateContext()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:RoleRolls"] =
                    "Host=localhost;Database=rolerolls_model_tests;Username=model_tests"
            })
            .Build();

        return new RoleRollsDbContext(
            new DbContextOptionsBuilder<RoleRollsDbContext>().Options,
            configuration);
    }
}
