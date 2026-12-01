using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newsletter.Features.Digests.Domain;

namespace Newsletter.Features.Digests.Storage;

internal sealed class DigestConfiguration : IEntityTypeConfiguration<Digest>
{
    public void Configure(EntityTypeBuilder<Digest> builder)
    {
        builder.ToTable("Digests");
        builder.HasKey(digest => digest.Id);
        builder.Property(digest => digest.Title).IsRequired();
        builder.HasIndex(digest => digest.CreatedAt);
        builder.OwnsMany(digest => digest.Items, items => items.ToJson());
        builder.Navigation(digest => digest.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
