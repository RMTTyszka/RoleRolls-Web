using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoleRollsPocketEdition.Migrations
{
    /// <inheritdoc />
    public partial class AddExpansions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ExpansionId",
                table: "Spells",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExpansionId",
                table: "CreatureTypes",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExpansionId",
                table: "Archetypes",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExpansionId",
                table: "ArchertypePowerDescriptions",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Expansions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CampaignTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    Description = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expansions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Expansions_CampaignTemplates_CampaignTemplateId",
                        column: x => x.CampaignTemplateId,
                        principalTable: "CampaignTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CampaignExpansions",
                columns: table => new
                {
                    CampaignsId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExpansionsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CampaignExpansions", x => new { x.CampaignsId, x.ExpansionsId });
                    table.ForeignKey(
                        name: "FK_CampaignExpansions_Campaigns_CampaignsId",
                        column: x => x.CampaignsId,
                        principalTable: "Campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CampaignExpansions_Expansions_ExpansionsId",
                        column: x => x.ExpansionsId,
                        principalTable: "Expansions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Spells_ExpansionId",
                table: "Spells",
                column: "ExpansionId");

            migrationBuilder.CreateIndex(
                name: "IX_CreatureTypes_ExpansionId",
                table: "CreatureTypes",
                column: "ExpansionId");

            migrationBuilder.CreateIndex(
                name: "IX_Archetypes_ExpansionId",
                table: "Archetypes",
                column: "ExpansionId");

            migrationBuilder.CreateIndex(
                name: "IX_ArchertypePowerDescriptions_ExpansionId",
                table: "ArchertypePowerDescriptions",
                column: "ExpansionId");

            migrationBuilder.CreateIndex(
                name: "IX_CampaignExpansions_ExpansionsId",
                table: "CampaignExpansions",
                column: "ExpansionsId");

            migrationBuilder.CreateIndex(
                name: "IX_Expansions_CampaignTemplateId",
                table: "Expansions",
                column: "CampaignTemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_ArchertypePowerDescriptions_Expansions_ExpansionId",
                table: "ArchertypePowerDescriptions",
                column: "ExpansionId",
                principalTable: "Expansions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Archetypes_Expansions_ExpansionId",
                table: "Archetypes",
                column: "ExpansionId",
                principalTable: "Expansions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CreatureTypes_Expansions_ExpansionId",
                table: "CreatureTypes",
                column: "ExpansionId",
                principalTable: "Expansions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Spells_Expansions_ExpansionId",
                table: "Spells",
                column: "ExpansionId",
                principalTable: "Expansions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArchertypePowerDescriptions_Expansions_ExpansionId",
                table: "ArchertypePowerDescriptions");

            migrationBuilder.DropForeignKey(
                name: "FK_Archetypes_Expansions_ExpansionId",
                table: "Archetypes");

            migrationBuilder.DropForeignKey(
                name: "FK_CreatureTypes_Expansions_ExpansionId",
                table: "CreatureTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_Spells_Expansions_ExpansionId",
                table: "Spells");

            migrationBuilder.DropTable(
                name: "CampaignExpansions");

            migrationBuilder.DropTable(
                name: "Expansions");

            migrationBuilder.DropIndex(
                name: "IX_Spells_ExpansionId",
                table: "Spells");

            migrationBuilder.DropIndex(
                name: "IX_CreatureTypes_ExpansionId",
                table: "CreatureTypes");

            migrationBuilder.DropIndex(
                name: "IX_Archetypes_ExpansionId",
                table: "Archetypes");

            migrationBuilder.DropIndex(
                name: "IX_ArchertypePowerDescriptions_ExpansionId",
                table: "ArchertypePowerDescriptions");

            migrationBuilder.DropColumn(
                name: "ExpansionId",
                table: "Spells");

            migrationBuilder.DropColumn(
                name: "ExpansionId",
                table: "CreatureTypes");

            migrationBuilder.DropColumn(
                name: "ExpansionId",
                table: "Archetypes");

            migrationBuilder.DropColumn(
                name: "ExpansionId",
                table: "ArchertypePowerDescriptions");
        }
    }
}
