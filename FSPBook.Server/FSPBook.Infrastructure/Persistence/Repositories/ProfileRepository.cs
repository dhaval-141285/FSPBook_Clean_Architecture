using FSPBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FSPBook.Infrastructure.Persistence.Repositories;

internal sealed class ProfileRepository(AppDbContext context) : IProfileRepository
{
    public Task<Profile?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return context.Profiles.AsNoTracking()
            .FirstOrDefaultAsync(profile => profile.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Profile>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Profiles.AsNoTracking()
            .OrderBy(profile => profile.FirstName)
            .ThenBy(profile => profile.LastName)
            .ToListAsync(cancellationToken);
    }
}
