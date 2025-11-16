using EventTicketAppApi.Domain.Common;
using EventTicketAppApi.Domain.Enums;

namespace EventTicketAppApi.Domain.Entities;

public class EmailQueue : BaseEntity
{
    public string ToEmail { get; set; } = null!;
    public string Subject { get; set; } = null!;
    public string Body { get; set; } = null!;
    public EmailStatus Status { get; set; } = EmailStatus.Pending;
    public DateTime? SentAt { get; set; }
    public string? ErrorMessage { get; set; }
    
    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;
}