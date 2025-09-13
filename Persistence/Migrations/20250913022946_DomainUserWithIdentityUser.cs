using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DomainUserWithIdentityUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_audit_logs_users_ActorId",
                table: "audit_logs");

            migrationBuilder.DropForeignKey(
                name: "FK_bids_users_UserId",
                table: "bids");

            migrationBuilder.DropForeignKey(
                name: "FK_disputes_users_OpenedById",
                table: "disputes");

            migrationBuilder.DropForeignKey(
                name: "FK_favorites_users_UserId",
                table: "favorites");

            migrationBuilder.DropForeignKey(
                name: "FK_listings_users_OwnerId",
                table: "listings");

            migrationBuilder.DropForeignKey(
                name: "FK_members_users_UserId",
                table: "members");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_users_BuyerId",
                table: "orders");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_users_SellerId",
                table: "orders");

            migrationBuilder.DropForeignKey(
                name: "FK_reviews_users_RateeId",
                table: "reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_reviews_users_RaterId",
                table: "reviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK_users",
                table: "users");

            migrationBuilder.RenameTable(
                name: "users",
                newName: "domain_users");

            migrationBuilder.RenameIndex(
                name: "IX_users_Status",
                table: "domain_users",
                newName: "IX_domain_users_Status");

            migrationBuilder.RenameIndex(
                name: "IX_users_Email",
                table: "domain_users",
                newName: "IX_domain_users_Email");

            migrationBuilder.AddColumn<Guid>(
                name: "IdentityUserId",
                table: "domain_users",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_domain_users",
                table: "domain_users",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "IdentityUser<Guid>",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_IdentityUser<Guid>", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_domain_users_IdentityUserId",
                table: "domain_users",
                column: "IdentityUserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_audit_logs_domain_users_ActorId",
                table: "audit_logs",
                column: "ActorId",
                principalTable: "domain_users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_bids_domain_users_UserId",
                table: "bids",
                column: "UserId",
                principalTable: "domain_users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_disputes_domain_users_OpenedById",
                table: "disputes",
                column: "OpenedById",
                principalTable: "domain_users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_domain_users_IdentityUser<Guid>_IdentityUserId",
                table: "domain_users",
                column: "IdentityUserId",
                principalTable: "IdentityUser<Guid>",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_favorites_domain_users_UserId",
                table: "favorites",
                column: "UserId",
                principalTable: "domain_users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_listings_domain_users_OwnerId",
                table: "listings",
                column: "OwnerId",
                principalTable: "domain_users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_members_domain_users_UserId",
                table: "members",
                column: "UserId",
                principalTable: "domain_users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_domain_users_BuyerId",
                table: "orders",
                column: "BuyerId",
                principalTable: "domain_users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_domain_users_SellerId",
                table: "orders",
                column: "SellerId",
                principalTable: "domain_users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_reviews_domain_users_RateeId",
                table: "reviews",
                column: "RateeId",
                principalTable: "domain_users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_reviews_domain_users_RaterId",
                table: "reviews",
                column: "RaterId",
                principalTable: "domain_users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_audit_logs_domain_users_ActorId",
                table: "audit_logs");

            migrationBuilder.DropForeignKey(
                name: "FK_bids_domain_users_UserId",
                table: "bids");

            migrationBuilder.DropForeignKey(
                name: "FK_disputes_domain_users_OpenedById",
                table: "disputes");

            migrationBuilder.DropForeignKey(
                name: "FK_domain_users_IdentityUser<Guid>_IdentityUserId",
                table: "domain_users");

            migrationBuilder.DropForeignKey(
                name: "FK_favorites_domain_users_UserId",
                table: "favorites");

            migrationBuilder.DropForeignKey(
                name: "FK_listings_domain_users_OwnerId",
                table: "listings");

            migrationBuilder.DropForeignKey(
                name: "FK_members_domain_users_UserId",
                table: "members");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_domain_users_BuyerId",
                table: "orders");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_domain_users_SellerId",
                table: "orders");

            migrationBuilder.DropForeignKey(
                name: "FK_reviews_domain_users_RateeId",
                table: "reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_reviews_domain_users_RaterId",
                table: "reviews");

            migrationBuilder.DropTable(
                name: "IdentityUser<Guid>");

            migrationBuilder.DropPrimaryKey(
                name: "PK_domain_users",
                table: "domain_users");

            migrationBuilder.DropIndex(
                name: "IX_domain_users_IdentityUserId",
                table: "domain_users");

            migrationBuilder.DropColumn(
                name: "IdentityUserId",
                table: "domain_users");

            migrationBuilder.RenameTable(
                name: "domain_users",
                newName: "users");

            migrationBuilder.RenameIndex(
                name: "IX_domain_users_Status",
                table: "users",
                newName: "IX_users_Status");

            migrationBuilder.RenameIndex(
                name: "IX_domain_users_Email",
                table: "users",
                newName: "IX_users_Email");

            migrationBuilder.AddPrimaryKey(
                name: "PK_users",
                table: "users",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_audit_logs_users_ActorId",
                table: "audit_logs",
                column: "ActorId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_bids_users_UserId",
                table: "bids",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_disputes_users_OpenedById",
                table: "disputes",
                column: "OpenedById",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_favorites_users_UserId",
                table: "favorites",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_listings_users_OwnerId",
                table: "listings",
                column: "OwnerId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_members_users_UserId",
                table: "members",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_users_BuyerId",
                table: "orders",
                column: "BuyerId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_users_SellerId",
                table: "orders",
                column: "SellerId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_reviews_users_RateeId",
                table: "reviews",
                column: "RateeId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_reviews_users_RaterId",
                table: "reviews",
                column: "RaterId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
