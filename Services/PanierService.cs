using API.Data;
using API.Repositories;
using Metiers;
using Microsoft.EntityFrameworkCore;

namespace API.Services
{
    public class PanierService : IPanierService
    {
        private readonly ApplicationDbContext _context;
        private readonly IRepository<Panier> _panierRepository;

        public PanierService(ApplicationDbContext context, IRepository<Panier> panierRepository)
        {
            _context = context;
            _panierRepository = panierRepository;
        }

        public async Task<Panier> GetPanierAvecItemsAsync(int utilisateurId)
        {
            return await _context.Paniers
                .Include(p => p.Items)
                .ThenInclude(ip => ip.Article)
                .FirstOrDefaultAsync(p => p.UtilisateurId == utilisateurId);
        }

        public async Task<ItemPanier> AjouterArticleAuPanierAsync(int utilisateurId, int articleId, int quantite)
        {
            var panier = await GetPanierAvecItemsAsync(utilisateurId);
            if (panier == null)
            {
                // Créer un nouveau panier si inexistant
                panier = new Panier { UtilisateurId = utilisateurId };
                await _panierRepository.AddAsync(panier);
            }

            var article = await _context.Articles.FindAsync(articleId);
            if (article == null)
                throw new ArgumentException("Article non trouvé");

            var itemExist = panier.Items?.FirstOrDefault(ip => ip.ArticleId == articleId);

            if (itemExist != null)
            {
                itemExist.Quantite += quantite;
                _context.ItemPaniers.Update(itemExist);
            }
            else
            {
                var newItem = new ItemPanier
                {
                    PanierId = panier.Id,
                    ArticleId = articleId,
                    Quantite = quantite,
                    PrixUnitaire = article.Prix
                };
                await _context.ItemPaniers.AddAsync(newItem);
            }

            await _context.SaveChangesAsync();
            return itemExist ?? await _context.ItemPaniers
                .FirstOrDefaultAsync(ip => ip.PanierId == panier.Id && ip.ArticleId == articleId);
        }

        public async Task<bool> RetirerArticleDuPanierAsync(int utilisateurId, int itemPanierId)
        {
            var panier = await GetPanierAvecItemsAsync(utilisateurId);
            if (panier == null)
                return false;

            var item = panier.Items?.FirstOrDefault(ip => ip.Id == itemPanierId);
            if (item == null)
                return false;

            _context.ItemPaniers.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ModifierQuantiteAsync(int utilisateurId, int itemPanierId, int quantite)
        {
            if (quantite <= 0)
                return await RetirerArticleDuPanierAsync(utilisateurId, itemPanierId);

            var panier = await GetPanierAvecItemsAsync(utilisateurId);
            if (panier == null)
                return false;

            var item = panier.Items?.FirstOrDefault(ip => ip.Id == itemPanierId);
            if (item == null)
                return false;

            item.Quantite = quantite;
            _context.ItemPaniers.Update(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ViderPanierAsync(int utilisateurId)
        {
            var panier = await GetPanierAvecItemsAsync(utilisateurId);
            if (panier == null || !panier.Items.Any())
                return false;

            _context.ItemPaniers.RemoveRange(panier.Items);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<decimal> CalculerTotalPanierAsync(int utilisateurId)
        {
            var panier = await GetPanierAvecItemsAsync(utilisateurId);
            return panier?.Items?.Sum(ip => ip.Quantite * ip.PrixUnitaire) ?? 0;
        }
    }
}
