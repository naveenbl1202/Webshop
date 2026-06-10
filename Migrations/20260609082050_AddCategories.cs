using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebShop.Migrations
{
    /// <inheritdoc />
    public partial class AddCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Products",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Category", "ImageUrl" },
                values: new object[] { "Kläder", "https://picsum.photos/seed/tshirt/400/400" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "ImageUrl" },
                values: new object[] { "Accessoarer", "https://picsum.photos/seed/cap/400/400" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Category", "ImageUrl" },
                values: new object[] { "Skor", "https://picsum.photos/seed/sneakers/400/400" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[,]
                {
                    { 100, "Kläder", "Mjuk huvtröja", "https://picsum.photos/seed/hoodie/400/400", "Hoodie", 399m },
                    { 101, "Kläder", "Snygga jeans", "https://picsum.photos/seed/jeans/400/400", "Jeans", 499m },
                    { 102, "Accessoarer", "UV-skyddade solglasögon", "https://picsum.photos/seed/sunglasses/400/400", "Solglasögon", 249m },
                    { 103, "Accessoarer", "Elegant armbandsur", "https://picsum.photos/seed/watch/400/400", "Klocka", 899m },
                    { 104, "Accessoarer", "Rymlig ryggsäck", "https://picsum.photos/seed/backpack/400/400", "Ryggsäck", 549m },
                    { 105, "Skor", "Vattentäta stövlar", "https://picsum.photos/seed/boots/400/400", "Stövlar", 799m },
                    { 106, "Elektronik", "Trådlösa hörlurar", "https://picsum.photos/seed/headphones/400/400", "Hörlurar", 699m },
                    { 107, "Elektronik", "10000 mAh powerbank", "https://picsum.photos/seed/powerbank/400/400", "Powerbank", 299m },
                    { 108, "Elektronik", "Bärbar högtalare", "https://picsum.photos/seed/speaker/400/400", "Bluetooth-högtalare", 449m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Products");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://placehold.co/200x200?text=T-shirt");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://placehold.co/200x200?text=Keps");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "https://placehold.co/200x200?text=Sneakers");
        }
    }
}
