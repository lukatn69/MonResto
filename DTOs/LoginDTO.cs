using System.ComponentModel.DataAnnotations;
namespace API.DTOs
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
    }
    // Keep RegisterDTO as is, or adjust if needed - PDF has NewUserDTO with Email, Password, phoneNumber?
    // But to match, perhaps rename or adjust, but since PDF has typo, keep your RegisterDTO
    public class RegisterDTO
    {
        [Required]
        [StringLength(50)]
        public string Nom { get; set; }
        [Required]
        [StringLength(50)]
        public string Prenom { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        public string Telephone { get; set; }
        public string Adresse { get; set; }
    }
    public class AuthResponseDTO
    {
        public string token { get; set; }  // Changed to lowercase to match PDF
        public DateTime expiration { get; set; }  // Changed to lowercase
        public string username { get; set; }  // Added to match PDF, removed User DTO
    }
    // Remove UserDTO if not used elsewhere, or keep
    public class UserDTO
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }
        public string Adresse { get; set; }
    }
}