using EventTicketAppApi.Domain.Common;
using EventTicketAppApi.Domain.Enums;

namespace EventTicketAppApi.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public UserRole Role { get; set; } = UserRole.User;

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<Event> OrganizedEvents { get; set; } = new List<Event>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();

}