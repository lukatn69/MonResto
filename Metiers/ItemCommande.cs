using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metiers
{
    public class ItemCommande
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int Quantite { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaire { get; set; }

        [Required]
        public string NomArticle { get; set; }

        // Foreign keys
        public int CommandeId { get; set; }
        public int ArticleId { get; set; }

        // Navigation properties
        public virtual Commande Commande { get; set; }
        public virtual Article Article { get; set; }

        [NotMapped]
        public decimal SousTotal => Quantite * PrixUnitaire;
    }
}
