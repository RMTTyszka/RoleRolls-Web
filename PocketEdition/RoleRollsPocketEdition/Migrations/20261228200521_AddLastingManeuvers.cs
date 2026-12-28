using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoleRollsPocketEdition.Migrations
{
    /// <inheritdoc />
    public partial class AddLastingManeuvers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LastingManeuverAllyId",
                table: "SceneCreatures",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastingManeuverId",
                table: "SceneCreatures",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresRangedWeapon",
                table: "PowerTemplates",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastingManeuverAllyId",
                table: "SceneCreatures");

            migrationBuilder.DropColumn(
                name: "LastingManeuverId",
                table: "SceneCreatures");

            migrationBuilder.DropColumn(
                name: "RequiresRangedWeapon",
                table: "PowerTemplates");
        }
    }
}
