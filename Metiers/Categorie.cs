using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Metiers
{
    public class Categorie
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }

        public bool EstActive { get; set; } = true;

        // Navigation property
        [JsonIgnore]
        public virtual ICollection<Article>? Articles { get; set; }
    }
}
