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
    public class Article
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; }

        public string Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Prix { get; set; }

        public string ImageUrl { get; set; }

        public bool EstDisponible { get; set; } = true;

        // Foreign key
        public int CategorieId { get; set; }

        // Navigation properties
        [JsonIgnore] 
        public virtual Categorie? Categorie { get; set; }
        [JsonIgnore]
        public virtual ICollection<ItemPanier>? ItemPaniers { get; set; }
        [JsonIgnore]
        public virtual ICollection<ItemCommande>? ItemCommandes { get; set; }
    }
}
