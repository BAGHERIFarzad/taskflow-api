using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Repositories;

public sealed class UserRepository(AppDbContext db) : IUserRepository
{
    public async Task<AppUser?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<AppUser?> GetByEmailAsync(string email, CancellationToken ct = default)
        => await db.Users.FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant(), ct);

    public async Task<AppUser> AddAsync(AppUser user, CancellationToken ct = default)
    {
        await db.Users.AddAsync(user, ct);
        return user;
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
        => await db.Users.AnyAsync(u => u.Email == email.ToLowerInvariant(), ct);
}
