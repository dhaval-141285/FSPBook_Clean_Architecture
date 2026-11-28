namespace FSPBook.Application.Profiles;

public interface IProfileService
{
    Task<IReadOnlyList<ProfileDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ProfileDetailsDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
