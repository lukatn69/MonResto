using Metiers;

namespace API.Services
{
    public interface ICommandeService
    {
        Task<IEnumerable<Commande>> GetCommandesByUtilisateurAsync(int utilisateurId);
        Task<Commande> GetCommandeDetailleeAsync(int commandeId, int utilisateurId);
        Task<Commande> CreerCommandeAsync(int utilisateurId, string adresseLivraison, string methodePaiement);
        Task<bool> ConfirmerPaiementAsync(int commandeId, int utilisateurId);
        Task<bool> AnnulerCommandeAsync(int commandeId, int utilisateurId);
        Task<bool> ChangerStatutCommandeAsync(int commandeId, string nouveauStatut);
        Task<decimal> CalculerChiffreAffairesAsync(DateTime? dateDebut = null, DateTime? dateFin = null);
        Task<IEnumerable<Commande>> GetCommandesRecentesAsync(int nombre = 10);
        Task<IEnumerable<Commande>> GetCommandesParStatutAsync(string statut);
        Task<int> GetNombreCommandesDuJourAsync();
        Task<Dictionary<string, int>> GetStatistiquesCommandesAsync();
    }
}
