using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Data;

// Contexte EF Core du service réparation : les clients et leurs réparations
public class RepairDbContext : DbContext
{
    public RepairDbContext(DbContextOptions<RepairDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Reparation> Reparations => Set<Reparation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var client = modelBuilder.Entity<Client>();
        client.ToTable("Clients");
        client.HasKey(c => c.Id);
        client.Property(c => c.Nom).IsRequired().HasMaxLength(50);
        client.Property(c => c.Prenom).IsRequired().HasMaxLength(50);
        client.Property(c => c.Telephone).IsRequired().HasMaxLength(20);
        client.Property(c => c.Email).IsRequired().HasMaxLength(150);
        client.Property(c => c.AdressePostale).IsRequired().HasMaxLength(250);
        var reparation = modelBuilder.Entity<Reparation>();
        reparation.ToTable("Reparations");
        reparation.HasKey(r => r.Id);
        reparation.Property(r => r.Type).HasConversion<string>().HasMaxLength(30);
        reparation.Property(r => r.Statut).HasConversion<string>().HasMaxLength(20);
        reparation.Property(r => r.Description).HasMaxLength(500);
        reparation.Property(r => r.Montant).HasPrecision(10, 2);
        // Le client est dans la même base, on peut donc poser une vraie clé étrangère
        reparation.HasOne<Client>().WithMany().HasForeignKey(r => r.ClientId).OnDelete(DeleteBehavior.Restrict);
    }
}
