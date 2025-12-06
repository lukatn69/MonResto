using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Metiers
{
    
    public class Utilisateur : IdentityUser<int>
    {
        [Required]
        [StringLength(50)]
        public string Nom { get; set; }

        [Required]
        [StringLength(50)]
        public string Prenom { get; set; }

        public string Adresse { get; set; }

        public DateTime DateInscription { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Commande> Commandes { get; set; }
        public virtual Panier Panier { get; set; }
    }
}

