using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhillyPropertyManager.API.Migrations
{
    public partial class AddPermitStatusSummaryProc : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_PermitStatusSummary
                AS
                BEGIN
                    SELECT
                        Status,
                        COUNT(*) AS PermitCount,
                        AVG(EstimatedCost) AS AverageEstimatedCost
                    FROM Permits
                    WHERE YEAR(SubmittedDate) = YEAR(GETUTCDATE())
                    GROUP BY Status
                    ORDER BY PermitCount DESC
                END
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_PermitStatusSummary");
        }
    }
}
