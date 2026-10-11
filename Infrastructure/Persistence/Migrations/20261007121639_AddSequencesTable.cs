using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BrilliantSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSequencesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReleaseOrderNum",
                table: "ReleaseOrder",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PurchaseOrderNum",
                table: "PurchaseOrder",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ManufacturingOrderNum",
                table: "ManufacturingOrder",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AddOrderNum",
                table: "AddOrder",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Sequences",
                columns: table => new
                {
                    Key = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CurrentValue = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sequences", x => x.Key);
                });

            // Carry existing beginnings-of-series into the new Sequences table
            // BEFORE the old counters are dropped.
            migrationBuilder.Sql(@"
                INSERT INTO Sequences ([Key], [CurrentValue])
                SELECT 'Advance', ISNULL(MAX(AdvanceNum), 0) FROM Advance;
                INSERT INTO Sequences ([Key], [CurrentValue])
                SELECT 'Doc', ISNULL(LastDocNum, 0) FROM DocumentSequences WHERE Id = 1;
                IF NOT EXISTS (SELECT 1 FROM Sequences WHERE [Key] = 'AddOrder')
                    INSERT INTO Sequences ([Key], [CurrentValue]) VALUES ('AddOrder', 0);
                IF NOT EXISTS (SELECT 1 FROM Sequences WHERE [Key] = 'ReleaseOrder')
                    INSERT INTO Sequences ([Key], [CurrentValue]) VALUES ('ReleaseOrder', 0);
                IF NOT EXISTS (SELECT 1 FROM Sequences WHERE [Key] = 'ManufacturingOrder')
                    INSERT INTO Sequences ([Key], [CurrentValue]) VALUES ('ManufacturingOrder', 0);
                IF NOT EXISTS (SELECT 1 FROM Sequences WHERE [Key] = 'PurchaseOrder')
                    INSERT INTO Sequences ([Key], [CurrentValue]) VALUES ('PurchaseOrder', 0);
            ");

            migrationBuilder.DropTable(
                name: "DocumentSequences");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Sequences");

            migrationBuilder.DropColumn(
                name: "ReleaseOrderNum",
                table: "ReleaseOrder");

            migrationBuilder.DropColumn(
                name: "PurchaseOrderNum",
                table: "PurchaseOrder");

            migrationBuilder.DropColumn(
                name: "ManufacturingOrderNum",
                table: "ManufacturingOrder");

            migrationBuilder.DropColumn(
                name: "AddOrderNum",
                table: "AddOrder");

            migrationBuilder.CreateTable(
                name: "DocumentSequences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastDocNum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentSequences", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "DocumentSequences",
                columns: new[] { "Id", "LastDocNum" },
                values: new object[] { 1, 0 });
        }
    }
}
