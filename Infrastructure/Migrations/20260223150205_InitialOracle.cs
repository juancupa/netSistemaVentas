using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialOracle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallePedidos_Pedidos_PedidoId",
                table: "DetallePedidos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Pedidos",
                table: "Pedidos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DetallePedidos",
                table: "DetallePedidos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clientes",
                table: "Clientes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Productos",
                table: "Productos");

            migrationBuilder.RenameTable(
                name: "Pedidos",
                newName: "PEDIDOS");

            migrationBuilder.RenameTable(
                name: "DetallePedidos",
                newName: "DETALLEPEDIDOS");

            migrationBuilder.RenameTable(
                name: "Clientes",
                newName: "CLIENTES");

            migrationBuilder.RenameTable(
                name: "Productos",
                newName: "PRODUTOS");

            migrationBuilder.RenameIndex(
                name: "IX_DetallePedidos_PedidoId",
                table: "DETALLEPEDIDOS",
                newName: "IX_DETALLEPEDIDOS_PedidoId");

            migrationBuilder.AlterColumn<decimal>(
                name: "Total",
                table: "PEDIDOS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Total",
                table: "DETALLEPEDIDOS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "PrecioUnitario",
                table: "DETALLEPEDIDOS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Precio",
                table: "PRODUTOS",
                type: "DECIMAL(18, 2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18,2)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PEDIDOS",
                table: "PEDIDOS",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DETALLEPEDIDOS",
                table: "DETALLEPEDIDOS",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CLIENTES",
                table: "CLIENTES",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PRODUTOS",
                table: "PRODUTOS",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_PEDIDOS_ClienteId",
                table: "PEDIDOS",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_DETALLEPEDIDOS_ProductoId",
                table: "DETALLEPEDIDOS",
                column: "ProductoId");

            migrationBuilder.AddForeignKey(
                name: "FK_DETALLE_PEDIDO",
                table: "DETALLEPEDIDOS",
                column: "PedidoId",
                principalTable: "PEDIDOS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DETALLE_PRODUCTO",
                table: "DETALLEPEDIDOS",
                column: "ProductoId",
                principalTable: "PRODUTOS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PEDIDOS_CLIENTE",
                table: "PEDIDOS",
                column: "ClienteId",
                principalTable: "CLIENTES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DETALLE_PEDIDO",
                table: "DETALLEPEDIDOS");

            migrationBuilder.DropForeignKey(
                name: "FK_DETALLE_PRODUCTO",
                table: "DETALLEPEDIDOS");

            migrationBuilder.DropForeignKey(
                name: "FK_PEDIDOS_CLIENTE",
                table: "PEDIDOS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PEDIDOS",
                table: "PEDIDOS");

            migrationBuilder.DropIndex(
                name: "IX_PEDIDOS_ClienteId",
                table: "PEDIDOS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DETALLEPEDIDOS",
                table: "DETALLEPEDIDOS");

            migrationBuilder.DropIndex(
                name: "IX_DETALLEPEDIDOS_ProductoId",
                table: "DETALLEPEDIDOS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CLIENTES",
                table: "CLIENTES");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PRODUTOS",
                table: "PRODUTOS");

            migrationBuilder.RenameTable(
                name: "PEDIDOS",
                newName: "Pedidos");

            migrationBuilder.RenameTable(
                name: "DETALLEPEDIDOS",
                newName: "DetallePedidos");

            migrationBuilder.RenameTable(
                name: "CLIENTES",
                newName: "Clientes");

            migrationBuilder.RenameTable(
                name: "PRODUTOS",
                newName: "Productos");

            migrationBuilder.RenameIndex(
                name: "IX_DETALLEPEDIDOS_PedidoId",
                table: "DetallePedidos",
                newName: "IX_DetallePedidos_PedidoId");

            migrationBuilder.AlterColumn<decimal>(
                name: "Total",
                table: "Pedidos",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Total",
                table: "DetallePedidos",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "PrecioUnitario",
                table: "DetallePedidos",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Precio",
                table: "Productos",
                type: "DECIMAL(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "DECIMAL(18, 2)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Pedidos",
                table: "Pedidos",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DetallePedidos",
                table: "DetallePedidos",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clientes",
                table: "Clientes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Productos",
                table: "Productos",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DetallePedidos_Pedidos_PedidoId",
                table: "DetallePedidos",
                column: "PedidoId",
                principalTable: "Pedidos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
