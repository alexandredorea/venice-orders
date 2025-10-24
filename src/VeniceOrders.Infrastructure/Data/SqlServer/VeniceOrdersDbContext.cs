using Microsoft.EntityFrameworkCore;
using VeniceOrders.Domain.Entities;

namespace VeniceOrders.Infrastructure.Data.SqlServer;

public class VeniceOrdersDbContext : DbContext
{
    public VeniceOrdersDbContext(DbContextOptions<VeniceOrdersDbContext> options) : base(options)
    {
    }

    public DbSet<Pedido> Pedidos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ClienteId).IsRequired();
            entity.Property(e => e.Data).IsRequired();
            entity.Property(e => e.Status).IsRequired();
        });
    }
}

