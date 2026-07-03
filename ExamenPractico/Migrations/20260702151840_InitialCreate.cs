using System;
using Microsoft.EntityFrameworkCore.Migrations;



namespace ExamenPractico.Migrations
{
   
    public partial class InitialCreate : Migration
    {
      
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categoria",
                columns: table => new
                {
                    CategoriaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categoria", x => x.CategoriaId);
                });

            migrationBuilder.CreateTable(
                name: "Producto",
                columns: table => new
                {
                    ProductoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Precio = table.Column<double>(type: "float", nullable: false),
                    Imagen = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CategoriaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Producto", x => x.ProductoId);
                    table.ForeignKey(
                        name: "FK_Producto_Categoria_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categoria",
                        principalColumn: "CategoriaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categoria",
                columns: new[] { "CategoriaId", "Nombre" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "Tenis Casuales" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Sandalias" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "Botas" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "Zapatos Altos" },
                    { new Guid("55555555-5555-5555-5555-555555555555"), "Tenis Deportivos" },
                    { new Guid("66666666-6666-6666-6666-666666666666"), "Zapatos Bajos" },
                    { new Guid("77777777-7777-7777-7777-777777777777"), "Mocasines" }
                });

            migrationBuilder.InsertData(
                table: "Producto",
                columns: new[] { "ProductoId", "CategoriaId", "Descripcion", "Imagen", "Nombre", "Precio" },
                values: new object[,]
                {
                    { new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("11111111-1111-1111-1111-111111111111"), "Tenis cómodos para uso diario.", "imagenes/nike_air_casual.jpg", "Nike Air Casual", 1499.99 },
                    { new Guid("a1111111-1111-1111-1111-111111111112"), new Guid("11111111-1111-1111-1111-111111111111"), "Diseño moderno y ligero.", "imagenes/adidas_urban.jpg", "Adidas Urban", 1399.99 },
                    { new Guid("a1111111-1111-1111-1111-111111111113"), new Guid("11111111-1111-1111-1111-111111111111"), "Ideal para caminar.", "imagenes/puma_street.jpg", "Puma Street", 1299.99 },
                    { new Guid("a2222222-2222-2222-2222-222222222221"), new Guid("22222222-2222-2222-2222-222222222222"), "Cómoda y fresca.", "imagenes/sandalia1.jpg", "Sandalia Playa", 599.99000000000001 },
                    { new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("22222222-2222-2222-2222-222222222222"), "Elegante.", "imagenes/sandalia2.jpg", "Sandalia Dama", 699.99000000000001 },
                    { new Guid("a3333333-3333-3333-3333-333333333331"), new Guid("33333333-3333-3333-3333-333333333333"), "Cuero genuino.", "imagenes/bota1.jpg", "Bota Vaquera", 2499.9899999999998 },
                    { new Guid("a3333333-3333-3333-3333-333333333332"), new Guid("33333333-3333-3333-3333-333333333333"), "Punta de acero.", "imagenes/bota2.jpg", "Bota Industrial", 1899.99 },
                    { new Guid("a4444444-4444-4444-4444-444444444441"), new Guid("44444444-4444-4444-4444-444444444444"), "Tacón alto.", "imagenes/alto1.jpg", "Tacón Elegance", 1299.99 },
                    { new Guid("a4444444-4444-4444-4444-444444444442"), new Guid("44444444-4444-4444-4444-444444444444"), "Ideal para eventos.", "imagenes/alto2.jpg", "Tacón Fiesta", 1399.99 },
                    { new Guid("a5555555-5555-5555-5555-555555555551"), new Guid("55555555-5555-5555-5555-555555555555"), "Para correr.", "imagenes/deportivo1.jpg", "Nike Running", 2299.9899999999998 },
                    { new Guid("a5555555-5555-5555-5555-555555555552"), new Guid("55555555-5555-5555-5555-555555555555"), "Gran amortiguación.", "imagenes/deportivo2.jpg", "Adidas Boost", 2399.9899999999998 },
                    { new Guid("a6666666-6666-6666-6666-666666666661"), new Guid("66666666-6666-6666-6666-666666666666"), "Elegante.", "imagenes/bajo1.jpg", "Zapato Casual Negro", 999.99000000000001 },
                    { new Guid("a6666666-6666-6666-6666-666666666662"), new Guid("66666666-6666-6666-6666-666666666666"), "Cuero.", "imagenes/bajo2.jpg", "Zapato Café", 1099.99 },
                    { new Guid("a7777777-7777-7777-7777-777777777771"), new Guid("77777777-7777-7777-7777-777777777777"), "Muy cómodo.", "imagenes/mocasin1.jpg", "Mocasín Negro", 1199.99 },
                    { new Guid("a7777777-7777-7777-7777-777777777772"), new Guid("77777777-7777-7777-7777-777777777777"), "Cuero.", "imagenes/mocasin2.jpg", "Mocasín Café", 1299.99 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Producto_CategoriaId",
                table: "Producto",
                column: "CategoriaId");
        }

       
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Producto");

            migrationBuilder.DropTable(
                name: "Categoria");
        }
    }
}
