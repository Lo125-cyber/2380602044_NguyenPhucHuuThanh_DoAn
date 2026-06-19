using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Migrations
{
    /// <inheritdoc />
    public partial class AddCloudinary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PublicId",
                table: "ProductMedias",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PublicId",
                table: "ProductMedias");
        }
    }
}
