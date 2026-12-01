using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newsletter.Features.Summaries.Domain;

namespace Newsletter.Features.Summaries.Storage;

internal sealed class ArticleSummaryConfiguration : IEntityTypeConfiguration<ArticleSummary>
{
    public void Configure(EntityTypeBuilder<ArticleSummary> builder)
    {
        builder.ToTable("ArticleSummaries");
        builder.HasKey(summary => summary.Id);
        builder.HasIndex(summary => summary.ArticleId).IsUnique();
        builder.HasIndex(summary => summary.CreatedAt);
        builder.Property(summary => summary.Text).IsRequired();
    }
}
