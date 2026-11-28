using FSPBook.Application.Posts;

namespace FSPBook.Application.Profiles;

public sealed record ProfileDto(int Id, string FullName, string JobTitle);

public sealed record ProfileDetailsDto(int Id, string FullName, string JobTitle, IReadOnlyList<PostDto> Posts);
