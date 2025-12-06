// CommandeService.cs
// Minor change: Removed explicit Items = new List<ItemCommande>() since updated entity initializes it
using API.Data;
using API.Repositories;
using Metiers;
using Microsoft.EntityFrameworkCore;

namespace API.Services
{
    public class CommandeService : ICommandeService
    {
        private readonly ApplicationDbContext _context;
        private readonly IRepository<Commande> _commandeRepository;
        private readonly IRepository<ItemCommande> _itemCommandeRepository;
        private readonly IPanierService _panierService;

        public CommandeService(
            ApplicationDbContext context,
            IRepository<Commande> commandeRepository,
            IRepository<ItemCommande> itemCommandeRepository,
            IPanierService panierService)
        {
            _context = context;
            _commandeRepository = commandeRepository;
            _itemCommandeRepository = itemCommandeRepository;
            _panierService = panierService;
        }

        public async Task<IEnumerable<Commande>> GetCommandesByUtilisateurAsync(int utilisateurId)
        {
            return await _context.Commandes
                .Include(c => c.Items)
                .ThenInclude(ic => ic.Article)
                .Where(c => c.UtilisateurId == utilisateurId)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();
        }

        public async Task<Commande> GetCommandeDetailleeAsync(int commandeId, int utilisateurId)
        {
            return await _context.Commandes
                .Include(c => c.Items)
                .ThenInclude(ic => ic.Article)
                .FirstOrDefaultAsync(c => c.Id == commandeId && c.UtilisateurId == utilisateurId);
        }

        public async Task<Commande> CreerCommandeAsync(int utilisateurId, string adresseLivraison, string methodePaiement)
        {
            // Récupérer le panier de l'utilisateur
            var panier = await _panierService.GetPanierAvecItemsAsync(utilisateurId);
            if (panier == null || !panier.Items.Any())
                throw new InvalidOperationException("Le panier est vide");

            // Vérifier que tous les articles sont disponibles
            foreach (var item in panier.Items)
            {
                if (!item.Article.EstDisponible)
                    throw new InvalidOperationException($"L'article {item.Article.Nom} n'est plus disponible");
            }

            // Calculer le total
            var total = await _panierService.CalculerTotalPanierAsync(utilisateurId);
            var fraisLivraison = CalculerFraisLivraison(total); // Implémentez cette méthode selon vos règles

            // Créer la commande
            var commande = new Commande
            {
                UtilisateurId = utilisateurId,
                NumeroCommande = GenererNumeroCommande(),
                DateCommande = DateTime.UtcNow,
                Statut = "EnAttente",
                Total = total,
                FraisLivraison = fraisLivraison,
                AdresseLivraison = adresseLivraison,
                MethodePaiement = methodePaiement,
                StatutPaiement = "EnAttente"
            };

            // Copier les items du panier vers la commande
            foreach (var item in panier.Items)
            {
                var newItem = new ItemCommande
                {
                    ArticleId = item.ArticleId,
                    Quantite = item.Quantite,
                    PrixUnitaire = item.PrixUnitaire,
                    NomArticle = item.Article.Nom
                };
                commande.Items.Add(newItem);
            }

            // Ajouter la commande
            await _commandeRepository.AddAsync(commande);

            // Vider le panier
            _context.ItemPaniers.RemoveRange(panier.Items);
            await _context.SaveChangesAsync();

            return commande;
        }

        public async Task<bool> ConfirmerPaiementAsync(int commandeId, int utilisateurId)
        {
            var commande = await GetCommandeDetailleeAsync(commandeId, utilisateurId);
            if (commande == null)
                return false;

            if (commande.StatutPaiement != "EnAttente")
                throw new InvalidOperationException("Le paiement est déjà traité");

            commande.StatutPaiement = "Paye";
            commande.Statut = "Confirmee";

            await _commandeRepository.UpdateAsync(commande);
            return true;
        }

        public async Task<bool> AnnulerCommandeAsync(int commandeId, int utilisateurId)
        {
            var commande = await GetCommandeDetailleeAsync(commandeId, utilisateurId);
            if (commande == null)
                return false;

            if (commande.Statut != "EnAttente" && commande.Statut != "Confirmee")
                throw new InvalidOperationException("La commande ne peut pas être annulée à ce stade");

            commande.Statut = "Annulee";
            commande.StatutPaiement = "Annule";

            await _commandeRepository.UpdateAsync(commande);
            return true;
        }

        public async Task<bool> ChangerStatutCommandeAsync(int commandeId, string nouveauStatut)
        {
            var commande = await _context.Commandes.FindAsync(commandeId);
            if (commande == null)
                return false;

            // Valider la transition de statut (exemple simple)
            var transitionsAutorisees = new Dictionary<string, List<string>>
            {
                {"EnAttente", new List<string> {"Confirmee", "Annulee"}},
                {"Confirmee", new List<string> {"EnPreparation", "Annulee"}},
                {"EnPreparation", new List<string> {"Prete"}},
                {"Prete", new List<string> {"Livree"}},
                {"Livree", new List<string>()},
                {"Annulee", new List<string>()}
            };

            if (!transitionsAutorisees.ContainsKey(commande.Statut) || !transitionsAutorisees[commande.Statut].Contains(nouveauStatut))
                return false;

            commande.Statut = nouveauStatut;
            await _commandeRepository.UpdateAsync(commande);
            return true;
        }

        public async Task<decimal> CalculerChiffreAffairesAsync(DateTime? dateDebut = null, DateTime? dateFin = null)
        {
            var query = _context.Commandes
                .Where(c => c.Statut == "Livree" && c.StatutPaiement == "Paye");

            if (dateDebut.HasValue)
                query = query.Where(c => c.DateCommande >= dateDebut.Value);

            if (dateFin.HasValue)
                query = query.Where(c => c.DateCommande <= dateFin.Value);

            return await query.SumAsync(c => c.Total + c.FraisLivraison);
        }

        public async Task<IEnumerable<Commande>> GetCommandesRecentesAsync(int nombre = 10)
        {
            return await _context.Commandes
                .Include(c => c.Utilisateur)
                .Include(c => c.Items)
                .ThenInclude(ic => ic.Article)
                .Where(c => c.Statut != "Annulee")
                .OrderByDescending(c => c.DateCommande)
                .Take(nombre)
                .ToListAsync();
        }

        public async Task<IEnumerable<Commande>> GetCommandesParStatutAsync(string statut)
        {
            return await _context.Commandes
                .Include(c => c.Utilisateur)
                .Include(c => c.Items)
                .ThenInclude(ic => ic.Article)
                .Where(c => c.Statut == statut)
                .OrderBy(c => c.DateCommande)
                .ToListAsync();
        }

        public async Task<int> GetNombreCommandesDuJourAsync()
        {
            var aujourdHui = DateTime.Today;
            return await _context.Commandes
                .Where(c => c.DateCommande.Date == aujourdHui && c.Statut != "Annulee")
                .CountAsync();
        }

        public async Task<Dictionary<string, int>> GetStatistiquesCommandesAsync()
        {
            var statistiques = new Dictionary<string, int>
            {
                ["EnAttente"] = await _context.Commandes.CountAsync(c => c.Statut == "EnAttente"),
                ["Confirmee"] = await _context.Commandes.CountAsync(c => c.Statut == "Confirmee"),
                ["EnPreparation"] = await _context.Commandes.CountAsync(c => c.Statut == "EnPreparation"),
                ["Prete"] = await _context.Commandes.CountAsync(c => c.Statut == "Prete"),
                ["Livree"] = await _context.Commandes.CountAsync(c => c.Statut == "Livree"),
                ["Annulee"] = await _context.Commandes.CountAsync(c => c.Statut == "Annulee")
            };

            return statistiques;
        }

        private string GenererNumeroCommande()
        {
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000, 9999);
            return $"CMD-{timestamp}-{random}";
        }

        // Ajoutez cette méthode si elle n'existe pas
        private decimal CalculerFraisLivraison(decimal total)
        {
            // Exemple de logique pour frais de livraison
            return total > 100 ? 0 : 10;
        }
    }
}