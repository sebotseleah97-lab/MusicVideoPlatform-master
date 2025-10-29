using Application.DTOs;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto, string role = "User");
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
    }
}
