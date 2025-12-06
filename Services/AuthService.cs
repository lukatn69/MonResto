// API/Services/AuthService.cs
using API.DTOs;
using Metiers;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<Utilisateur> _userManager;
        private readonly SignInManager<Utilisateur> _signInManager;
        private readonly IConfiguration _configuration;

        public AuthService(
            UserManager<Utilisateur> userManager,
            SignInManager<Utilisateur> signInManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginDTO loginDTO)
        {
            var user = await _userManager.FindByEmailAsync(loginDTO.Email);
            if (user == null)
                throw new UnauthorizedAccessException("Email ou mot de passe incorrect.");

            // CORRIGÉ : PasswordSignInAsync prend 3 paramètres en .NET 8
            var result = await _signInManager.CheckPasswordSignInAsync(
                user,
                loginDTO.Password,
                lockoutOnFailure: false);

            if (!result.Succeeded)
                throw new UnauthorizedAccessException("Email ou mot de passe incorrect.");

            var token = await GenerateJwtToken(user); // maintenant implémentée

            return new AuthResponseDTO
            {
                token = token,
                expiration = DateTime.UtcNow.AddMinutes(60),
                username = user.Email!
            };
        }

        public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDTO)
        {
            var user = new Utilisateur
            {
                UserName = registerDTO.Email,
                Email = registerDTO.Email,
                Nom = registerDTO.Nom,
                Prenom = registerDTO.Prenom,
                PhoneNumber = registerDTO.Telephone,
                Adresse = registerDTO.Adresse,
                DateInscription = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, registerDTO.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Inscription échouée : {errors}");
            }

            await _userManager.AddToRoleAsync(user, "Client");

            var token = await GenerateJwtToken(user);

            return new AuthResponseDTO
            {
                token = token,
                expiration = DateTime.UtcNow.AddMinutes(60),
                username = user.Email!
            };
        }

        // EXACTEMENT LA MÊME SIGNATURE QUE DANS L'INTERFACE → CS0535 DISPARAÎT
        public async Task<string> GenerateJwtToken(Utilisateur user)
        {
            var jwtSection = _configuration.GetSection("JWT");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, $"{user.Prenom} {user.Nom}")
            };

            var roles = await _userManager.GetRolesAsync(user);
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSection["SecretKey"]!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSection["Issuer"],
                audience: jwtSection["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}