using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class Payment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderDets_Orders_OrderId",
                table: "OrderDets");

            migrationBuilder.DropIndex(
                name: "IX_OrderDets_OrderId",
                table: "OrderDets");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "OrderDets");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDets_BookId",
                table: "OrderDets",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDets_OderId",
                table: "OrderDets",
                column: "OderId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDets_Books_BookId",
                table: "OrderDets",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "BookId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDets_Orders_OderId",
                table: "OrderDets",
                column: "OderId",
                principalTable: "Orders",
                principalColumn: "OrderId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderDets_Books_BookId",
                table: "OrderDets");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderDets_Orders_OderId",
                table: "OrderDets");

            migrationBuilder.DropIndex(
                name: "IX_OrderDets_BookId",
                table: "OrderDets");

            migrationBuilder.DropIndex(
                name: "IX_OrderDets_OderId",
                table: "OrderDets");

            migrationBuilder.AddColumn<long>(
                name: "OrderId",
                table: "OrderDets",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDets_OrderId",
                table: "OrderDets",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDets_Orders_OrderId",
                table: "OrderDets",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "OrderId");
        }
    }
}
