using System.Threading.Tasks;
using Application.DTOs.Auth;

namespace Application.Interfaces.Services
{
    public interface IAuthService
    {

        Task<string> RegisterAsync(RegisterUserRequest request);
        Task<AuthResponse> LoginAsync(LoginUserRequest request);
        Task<string> RegisterOrganizerAsync(RegisterOrganizerRequest request);
    }
}