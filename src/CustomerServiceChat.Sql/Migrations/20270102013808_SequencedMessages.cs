using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomerServiceChat.Sql.Migrations
{
    /// <inheritdoc />
    public partial class SequencedMessages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Message",
                schema: "support",
                columns: table => new
                {
                    MessageId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseId = table.Column<long>(type: "bigint", nullable: false),
                    SenderId = table.Column<int>(type: "int", nullable: true),
                    AssignmentId = table.Column<long>(type: "bigint", nullable: true),
                    Sequence = table.Column<long>(type: "bigint", nullable: false),
                    ClientMessageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Kind = table.Column<byte>(type: "tinyint", nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SentAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Message", x => x.MessageId);
                    table.CheckConstraint("CK_Message_Sequence", "[Sequence] > 0");
                    table.CheckConstraint("CK_Message_Shape", "([Kind] = 1 AND [SenderId] IS NOT NULL AND [ClientMessageId] IS NOT NULL AND [Body] IS NOT NULL\n    AND DATALENGTH(TRIM(\n        NCHAR(9)+NCHAR(10)+NCHAR(11)+NCHAR(12)+NCHAR(13)+NCHAR(32)+NCHAR(133)+NCHAR(160)+\n        NCHAR(5760)+NCHAR(8192)+NCHAR(8193)+NCHAR(8194)+NCHAR(8195)+NCHAR(8196)+NCHAR(8197)+\n        NCHAR(8198)+NCHAR(8199)+NCHAR(8200)+NCHAR(8201)+NCHAR(8202)+NCHAR(8232)+NCHAR(8233)+\n        NCHAR(8239)+NCHAR(8287)+NCHAR(12288) FROM [Body] COLLATE Latin1_General_100_BIN2)) > 0)\nOR ([SenderId] IS NULL AND [ClientMessageId] IS NULL AND [Body] IS NULL AND\n    (([Kind] IN (2,4,5) AND [AssignmentId] IS NOT NULL) OR\n     ([Kind] = 3 AND [AssignmentId] IS NULL)))");
                    table.ForeignKey(
                        name: "FK_Message_ApplicationUser_SenderId",
                        column: x => x.SenderId,
                        principalSchema: "support",
                        principalTable: "ApplicationUser",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_Message_ConversationAssignment_CaseId_AssignmentId",
                        columns: x => new { x.CaseId, x.AssignmentId },
                        principalSchema: "support",
                        principalTable: "ConversationAssignment",
                        principalColumns: new[] { "CaseId", "AssignmentId" });
                    table.ForeignKey(
                        name: "FK_Message_Conversation_CaseId",
                        column: x => x.CaseId,
                        principalSchema: "support",
                        principalTable: "Conversation",
                        principalColumn: "CaseId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Message_AssignmentId_SenderId",
                schema: "support",
                table: "Message",
                columns: new[] { "AssignmentId", "SenderId" });

            migrationBuilder.CreateIndex(
                name: "IX_Message_CaseId_AssignmentId",
                schema: "support",
                table: "Message",
                columns: new[] { "CaseId", "AssignmentId" });

            migrationBuilder.CreateIndex(
                name: "IX_Message_CaseId_SenderId_ClientMessageId",
                schema: "support",
                table: "Message",
                columns: new[] { "CaseId", "SenderId", "ClientMessageId" },
                unique: true,
                filter: "[ClientMessageId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Message_CaseId_Sequence",
                schema: "support",
                table: "Message",
                columns: new[] { "CaseId", "Sequence" },
                unique: true)
                .Annotation("SqlServer:Include", new[] { "Kind", "SenderId", "AssignmentId" });

            migrationBuilder.CreateIndex(
                name: "IX_Message_SenderId",
                schema: "support",
                table: "Message",
                column: "SenderId");

            // Direct DML and ExecuteUpdate/Delete must obey the same append-only boundary.
            migrationBuilder.Sql("""
                EXEC(N'CREATE TRIGGER [support].[TR_Message_AppendOnly] ON [support].[Message]
                INSTEAD OF UPDATE, DELETE
                AS
                BEGIN
                    SET NOCOUNT ON;
                    THROW 51026, ''Messages are append only.'', 1;
                END');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Message",
                schema: "support");
        }
    }
}
