using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newsletter.Features.Sources.Domain;

namespace Newsletter.Features.Sources.Storage;

internal sealed class SourceConfiguration : IEntityTypeConfiguration<Source>
{
    public void Configure(EntityTypeBuilder<Source> builder)
    {
        builder.ToTable("Sources");
        builder.HasKey(source => source.Id);
        builder.Property(source => source.Name).HasMaxLength(SourceRules.NameMaxLength).IsRequired();
        builder.Property(source => source.FeedUrl).HasMaxLength(SourceRules.FeedUrlMaxLength).IsRequired();
        builder.HasIndex(source => source.FeedUrl).IsUnique();
    }
}
