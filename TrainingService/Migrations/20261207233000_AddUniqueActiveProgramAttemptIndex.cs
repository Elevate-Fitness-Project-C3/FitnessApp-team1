using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingService.Migrations;

public partial class AddUniqueActiveProgramAttemptIndex : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Fail explicitly without changing historical attempts if existing data violates the invariant.
        migrationBuilder.Sql("""
            IF EXISTS (
                SELECT [UserId]
                FROM [UserTrainingPrograms]
                WHERE [Status] = 0 AND [IsDeleted] = 0
                GROUP BY [UserId]
                HAVING COUNT(*) > 1)
                THROW 51013, 'Multiple active program attempts exist for a user. Resolve these records before applying the unique index.', 1;
            """);

        migrationBuilder.CreateIndex(
            name: "UX_UserTrainingPrograms_UserId_Active",
            table: "UserTrainingPrograms",
            column: "UserId",
            unique: true,
            filter: "[Status] = 0 AND [IsDeleted] = 0");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "UX_UserTrainingPrograms_UserId_Active",
            table: "UserTrainingPrograms");
    }
}
