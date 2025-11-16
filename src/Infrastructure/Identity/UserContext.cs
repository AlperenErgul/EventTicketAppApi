using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Application.DTOs.Auth;
using EventTicketAppApi.Domain.Enums;
using Application.Interfaces.Services;


namespace Infrastructure.Identity
{
    public class UserContext : IUserContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public AuthUser? GetCurrentUser()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null)
                return null;

            var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var nameClaim = user.FindFirst(ClaimTypes.Name)?.Value;
            var emailClaim = user.FindFirst(ClaimTypes.Email)?.Value;
            var roleClaim = user.FindFirst(ClaimTypes.Role)?.Value;

            return new AuthUser
            {
                Id = Guid.TryParse(idClaim, out var parsedId) ? parsedId : Guid.Empty,
                FullName = nameClaim ?? string.Empty,
                Email = emailClaim ?? string.Empty,
                Role = Enum.TryParse<UserRole>(roleClaim, out var parsedRole) ? parsedRole : UserRole.User
            };
        }
    }
}