using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoleRollsPocketEdition.Migrations
{
    /// <inheritdoc />
    public partial class RemoveWeaponDamageProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MeleeHeavyWeaponDamageProperty_Id",
                table: "ItemConfigurations");

            migrationBuilder.DropColumn(
                name: "MeleeHeavyWeaponDamageProperty_Type",
                table: "ItemConfigurations");

            migrationBuilder.DropColumn(
                name: "MeleeLightWeaponDamageProperty_Id",
                table: "ItemConfigurations");

            migrationBuilder.DropColumn(
                name: "MeleeLightWeaponDamageProperty_Type",
                table: "ItemConfigurations");

            migrationBuilder.DropColumn(
                name: "MeleeMediumWeaponDamageProperty_Id",
                table: "ItemConfigurations");

            migrationBuilder.DropColumn(
                name: "MeleeMediumWeaponDamageProperty_Type",
                table: "ItemConfigurations");

            migrationBuilder.DropColumn(
                name: "RangedHeavyWeaponDamageProperty_Id",
                table: "ItemConfigurations");

            migrationBuilder.DropColumn(
                name: "RangedHeavyWeaponDamageProperty_Type",
                table: "ItemConfigurations");

            migrationBuilder.DropColumn(
                name: "RangedLightWeaponDamageProperty_Id",
                table: "ItemConfigurations");

            migrationBuilder.DropColumn(
                name: "RangedLightWeaponDamageProperty_Type",
                table: "ItemConfigurations");

            migrationBuilder.DropColumn(
                name: "RangedMediumWeaponDamageProperty_Id",
                table: "ItemConfigurations");

            migrationBuilder.DropColumn(
                name: "RangedMediumWeaponDamageProperty_Type",
                table: "ItemConfigurations");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "MeleeHeavyWeaponDamageProperty_Id",
                table: "ItemConfigurations",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MeleeHeavyWeaponDamageProperty_Type",
                table: "ItemConfigurations",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MeleeLightWeaponDamageProperty_Id",
                table: "ItemConfigurations",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MeleeLightWeaponDamageProperty_Type",
                table: "ItemConfigurations",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MeleeMediumWeaponDamageProperty_Id",
                table: "ItemConfigurations",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MeleeMediumWeaponDamageProperty_Type",
                table: "ItemConfigurations",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RangedHeavyWeaponDamageProperty_Id",
                table: "ItemConfigurations",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RangedHeavyWeaponDamageProperty_Type",
                table: "ItemConfigurations",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RangedLightWeaponDamageProperty_Id",
                table: "ItemConfigurations",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RangedLightWeaponDamageProperty_Type",
                table: "ItemConfigurations",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RangedMediumWeaponDamageProperty_Id",
                table: "ItemConfigurations",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RangedMediumWeaponDamageProperty_Type",
                table: "ItemConfigurations",
                type: "integer",
                nullable: true);
        }
    }
}
