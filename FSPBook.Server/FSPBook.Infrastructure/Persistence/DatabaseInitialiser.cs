using FSPBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FSPBook.Infrastructure.Persistence;

public static class DatabaseInitialiser
{
    /// <summary>Seeds the in-memory database with the sample profiles and posts (same data as the original scenario).</summary>
    public static async Task InitialiseDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (await context.Profiles.AnyAsync(cancellationToken))
        {
            return;
        }

        var jane = Profile.Create("Jane", "Doe", "Developer");
        var john = Profile.Create("John", "Smith", "Consultant");
        var maisie = Profile.Create("Maisie", "Jones", "Project Manager");
        var jack = Profile.Create("Jack", "Simpson", "Engagement Officer");
        var sadie = Profile.Create("Sadie", "Williams", "Finance Director");
        var pete = Profile.Create("Pete", "Jackson", "Developer");
        var sinead = Profile.Create("Sinead", "O'Leary", "Consultant");

        context.Profiles.AddRange(jane, john, maisie, jack, sadie, pete, sinead);
        await context.SaveChangesAsync(cancellationToken);

        static DateTimeOffset At(int year, int month, int day, int hour, int minute) =>
            new(year, month, day, hour, minute, 0, TimeSpan.Zero);

        context.Posts.AddRange(
            Post.Create(jane.Id, ExampleText, At(2020, 11, 1, 10, 0)),
            Post.Create(john.Id, ExampleText, At(2020, 11, 1, 15, 0)),
            Post.Create(jane.Id, "Shipped the first cut of the profile page. Author links from the feed make it much easier to see who said what.", At(2021, 2, 2, 9, 15)),
            Post.Create(john.Id, "Client workshop went well. We agreed to keep the homepage to ten posts and let people move back through older ones.", At(2021, 2, 3, 11, 40)),
            Post.Create(maisie.Id, "Sprint plan is up. News sidebar is in this sprint, authentication is explicitly out of scope.", At(2021, 2, 4, 8, 5)),
            Post.Create(jack.Id, "Reminder: the engagement survey closes Friday. Please nudge your teams.", At(2021, 2, 5, 16, 20)),
            Post.Create(sadie.Id, "Quarterly numbers are drafted. Happy to walk anyone through the assumptions.", At(2021, 2, 8, 13, 0)),
            Post.Create(pete.Id, "The in-memory database resets when the app stops, so don't treat local posts as permanent.", At(2021, 2, 9, 10, 30)),
            Post.Create(sinead.Id, "Wrote up notes from the consultant sync. Main risk is the news API token not being configured in each environment.", At(2021, 2, 10, 15, 45)),
            Post.Create(jane.Id, "Pairing on the post query tomorrow morning if anyone wants to join.", At(2021, 2, 11, 9, 0)),
            Post.Create(john.Id, "Demo script: create a post, confirm it appears at the top, then open the author profile.", At(2021, 2, 12, 12, 10)),
            Post.Create(maisie.Id, "Moved the retrospective to Thursday so more of the delivery team can attend.", At(2021, 2, 15, 17, 5)),
            Post.Create(jack.Id, "Office hours this afternoon for anyone stuck on the feed layout.", At(2021, 2, 16, 8, 50)),
            Post.Create(sadie.Id, "Budget holder approved the news API developer plan. Token stays in configuration, not in source.", At(2021, 2, 17, 14, 25)));

        await context.SaveChangesAsync(cancellationToken);
    }

    private const string ExampleText =
        "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the " +
        "industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and " +
        "scrambled it to make a type specimen book. It has survived not only five centuries, but also the leap " +
        "into electronic typesetting, remaining essentially unchanged.";
}
