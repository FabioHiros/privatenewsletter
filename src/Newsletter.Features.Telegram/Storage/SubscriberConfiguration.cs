using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newsletter.Features.Telegram.Domain;

namespace Newsletter.Features.Telegram.Storage;

internal sealed class SubscriberConfiguration : IEntityTypeConfiguration<Subscriber>
{
    public void Configure(EntityTypeBuilder<Subscriber> builder)
    {
        builder.ToTable("TelegramSubscribers");
        builder.HasKey(subscriber => subscriber.Id);
        builder.Property(subscriber => subscriber.Name).HasMaxLength(SubscriberRules.NameMaxLength).IsRequired();
        builder.Property(subscriber => subscriber.IsTrusted).HasDefaultValue(false);
        builder.Ignore(subscriber => subscriber.Access);
        builder.HasIndex(subscriber => subscriber.ChatId).IsUnique();
    }
}
