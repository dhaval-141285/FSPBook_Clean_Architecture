using FSPBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FSPBook.Infrastructure.Persistence.Configurations;

internal sealed class ProfileConfiguration : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        builder.HasKey(profile => profile.Id);
        builder.Property(profile => profile.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(profile => profile.LastName).IsRequired().HasMaxLength(100);
        builder.Property(profile => profile.JobTitle).IsRequired().HasMaxLength(150);
        builder.Ignore(profile => profile.FullName);
    }
}
