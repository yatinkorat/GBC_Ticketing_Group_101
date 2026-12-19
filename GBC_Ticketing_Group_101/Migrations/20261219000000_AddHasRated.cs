using GBC_Ticketing_Group_101.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GBC_Ticketing_Group_101.Migrations
{
    // Written by hand: remembers whether a ticket holder has rated the event
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261219000000_AddHasRated")]
    public partial class AddHasRated : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasRated",
                table: "PurchaseEvents",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "HasRated", table: "PurchaseEvents");
        }
    }
}
