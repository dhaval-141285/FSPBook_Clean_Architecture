namespace FSPBook.Application.Posts;

public sealed record PostDto(int Id, string Content, DateTimeOffset DateTimePosted, int AuthorId, string AuthorName);
