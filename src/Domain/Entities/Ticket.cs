using EventTicketAppApi.Domain.Common;

namespace EventTicketAppApi.Domain.Entities;

public class Ticket : BaseEntity
{
    public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
    public string QrCodeData { get; set; } = null!;
    
    public bool IsUsed { get; set; } = false;
    
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public Guid EventId { get; set; }
    public Event Event { get; set; } = null!;

    public Payment Payment { get; set; } = null!;

    public EmailQueue EmailQueue { get; set; } = null!;
}