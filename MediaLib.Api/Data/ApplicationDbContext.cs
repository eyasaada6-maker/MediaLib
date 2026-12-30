
using MediaLib.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Data;

public class ApplicationDbContext : IdentityDbContext<Utilisateur>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Livre> Livres { get; set; }
    public DbSet<Auteur> Auteurs { get; set; }
    public DbSet<Categorie> Categories { get; set; }
    public DbSet<Emprunt> Emprunts { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ISBN must be unique
        builder.Entity<Livre>()
            .HasIndex(l => l.ISBN)
            .IsUnique();

        // Book - Author relationship
        builder.Entity<Livre>()
            .HasOne(l => l.Auteur)
            .WithMany()
            .HasForeignKey(l => l.AuteurId)
            .OnDelete(DeleteBehavior.Restrict);

        // Book - Category relationship
        builder.Entity<Livre>()
            .HasOne(l => l.Categorie)
            .WithMany()
            .HasForeignKey(l => l.CategorieId)
            .OnDelete(DeleteBehavior.Restrict);

        // Loan - Book relationship
        builder.Entity<Emprunt>()
            .HasOne(e => e.Livre)
            .WithMany(l => l.Emprunts)
            .HasForeignKey(e => e.LivreId)
            .OnDelete(DeleteBehavior.Restrict);

        // Loan - User relationship
        builder.Entity<Emprunt>()
            .HasOne(e => e.Utilisateur)
            .WithMany(u => u.Emprunts)
            .HasForeignKey(e => e.UtilisateurId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.Entity<RefreshToken>()
    .HasIndex(rt => rt.TokenHash)
    .IsUnique();

        builder.Entity<RefreshToken>()
            .HasOne(rt => rt.Utilisateur)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UtilisateurId)
            .OnDelete(DeleteBehavior.Cascade);
        // Limit decimal/date configuration is not needed here.
    }
}
