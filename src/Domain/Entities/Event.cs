using EventTicketAppApi.Domain.Common;

namespace EventTicketAppApi.Domain.Entities;

public class Event : BaseEntity
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Location { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }
    public int Capacity { get; set; }
    public int TicketSold { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    
    public Guid OrganizerId { get; set; }
    public User Organizer { get; set; } = null!;

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}