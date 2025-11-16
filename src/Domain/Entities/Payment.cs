using EventTicketAppApi.Domain.Common;
using EventTicketAppApi.Domain.Enums;

namespace EventTicketAppApi.Domain.Entities;

public class Payment : BaseEntity
{
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string PaymentReference { get; set; } = null!;
    
    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;
    
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}