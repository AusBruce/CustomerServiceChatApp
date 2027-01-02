using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomerServiceChat.Sql.Migrations
{
    /// <inheritdoc />
    public partial class IdentitySessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "support");

            migrationBuilder.CreateTable(
                name: "ApplicationUser",
                schema: "support",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    BusinessRole = table.Column<byte>(type: "tinyint", nullable: false),
                    AccountState = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationUser", x => x.UserId);
                    table.UniqueConstraint("AK_ApplicationUser_UserId_BusinessRole", x => new { x.UserId, x.BusinessRole });
                    table.CheckConstraint("CK_User_AccountState", "[AccountState] IN (1,2,3)");
                    table.CheckConstraint("CK_User_BusinessRole", "[BusinessRole] IN (1,2,3)");
                    table.CheckConstraint("CK_User_EmailIdentity", "LEN([Email]) > 0 AND LEN([NormalizedEmail]) > 0 AND\nDATALENGTH([Email]) = DATALENGTH([UserName]) AND\n[Email] COLLATE Latin1_General_100_BIN2 = [UserName] AND\nDATALENGTH([NormalizedEmail]) = DATALENGTH([NormalizedUserName]) AND\n[NormalizedEmail] COLLATE Latin1_General_100_BIN2 = [NormalizedUserName]");
                    table.CheckConstraint("CK_User_Names", "LEN([FirstName]) > 0 AND LEN([LastName]) > 0");
                });

            migrationBuilder.CreateTable(
                name: "AgentState",
                schema: "support",
                columns: table => new
                {
                    AgentId = table.Column<int>(type: "int", nullable: false),
                    BusinessRole = table.Column<byte>(type: "tinyint", nullable: false),
                    Preference = table.Column<byte>(type: "tinyint", nullable: false),
                    PresenceGeneration = table.Column<long>(type: "bigint", nullable: false),
                    LastObservedAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: true),
                    OfflineSince = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: true),
                    DueAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: true),
                    Version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgentState", x => x.AgentId);
                    table.CheckConstraint("CK_Agent_Generation", "[PresenceGeneration] >= 0");
                    table.CheckConstraint("CK_Agent_Preference", "[Preference] IN (1,2)");
                    table.CheckConstraint("CK_Agent_Role", "[BusinessRole] = 2");
                    table.ForeignKey(
                        name: "FK_AgentState_ApplicationUser_AgentId_BusinessRole",
                        columns: x => new { x.AgentId, x.BusinessRole },
                        principalSchema: "support",
                        principalTable: "ApplicationUser",
                        principalColumns: new[] { "UserId", "BusinessRole" });
                });

            migrationBuilder.CreateTable(
                name: "UserClaim",
                schema: "support",
                columns: table => new
                {
                    ClaimId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserClaim", x => x.ClaimId);
                    table.ForeignKey(
                        name: "FK_UserClaim_ApplicationUser_UserId",
                        column: x => x.UserId,
                        principalSchema: "support",
                        principalTable: "ApplicationUser",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "UserLogin",
                schema: "support",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLogin", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_UserLogin_ApplicationUser_UserId",
                        column: x => x.UserId,
                        principalSchema: "support",
                        principalTable: "ApplicationUser",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "UserSession",
                schema: "support",
                columns: table => new
                {
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    IssuedAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: false),
                    LastActivityAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: true),
                    Version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSession", x => x.SessionId);
                    table.CheckConstraint("CK_Session_Times", "[IssuedAt] <= [LastActivityAt] AND [LastActivityAt] < [ExpiresAt] AND ([RevokedAt] IS NULL OR [RevokedAt] >= [IssuedAt])");
                    table.ForeignKey(
                        name: "FK_UserSession_ApplicationUser_UserId",
                        column: x => x.UserId,
                        principalSchema: "support",
                        principalTable: "ApplicationUser",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "UserToken",
                schema: "support",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserToken", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_UserToken_ApplicationUser_UserId",
                        column: x => x.UserId,
                        principalSchema: "support",
                        principalTable: "ApplicationUser",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AgentState_AgentId_BusinessRole",
                schema: "support",
                table: "AgentState",
                columns: new[] { "AgentId", "BusinessRole" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AgentState_DueAt_AgentId",
                schema: "support",
                table: "AgentState",
                columns: new[] { "DueAt", "AgentId" },
                filter: "[DueAt] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "support",
                table: "ApplicationUser",
                column: "NormalizedEmail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationUser_BusinessRole_AccountState_LastName_FirstName_UserId",
                schema: "support",
                table: "ApplicationUser",
                columns: new[] { "BusinessRole", "AccountState", "LastName", "FirstName", "UserId" });

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "support",
                table: "ApplicationUser",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserClaim_UserId",
                schema: "support",
                table: "UserClaim",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLogin_UserId",
                schema: "support",
                table: "UserLogin",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSession_UserId_RevokedAt_ExpiresAt",
                schema: "support",
                table: "UserSession",
                columns: new[] { "UserId", "RevokedAt", "ExpiresAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AgentState",
                schema: "support");

            migrationBuilder.DropTable(
                name: "UserClaim",
                schema: "support");

            migrationBuilder.DropTable(
                name: "UserLogin",
                schema: "support");

            migrationBuilder.DropTable(
                name: "UserSession",
                schema: "support");

            migrationBuilder.DropTable(
                name: "UserToken",
                schema: "support");

            migrationBuilder.DropTable(
                name: "ApplicationUser",
                schema: "support");
        }
    }
}
