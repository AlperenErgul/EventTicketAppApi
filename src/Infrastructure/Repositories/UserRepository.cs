using System.Threading;
using System.Threading.Tasks;
using Application.Interfaces.Repositories;
using EventTicketAppApi.Domain.Entities;
using EventTicketAppApi.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace EventTicketAppApi.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{

    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task AddAsync(User user)
    {
        await _context.AddAsync(user);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}