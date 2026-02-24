using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence;

public class SalesDbContext : DbContext
{
    public SalesDbContext(DbContextOptions<SalesDbContext> options)
        : base(options){}

    public DbSet<Producto> Productos { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<DetallePedido> DetallePedidos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>().ToTable("PRODUTOS");
        modelBuilder.Entity<Cliente>().ToTable("CLIENTES");
        modelBuilder.Entity<Pedido>().ToTable("PEDIDOS");
        modelBuilder.Entity<DetallePedido>().ToTable("DETALLEPEDIDOS");

        modelBuilder.Entity<Producto>()
            .Property(p => p.Id)
            .UseIdentityColumn();

        modelBuilder.Entity<Cliente>()
            .Property(c => c.Id)
            .UseIdentityColumn();

        modelBuilder.Entity<Pedido>()
            .Property(p => p.Id)
            .UseIdentityColumn();

        modelBuilder.Entity<DetallePedido>()
            .HasOne(dp => dp.Pedido)
            .WithMany(p => p.Detalles)
            .HasForeignKey(dp => dp.PedidoId)
            .HasConstraintName("FK_DETALLE_PEDIDO");
        modelBuilder.Entity<DetallePedido>()
            .HasOne(dp => dp.Producto)
            .WithMany()
            .HasForeignKey(dp => dp.ProductoId)
            .HasConstraintName("FK_DETALLE_PRODUCTO");



        modelBuilder.Entity<Pedido>()
            .HasOne(p=>p.Cliente)
            .WithMany(c=>c.Pedidos)
            .HasForeignKey(p =>p.ClienteId)
            .HasConstraintName("FK_PEDIDOS_CLIENTE");

    }

}
