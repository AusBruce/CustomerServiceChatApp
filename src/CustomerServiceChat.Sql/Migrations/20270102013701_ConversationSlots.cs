using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CustomerServiceChat.Sql.Migrations
{
    /// <inheritdoc />
    public partial class ConversationSlots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Conversation",
                schema: "support",
                columns: table => new
                {
                    CaseId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CreateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Category = table.Column<byte>(type: "tinyint", nullable: false),
                    OrderReference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    AgentId = table.Column<int>(type: "int", nullable: true),
                    Slot = table.Column<byte>(type: "tinyint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: false),
                    CurrentQueuedAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: false),
                    FirstAssignedAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: true),
                    FirstResponseAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: true),
                    ClosedAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: true),
                    CancelledAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: true),
                    EndedAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: true),
                    LastSequence = table.Column<long>(type: "bigint", nullable: false),
                    Revision = table.Column<long>(type: "bigint", nullable: false),
                    QueueEpoch = table.Column<long>(type: "bigint", nullable: false),
                    Version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    OrderReferencePrefix = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, computedColumnSql: "CONVERT(nvarchar(100), [OrderReference])", stored: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversation", x => x.CaseId);
                    table.CheckConstraint("CK_Case_Category", "[Category] BETWEEN 1 AND 6");
                    table.CheckConstraint("CK_Case_Counters", "[LastSequence] >= 0 AND [Revision] >= 0 AND [QueueEpoch] >= 1");
                    table.CheckConstraint("CK_Case_Owner", "([Status] = 2 AND [AgentId] IS NOT NULL AND [Slot] IS NOT NULL AND [Slot] BETWEEN 1 AND 3)\nOR ([Status] IN (1,3,4) AND [AgentId] IS NULL AND [Slot] IS NULL)");
                    table.CheckConstraint("CK_Case_Terminal", "([Status] IN (1,2) AND [ClosedAt] IS NULL AND [CancelledAt] IS NULL AND [EndedAt] IS NULL)\nOR ([Status] = 3 AND [ClosedAt] IS NOT NULL AND [CancelledAt] IS NULL\n    AND [EndedAt] IS NOT NULL AND [EndedAt] = [ClosedAt])\nOR ([Status] = 4 AND [CancelledAt] IS NOT NULL AND [ClosedAt] IS NULL\n    AND [EndedAt] IS NOT NULL AND [EndedAt] = [CancelledAt])");
                    table.ForeignKey(
                        name: "FK_Conversation_AgentState_AgentId",
                        column: x => x.AgentId,
                        principalSchema: "support",
                        principalTable: "AgentState",
                        principalColumn: "AgentId");
                    table.ForeignKey(
                        name: "FK_Conversation_ApplicationUser_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "support",
                        principalTable: "ApplicationUser",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "ConversationAssignment",
                schema: "support",
                columns: table => new
                {
                    AssignmentId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseId = table.Column<long>(type: "bigint", nullable: false),
                    AgentId = table.Column<int>(type: "int", nullable: false),
                    Slot = table.Column<byte>(type: "tinyint", nullable: false),
                    AcceptedAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: false),
                    FirstReplyAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: true),
                    EndedAt = table.Column<DateTime>(type: "datetime2(7)", precision: 7, nullable: true),
                    EndReason = table.Column<byte>(type: "tinyint", nullable: true),
                    Version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversationAssignment", x => x.AssignmentId);
                    table.UniqueConstraint("AK_ConversationAssignment_CaseId_AssignmentId", x => new { x.CaseId, x.AssignmentId });
                    table.CheckConstraint("CK_Assignment_End", "([EndedAt] IS NULL AND [EndReason] IS NULL)\nOR ([EndedAt] IS NOT NULL AND [EndReason] IS NOT NULL\n    AND [EndReason] IN (1,2,3) AND [EndedAt] >= [AcceptedAt])");
                    table.CheckConstraint("CK_Assignment_Slot", "[Slot] BETWEEN 1 AND 3");
                    table.ForeignKey(
                        name: "FK_ConversationAssignment_AgentState_AgentId",
                        column: x => x.AgentId,
                        principalSchema: "support",
                        principalTable: "AgentState",
                        principalColumn: "AgentId");
                    table.ForeignKey(
                        name: "FK_ConversationAssignment_Conversation_CaseId",
                        column: x => x.CaseId,
                        principalSchema: "support",
                        principalTable: "Conversation",
                        principalColumn: "CaseId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Conversation_AgentId_Slot",
                schema: "support",
                table: "Conversation",
                columns: new[] { "AgentId", "Slot" },
                unique: true,
                filter: "[AgentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Conversation_AgentId_Status_FirstAssignedAt_CaseId",
                schema: "support",
                table: "Conversation",
                columns: new[] { "AgentId", "Status", "FirstAssignedAt", "CaseId" });

            migrationBuilder.CreateIndex(
                name: "IX_Conversation_ClosedAt_CaseId",
                schema: "support",
                table: "Conversation",
                columns: new[] { "ClosedAt", "CaseId" });

            migrationBuilder.CreateIndex(
                name: "IX_Conversation_CreatedAt_CaseId",
                schema: "support",
                table: "Conversation",
                columns: new[] { "CreatedAt", "CaseId" })
                .Annotation("SqlServer:Include", new[] { "Status", "Category", "FirstAssignedAt", "FirstResponseAt", "EndedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Conversation_CurrentQueuedAt_CaseId",
                schema: "support",
                table: "Conversation",
                columns: new[] { "CurrentQueuedAt", "CaseId" },
                filter: "[Status] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Conversation_CustomerId",
                schema: "support",
                table: "Conversation",
                column: "CustomerId",
                unique: true,
                filter: "[EndedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Conversation_CustomerId_CreateId",
                schema: "support",
                table: "Conversation",
                columns: new[] { "CustomerId", "CreateId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Conversation_CustomerId_EndedAt_CaseId",
                schema: "support",
                table: "Conversation",
                columns: new[] { "CustomerId", "EndedAt", "CaseId" },
                descending: new[] { false, true, true });

            migrationBuilder.CreateIndex(
                name: "IX_Conversation_OrderReferencePrefix_CreatedAt_CaseId",
                schema: "support",
                table: "Conversation",
                columns: new[] { "OrderReferencePrefix", "CreatedAt", "CaseId" });

            migrationBuilder.CreateIndex(
                name: "IX_ConversationAssignment_AcceptedAt_AssignmentId",
                schema: "support",
                table: "ConversationAssignment",
                columns: new[] { "AcceptedAt", "AssignmentId" })
                .Annotation("SqlServer:Include", new[] { "AgentId", "FirstReplyAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ConversationAssignment_AgentId_CaseId",
                schema: "support",
                table: "ConversationAssignment",
                columns: new[] { "AgentId", "CaseId" });

            migrationBuilder.CreateIndex(
                name: "IX_ConversationAssignment_AgentId_EndReason_EndedAt_CaseId",
                schema: "support",
                table: "ConversationAssignment",
                columns: new[] { "AgentId", "EndReason", "EndedAt", "CaseId" },
                descending: new[] { false, false, true, true });

            migrationBuilder.CreateIndex(
                name: "IX_ConversationAssignment_CaseId",
                schema: "support",
                table: "ConversationAssignment",
                column: "CaseId",
                unique: true,
                filter: "[EndedAt] IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConversationAssignment",
                schema: "support");

            migrationBuilder.DropTable(
                name: "Conversation",
                schema: "support");
        }
    }
}
