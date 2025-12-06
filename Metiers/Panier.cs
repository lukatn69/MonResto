using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metiers
{
    public class Panier
    {
        [Key]
        public int Id { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.UtcNow;

        // Foreign key
        public int UtilisateurId { get; set; }

        // Navigation properties
        public virtual Utilisateur Utilisateur { get; set; }
        public virtual ICollection<ItemPanier> Items { get; set; }
    }
}
