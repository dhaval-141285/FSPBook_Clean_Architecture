using FSPBook.Domain.Entities;

namespace FSPBook.Infrastructure.Persistence.Repositories;

public interface IProfileRepository
{
    Task<Profile?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Profile>> GetAllAsync(CancellationToken cancellationToken = default);
}
