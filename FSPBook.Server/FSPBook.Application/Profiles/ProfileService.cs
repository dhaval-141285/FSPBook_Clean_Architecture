using FSPBook.Infrastructure.Persistence;
using FSPBook.Infrastructure.Persistence.Repositories;
using FSPBook.Application.Common;
using FSPBook.Application.Posts;
using FSPBook.Domain.Entities;

namespace FSPBook.Application.Profiles;

public sealed class ProfileService(IProfileRepository profiles, IPostRepository posts) : IProfileService
{
    public async Task<IReadOnlyList<ProfileDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var all = await profiles.GetAllAsync(cancellationToken);
        return all.Select(profile => new ProfileDto(profile.Id, profile.FullName, profile.JobTitle)).ToList();
    }

    public async Task<ProfileDetailsDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var profile = await profiles.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Profile), id);

        var authored = await posts.GetByAuthorAsync(id, cancellationToken);
        var postDtos = authored
            .Select(post => new PostDto(post.Id, post.Content, post.DateTimePosted, post.AuthorId, profile.FullName))
            .ToList();

        return new ProfileDetailsDto(profile.Id, profile.FullName, profile.JobTitle, postDtos);
    }
}
