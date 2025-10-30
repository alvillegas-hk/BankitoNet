using System;
using BancoFamiliar.Commons.Enums;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BancoFamiliar.Commons.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:contribution_type_enum", "initial,manual,monthly")
                .Annotation("Npgsql:Enum:contribution_type_enum.contribution_type", "initial,monthly,manual")
                .Annotation("Npgsql:Enum:loan_payment_status_enum", "overdue,paid,pending")
                .Annotation("Npgsql:Enum:loan_payment_status_enum.loan_payment_status", "pending,paid,overdue")
                .Annotation("Npgsql:Enum:loan_request_status_enum", "approved,cancelled,pending,rejected")
                .Annotation("Npgsql:Enum:loan_request_status_enum.loan_request_status", "pending,approved,rejected,cancelled")
                .Annotation("Npgsql:Enum:n_installments_enum", "_1,_2,_3,_6")
                .Annotation("Npgsql:Enum:n_installments_enum.n_installments", "_1,_2,_3,_6")
                .Annotation("Npgsql:Enum:notification_status_enum", "failed,pending,sent")
                .Annotation("Npgsql:Enum:notification_status_enum.notification_status", "sent,failed,pending")
                .Annotation("Npgsql:Enum:payment_method_enum", "cash,transfer")
                .Annotation("Npgsql:Enum:payment_method_enum.payment_method", "cash,transfer")
                .Annotation("Npgsql:Enum:role_enum", "admin,user")
                .Annotation("Npgsql:Enum:role_enum.role", "admin,user");

            migrationBuilder.CreateTable(
                name: "family_group",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    max_members = table.Column<int>(type: "integer", nullable: false),
                    initial_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    monthly_contribution = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_family_group", x => x.id);
                    table.CheckConstraint("ck_family_group_max_members", "max_members > 0");
                });

            migrationBuilder.CreateTable(
                name: "investment",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    family_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    start_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    end_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    gain_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_investment", x => x.id);
                    table.ForeignKey(
                        name: "fk_investment_family_group_family_id",
                        column: x => x.family_id,
                        principalTable: "family_group",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    family_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    refresh_token = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    refresh_token_expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    role = table.Column<Role>(type: "role_enum", nullable: false),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    joined_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_login_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user", x => x.id);
                    table.CheckConstraint("ck_user_priority_nonneg", "priority >= 0");
                    table.ForeignKey(
                        name: "fk_user_family_group_family_id",
                        column: x => x.family_id,
                        principalTable: "family_group",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "yearly_distribution",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    family_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    total_interest = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    distributed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_yearly_distribution", x => x.id);
                    table.CheckConstraint("ck_yearly_distribution_year_range", "year BETWEEN 2000 AND 9999");
                    table.ForeignKey(
                        name: "fk_yearly_distribution_family_group_family_id",
                        column: x => x.family_id,
                        principalTable: "family_group",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "contribution",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    user_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    family_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    type = table.Column<ContributionType>(type: "contribution_type_enum", nullable: false),
                    period = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contribution", x => x.id);
                    table.CheckConstraint("contribution_period_chk", "period IS NULL OR period ~ '^[0-9]{4}-[0-1][0-9]$'");
                    table.ForeignKey(
                        name: "fk_contribution_family_group_family_id",
                        column: x => x.family_id,
                        principalTable: "family_group",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_contribution_user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "loan_request",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    user_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    family_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    principal = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    n_installments = table.Column<NInstallments>(type: "n_installments_enum", nullable: false),
                    interest_rate = table.Column<decimal>(type: "numeric(9,4)", nullable: false),
                    interest_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    total_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    installment_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    status = table.Column<LoanRequestStatus>(type: "loan_request_status_enum", nullable: false),
                    requested_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    approved_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    priority_reduction = table.Column<int>(type: "integer", nullable: true),
                    payment_method = table.Column<PaymentMethod>(type: "payment_method_enum", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_loan_request", x => x.id);
                    table.CheckConstraint("loan_amounts_consistency_chk", "total_amount >= principal");
                    table.ForeignKey(
                        name: "fk_loan_request_family_group_family_id",
                        column: x => x.family_id,
                        principalTable: "family_group",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_loan_request_user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "notification_log",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    user_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    body = table.Column<string>(type: "text", nullable: false),
                    sent_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<NotificationStatus>(type: "notification_status_enum", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notification_log", x => x.id);
                    table.ForeignKey(
                        name: "fk_notification_log_user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "person",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    user_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    full_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    birth_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    dni = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    relationship = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    personal_email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: true),
                    bank_account = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    alias = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_person", x => x.id);
                    table.ForeignKey(
                        name: "fk_person_user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "loan_payment",
                columns: table => new
                {
                    id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    loan_id = table.Column<string>(type: "character varying(26)", maxLength: 26, nullable: false),
                    period = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    due_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    amount_due = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    amount_paid = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    paid_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<LoanPaymentStatus>(type: "loan_payment_status_enum", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_loan_payment", x => x.id);
                    table.CheckConstraint("loan_payment_period_chk", "period ~ '^[0-9]{4}-[0-1][0-9]$'");
                    table.ForeignKey(
                        name: "fk_loan_payment_loan_request_loan_id",
                        column: x => x.loan_id,
                        principalTable: "loan_request",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_contribution_family",
                table: "contribution",
                column: "family_id");

            migrationBuilder.CreateIndex(
                name: "idx_contribution_period",
                table: "contribution",
                column: "period");

            migrationBuilder.CreateIndex(
                name: "idx_contribution_user",
                table: "contribution",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "uq_contribution_user_monthly_period",
                table: "contribution",
                columns: new[] { "user_id", "type", "period" },
                unique: true,
                filter: "period IS NOT NULL AND type = 'monthly'");

            migrationBuilder.CreateIndex(
                name: "idx_investment_family",
                table: "investment",
                column: "family_id");

            migrationBuilder.CreateIndex(
                name: "uq_loan_payment_loan_period",
                table: "loan_payment",
                columns: new[] { "loan_id", "period" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_loan_request_family",
                table: "loan_request",
                column: "family_id");

            migrationBuilder.CreateIndex(
                name: "idx_loan_request_status",
                table: "loan_request",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "idx_loan_request_user",
                table: "loan_request",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "idx_notification_status",
                table: "notification_log",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "idx_notification_user",
                table: "notification_log",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "idx_person_email",
                table: "person",
                column: "personal_email");

            migrationBuilder.CreateIndex(
                name: "ix_person_user_id",
                table: "person",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_user_family_id",
                table: "user",
                column: "family_id");

            migrationBuilder.CreateIndex(
                name: "idx_user_is_active",
                table: "user",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "idx_user_refresh_token",
                table: "user",
                column: "refresh_token",
                filter: "refresh_token IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "idx_user_role",
                table: "user",
                column: "role");

            migrationBuilder.CreateIndex(
                name: "uq_user_email",
                table: "user",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_yearly_distribution_family_year",
                table: "yearly_distribution",
                columns: new[] { "family_id", "year" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "contribution");

            migrationBuilder.DropTable(
                name: "investment");

            migrationBuilder.DropTable(
                name: "loan_payment");

            migrationBuilder.DropTable(
                name: "notification_log");

            migrationBuilder.DropTable(
                name: "person");

            migrationBuilder.DropTable(
                name: "yearly_distribution");

            migrationBuilder.DropTable(
                name: "loan_request");

            migrationBuilder.DropTable(
                name: "user");

            migrationBuilder.DropTable(
                name: "family_group");
        }
    }
}
