using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Data;

// Contexte EF Core du service des ventes
public class SalesDbContext : DbContext
{
    public SalesDbContext(DbContextOptions<SalesDbContext> options) : base(options)
    {
    }

    public DbSet<Vente> Ventes => Set<Vente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var vente = modelBuilder.Entity<Vente>();
        vente.ToTable("Ventes");
        vente.HasKey(v => v.Id);
        vente.Property(v => v.Montant).HasPrecision(10, 2);
    }
}
