using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metiers
{
    public class ItemPanier
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int Quantite { get; set; } = 1;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaire { get; set; }

        // Foreign keys
        public int PanierId { get; set; }
        public int ArticleId { get; set; }

        // Navigation properties
        public virtual Panier Panier { get; set; }
        public virtual Article Article { get; set; }

        [NotMapped]
        public decimal SousTotal => Quantite * PrixUnitaire;
    }
}
