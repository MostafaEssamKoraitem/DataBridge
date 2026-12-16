using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataBridge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DBE01B_ConnectionProfiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "control");

            migrationBuilder.CreateTable(
                name: "Connections",
                schema: "control",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkspaceId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    NormalizedName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false, collation: "Latin1_General_100_BIN2"),
                    OwnerIssuer = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    OwnerSubject = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Host = table.Column<string>(type: "nvarchar(253)", maxLength: 253, nullable: false),
                    Port = table.Column<int>(type: "int", nullable: false),
                    Database = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Authentication = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    SecretRef = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Connections", x => x.Id);
                    table.CheckConstraint("CK_Connections_Authentication", "[Authentication] IN ('SqlPassword','Windows','Entra')");
                    table.CheckConstraint("CK_Connections_Port", "[Port] BETWEEN 1 AND 65535");
                    table.CheckConstraint("CK_Connections_Provider", "[Provider] IN ('SqlServer','AzureSql')");
                    table.CheckConstraint("CK_Connections_SecretRef", "[Authentication] <> 'SqlPassword' OR ([SecretRef] IS NOT NULL AND LEN([SecretRef]) > 0)");
                    table.CheckConstraint("CK_Connections_Workspace", "[WorkspaceId] > 0");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Connections_WorkspaceId_NormalizedName",
                schema: "control",
                table: "Connections",
                columns: new[] { "WorkspaceId", "NormalizedName" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Connections",
                schema: "control");
        }
    }
}
