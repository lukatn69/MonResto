using Metiers;

namespace API.Services
{
    public interface IPanierService
    {
        Task<Panier> GetPanierAvecItemsAsync(int utilisateurId);
        Task<ItemPanier> AjouterArticleAuPanierAsync(int utilisateurId, int articleId, int quantite);
        Task<bool> RetirerArticleDuPanierAsync(int utilisateurId, int itemPanierId);
        Task<bool> ModifierQuantiteAsync(int utilisateurId, int itemPanierId, int quantite);
        Task<bool> ViderPanierAsync(int utilisateurId);
        Task<decimal> CalculerTotalPanierAsync(int utilisateurId);
    }
}
