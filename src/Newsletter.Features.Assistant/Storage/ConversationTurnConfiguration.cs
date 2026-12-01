using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newsletter.Features.Assistant.Domain;

namespace Newsletter.Features.Assistant.Storage;

internal sealed class ConversationTurnConfiguration : IEntityTypeConfiguration<ConversationTurn>
{
    public void Configure(EntityTypeBuilder<ConversationTurn> builder)
    {
        builder.ToTable("ConversationTurns");
        builder.HasKey(turn => turn.Id);
        builder.Property(turn => turn.ConversationId).HasMaxLength(ConversationTurn.ConversationIdMaxLength).IsRequired();
        builder.Property(turn => turn.Question).IsRequired();
        builder.Property(turn => turn.Answer).IsRequired();
        builder.HasIndex(turn => new { turn.ConversationId, turn.CreatedAt });
    }
}
