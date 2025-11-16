using System;
using EventTicketAppApi.Domain.Enums;

namespace Application.DTOs.Auth
{
    public class AuthUser
    {
        public Guid  Id { get; set; }

        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; }
    }
}