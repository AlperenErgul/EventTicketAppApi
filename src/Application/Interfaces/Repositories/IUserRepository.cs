using System.Threading;
using System.Threading.Tasks;
using EventTicketAppApi.Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task AddAsync(User user);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}