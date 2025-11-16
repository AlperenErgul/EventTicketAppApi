using System.Threading;
using System.Threading.Tasks;
using EventTicketAppApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Event> Events { get; }
        DbSet<Ticket> Tickets { get; }
        DbSet<User> Users { get; }
        DbSet<Payment> Payments { get; }
        DbSet<EmailQueue> EmailQueues { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}