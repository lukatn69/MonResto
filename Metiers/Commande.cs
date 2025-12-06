using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Metiers
{
    public class Commande
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string NumeroCommande { get; set; } = Guid.NewGuid().ToString();

        public DateTime DateCommande { get; set; } = DateTime.UtcNow;

        [Required]
        public string Statut { get; set; } = "EnAttente"; // EnAttente, Confirmee, EnPreparation, Livree, Annulee

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FraisLivraison { get; set; }

        public string AdresseLivraison { get; set; }

        public string MethodePaiement { get; set; } // Carte, Especes, MobileMoney

        public string StatutPaiement { get; set; } = "EnAttente"; // EnAttente, Paye, Echec

        // Foreign key
        public int UtilisateurId { get; set; }

        // Navigation properties
        
        public virtual Utilisateur Utilisateur { get; set; }
        public virtual ICollection<ItemCommande> Items { get; set; }
    }
}
