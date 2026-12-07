using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dotnetpos.Migrations
{
    /// <inheritdoc />
    public partial class RemoveLegacyItemMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add the key columns nullable first: existing pos_item/commission_item rows still
            // reference dbo.item through ItemId, and that Code is the only source for the barcode.
            migrationBuilder.AddColumn<string>(
                name: "Barcode",
                table: "pos_item",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Barcode",
                table: "commission_item",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemName",
                table: "commission_item",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            // Backfill before anything is dropped. pos_item already snapshots ItemName; the
            // commission rule only has an ItemId, so copy both Code and Name from dbo.item.
            migrationBuilder.Sql(@"
                UPDATE pi
                SET pi.Barcode = i.Code
                FROM dbo.pos_item AS pi
                JOIN dbo.item AS i ON i.Id = pi.ItemId;
            ");
            migrationBuilder.Sql(@"
                UPDATE c
                SET c.Barcode = i.Code, c.ItemName = i.Name
                FROM dbo.commission_item AS c
                JOIN dbo.item AS i ON i.Id = c.ItemId;
            ");

            // Abort the whole migration (EF runs it in a transaction) rather than dropping dbo.item
            // when a ledger row has no usable barcode. Blank/NULL barcodes must be fixed first.
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM dbo.pos_item WHERE Barcode IS NULL OR LTRIM(RTRIM(Barcode)) = '')
                    THROW 50001, 'pos_item contains rows with no barcode; fix them before removing dbo.item.', 1;
                IF EXISTS (SELECT 1 FROM dbo.commission_item WHERE Barcode IS NULL OR LTRIM(RTRIM(Barcode)) = '')
                    THROW 50002, 'commission_item contains rows with no barcode; fix them before removing dbo.item.', 1;
            ");

            migrationBuilder.DropForeignKey(
                name: "FK_commission_item_item_ItemId",
                table: "commission_item");

            migrationBuilder.DropForeignKey(
                name: "FK_pos_item_item_ItemId",
                table: "pos_item");

            migrationBuilder.DropIndex(
                name: "IX_pos_item_ItemId",
                table: "pos_item");

            migrationBuilder.DropIndex(
                name: "IX_commission_item_ItemId",
                table: "commission_item");

            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "pos_item");

            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "commission_item");

            migrationBuilder.DropTable(
                name: "item");

            // Safe now that every row was backfilled and validated above.
            migrationBuilder.AlterColumn<string>(
                name: "Barcode",
                table: "pos_item",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Barcode",
                table: "commission_item",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_pos_item_Barcode",
                table: "pos_item",
                column: "Barcode");

            migrationBuilder.CreateIndex(
                name: "IX_commission_item_Barcode",
                table: "commission_item",
                column: "Barcode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_pos_item_Barcode",
                table: "pos_item");

            migrationBuilder.DropIndex(
                name: "IX_commission_item_Barcode",
                table: "commission_item");

            migrationBuilder.DropColumn(
                name: "Barcode",
                table: "pos_item");

            migrationBuilder.DropColumn(
                name: "Barcode",
                table: "commission_item");

            migrationBuilder.DropColumn(
                name: "ItemName",
                table: "commission_item");

            migrationBuilder.AddColumn<int>(
                name: "ItemId",
                table: "pos_item",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ItemId",
                table: "commission_item",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "item",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    SalePrice = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    VatRate = table.Column<decimal>(type: "decimal(5,4)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_item", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_pos_item_ItemId",
                table: "pos_item",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_commission_item_ItemId",
                table: "commission_item",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_item_Code",
                table: "item",
                column: "Code",
                unique: true,
                filter: "[Code] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_commission_item_item_ItemId",
                table: "commission_item",
                column: "ItemId",
                principalTable: "item",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_pos_item_item_ItemId",
                table: "pos_item",
                column: "ItemId",
                principalTable: "item",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
