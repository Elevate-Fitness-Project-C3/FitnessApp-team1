using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingService.Migrations;

public partial class EnforceExerciseCatalogFields : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Fail before schema changes if existing records need manual remediation.
        migrationBuilder.Sql("""
            IF EXISTS (SELECT 1 FROM [Exercises] WHERE
                DATALENGTH([Name]) > 300 OR DATALENGTH([Description]) > 4000)
                THROW 51010, 'Exercise names or descriptions exceed the new limits. Correct existing records before migrating.', 1;
            IF EXISTS (SELECT 1 FROM [Exercises] WHERE [IsDeleted] = 0 AND
                (LEN(LTRIM(RTRIM([Name]))) = 0 OR LEN(LTRIM(RTRIM([Description]))) = 0))
                THROW 51011, 'Exercise catalog contains empty required fields. Correct existing records before migrating.', 1;
            IF EXISTS (
                SELECT LTRIM(RTRIM([Name])) COLLATE Latin1_General_100_CI_AS
                FROM [Exercises] WHERE [IsDeleted] = 0
                GROUP BY LTRIM(RTRIM([Name])) COLLATE Latin1_General_100_CI_AS
                HAVING COUNT(*) > 1)
                THROW 51012, 'Duplicate exercise names must be resolved before applying the unique index.', 1;
            UPDATE [Exercises] SET [Name] = LTRIM(RTRIM([Name]))
            WHERE [IsDeleted] = 0 AND DATALENGTH([Name]) <> DATALENGTH(LTRIM(RTRIM([Name])));
            """);

        migrationBuilder.AlterColumn<string>(
            name: "Name", table: "Exercises", type: "nvarchar(150)", maxLength: 150,
            nullable: false, collation: "Latin1_General_100_CI_AS",
            oldClrType: typeof(string), oldType: "nvarchar(max)");
        migrationBuilder.AlterColumn<string>(
            name: "Description", table: "Exercises", type: "nvarchar(2000)", maxLength: 2000,
            nullable: false, oldClrType: typeof(string), oldType: "nvarchar(max)");
        migrationBuilder.CreateIndex(name: "UX_Exercises_Name_NotDeleted", table: "Exercises",
            column: "Name", unique: true, filter: "[IsDeleted] = 0");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "UX_Exercises_Name_NotDeleted", table: "Exercises");
        migrationBuilder.AlterColumn<string>(
            name: "Name", table: "Exercises", type: "nvarchar(max)", nullable: false,
            oldClrType: typeof(string), oldType: "nvarchar(150)", oldMaxLength: 150,
            oldCollation: "Latin1_General_100_CI_AS");
        migrationBuilder.AlterColumn<string>(
            name: "Description", table: "Exercises", type: "nvarchar(max)", nullable: false,
            oldClrType: typeof(string), oldType: "nvarchar(2000)", oldMaxLength: 2000);
    }
}
