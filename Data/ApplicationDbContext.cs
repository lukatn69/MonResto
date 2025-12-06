using Metiers;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class ApplicationDbContext : IdentityDbContext<Utilisateur, ApplicationRole, int>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<Panier> Paniers { get; set; }
        public DbSet<ItemPanier> ItemPaniers { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<ItemCommande> ItemCommandes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration des relations
            modelBuilder.Entity<Utilisateur>()
                .HasOne(u => u.Panier)
                .WithOne(p => p.Utilisateur)
                .HasForeignKey<Panier>(p => p.UtilisateurId);

            modelBuilder.Entity<Utilisateur>()
                .HasMany(u => u.Commandes)
                .WithOne(c => c.Utilisateur)
                .HasForeignKey(c => c.UtilisateurId);

            modelBuilder.Entity<Categorie>()
                .HasMany(c => c.Articles)
                .WithOne(a => a.Categorie)
                .HasForeignKey(a => a.CategorieId);

            modelBuilder.Entity<Panier>()
                .HasMany(p => p.Items)
                .WithOne(ip => ip.Panier)
                .HasForeignKey(ip => ip.PanierId);

            modelBuilder.Entity<Commande>()
                .HasMany(c => c.Items)
                .WithOne(ic => ic.Commande)
                .HasForeignKey(ic => ic.CommandeId);

            // Configuration des contraintes
            modelBuilder.Entity<Article>()
                .Property(a => a.Prix)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<ItemPanier>()
                .Property(ip => ip.PrixUnitaire)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<ItemCommande>()
                .Property(ic => ic.PrixUnitaire)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Commande>()
                .Property(c => c.Total)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Commande>()
                .Property(c => c.FraisLivraison)
                .HasColumnType("decimal(18,2)");
        }
    }
}
