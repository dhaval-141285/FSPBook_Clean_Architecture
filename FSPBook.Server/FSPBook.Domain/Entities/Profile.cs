using FSPBook.Domain.Exceptions;

namespace FSPBook.Domain.Entities;

public class Profile
{
    // Used by EF Core.
    private Profile() { }

    public int Id { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string JobTitle { get; private set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}";

    public ICollection<Post> Posts { get; private set; } = new List<Post>();

    public static Profile Create(string firstName, string lastName, string jobTitle)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            throw new DomainException("A profile needs a first name and a last name.");
        }

        return new Profile
        {
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            JobTitle = jobTitle?.Trim() ?? string.Empty
        };
    }
}
