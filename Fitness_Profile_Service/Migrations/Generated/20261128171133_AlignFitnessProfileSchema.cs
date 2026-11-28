using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessProfileService.Migrations.Generated
{
    /// <inheritdoc />
    public partial class AlignFitnessProfileSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [FitnessProfiles] WHERE [PhysicalActivityLevel] IS NULL)
                    THROW 51000, 'FitnessProfiles contains NULL PhysicalActivityLevel values; clean them before applying this migration.', 1;

                IF EXISTS (SELECT 1 FROM [FitnessProfiles] WHERE LEN([TrainingExperienceLevel]) > 20 OR LEN([PhysicalActivityLevel]) > 20)
                    THROW 51000, 'FitnessProfiles contains preference values longer than 20 characters; clean them before applying this migration.', 1;
                """);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "FitnessProfiles",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<DateTime?>(
                name: "DeletedAt",
                table: "FitnessProfiles",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "FitnessProfiles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime?>(
                name: "UpdatedAt",
                table: "FitnessProfiles",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TrainingExperienceLevel",
                table: "FitnessProfiles",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PhysicalActivityLevel",
                table: "FitnessProfiles",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_FitnessProfiles_AvailableDaysPerWeek",
                table: "FitnessProfiles",
                sql: "AvailableDaysPerWeek BETWEEN 1 AND 7");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_FitnessProfiles_AvailableDaysPerWeek",
                table: "FitnessProfiles");

            migrationBuilder.AlterColumn<string>(
                name: "TrainingExperienceLevel",
                table: "FitnessProfiles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "PhysicalActivityLevel",
                table: "FitnessProfiles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "FitnessProfiles");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "FitnessProfiles");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "FitnessProfiles");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "FitnessProfiles");
        }
    }
}
