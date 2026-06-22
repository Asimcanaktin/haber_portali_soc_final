using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HaberSitesi.Migrations
{
    /// <inheritdoc />
    public partial class LogGucellemesi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "YorumMetni",
                table: "Yorumlar",
                newName: "KullaniciAdi");

            migrationBuilder.RenameColumn(
                name: "YazanKisi",
                table: "Yorumlar",
                newName: "Icerik");

            migrationBuilder.RenameColumn(
                name: "IpAdresi",
                table: "GuvenlikLoglari",
                newName: "IPAdresi");

            migrationBuilder.RenameColumn(
                name: "SaldiriTuru",
                table: "GuvenlikLoglari",
                newName: "SaldiriTipi");

            migrationBuilder.RenameColumn(
                name: "Durum",
                table: "GuvenlikLoglari",
                newName: "Detay");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "KullaniciAdi",
                table: "Yorumlar",
                newName: "YorumMetni");

            migrationBuilder.RenameColumn(
                name: "Icerik",
                table: "Yorumlar",
                newName: "YazanKisi");

            migrationBuilder.RenameColumn(
                name: "IPAdresi",
                table: "GuvenlikLoglari",
                newName: "IpAdresi");

            migrationBuilder.RenameColumn(
                name: "SaldiriTipi",
                table: "GuvenlikLoglari",
                newName: "SaldiriTuru");

            migrationBuilder.RenameColumn(
                name: "Detay",
                table: "GuvenlikLoglari",
                newName: "Durum");
        }
    }
}
