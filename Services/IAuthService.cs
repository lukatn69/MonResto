using API.DTOs;
using Metiers;

namespace API.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> LoginAsync(LoginDTO loginDTO);
        Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDTO);
        Task<string> GenerateJwtToken(Utilisateur user);
    }
}
