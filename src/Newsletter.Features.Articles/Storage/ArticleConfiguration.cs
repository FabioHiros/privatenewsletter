using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newsletter.Features.Articles.Domain;

namespace Newsletter.Features.Articles.Storage;

internal sealed class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.ToTable("Articles");
        builder.HasKey(article => article.Id);
        builder.Property(article => article.Title).HasMaxLength(Article.TitleMaxLength).IsRequired();
        builder.Property(article => article.Url).HasMaxLength(Article.UrlMaxLength).IsRequired();
        builder.Property(article => article.SourceName).IsRequired();
        builder.HasIndex(article => article.Url).IsUnique();
        builder.HasIndex(article => article.PublishedAt);
    }
}
