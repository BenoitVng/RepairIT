using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.CatalogService.Data;

// Contexte EF Core du catalogue, une seule table Ordinateurs
public class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options)
    {
    }

    public DbSet<Ordinateur> Ordinateurs => Set<Ordinateur>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var ordinateur = modelBuilder.Entity<Ordinateur>();
        ordinateur.ToTable("Ordinateurs");
        ordinateur.HasKey(o => o.Id);
        ordinateur.Property(o => o.Marque).IsRequired().HasMaxLength(50);
        ordinateur.Property(o => o.Modele).IsRequired().HasMaxLength(100);
        ordinateur.Property(o => o.Processeur).IsRequired().HasMaxLength(100);
        // Les énumérations sont stockées en texte pour que la base reste lisible
        ordinateur.Property(o => o.Type).HasConversion<string>().HasMaxLength(20);
        ordinateur.Property(o => o.Etat).HasConversion<string>().HasMaxLength(20);
        // Deux chiffres après la virgule pour le prix
        ordinateur.Property(o => o.Prix).HasPrecision(10, 2);
    }
}
