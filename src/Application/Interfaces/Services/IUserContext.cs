using Application.DTOs.Auth;

namespace Application.Interfaces.Services
{
    public interface IUserContext
    {
        AuthUser? GetCurrentUser();
    }
}