using EduEnroll.Domain.Entities;
using EduEnroll.Domain.Interfaces;
using EduEnroll.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EduEnroll.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly EduEnrollDbContext _context;

    public UserRepository(EduEnrollDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }
}
