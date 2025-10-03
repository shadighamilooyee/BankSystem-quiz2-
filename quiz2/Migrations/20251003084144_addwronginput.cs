using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace quiz2.Migrations
{
    /// <inheritdoc />
    public partial class addwronginput : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddColumn<int>(
                name: "WrongInput",
                table: "Cards",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "CardNumber",
                keyValue: "6037991660379916",
                column: "WrongInput",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "CardNumber",
                keyValue: "6037991760379917",
                column: "WrongInput",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "CardNumber",
                keyValue: "6037991860379918",
                column: "WrongInput",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "CardNumber",
                keyValue: "6037991960379919",
                column: "WrongInput",
                value: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WrongInput",
                table: "Cards");

            migrationBuilder.AlterColumn<string>(
                name: "SourceCardNumber",
                table: "Transactions",
                type: "nvarchar(100)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "DestinationCardNumber",
                table: "Transactions",
                type: "nvarchar(100)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Password",
                table: "Cards",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "HolderName",
                table: "Cards",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CardNumber",
                table: "Cards",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
