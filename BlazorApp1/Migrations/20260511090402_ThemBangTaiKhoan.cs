using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class ThemBangTaiKhoan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SanPham",
                columns: table => new
                {
                    Mãsảnphẩm = table.Column<string>(name: "Mã sản phẩm", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Tênsảnphẩm = table.Column<string>(name: "Tên sản phẩm", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Tồnkho = table.Column<long>(name: "Tồn kho", type: "bigint", nullable: true),
                    GiáthànhVNĐ = table.Column<long>(name: "Giá thành (VNĐ)", type: "bigint", nullable: true),
                    Thươnghiệu = table.Column<string>(name: "Thương hiệu", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Thôngsốkỹthuật = table.Column<string>(name: "Thông số kỹ thuật", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Bảohành = table.Column<string>(name: "Bảo hành", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Phânloại = table.Column<string>(name: "Phân loại", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    HinhAnh = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ho = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MatKhauHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoan", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SanPham");

            migrationBuilder.DropTable(
                name: "TaiKhoan");
        }
    }
}
