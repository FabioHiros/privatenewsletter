using System.Globalization;
using Newsletter.Features.Editions.Contracts;
using Newsletter.Features.Telegram.Bot;
using Newsletter.Features.Telegram.Domain;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Telegram.Commands;

internal sealed class StatusBotCommand(ISender sender) : IBotCommand
{
    public string Name => "status";

    public string Description => "Show the next scheduled edition and the last result";

    public ChatAccess RequiredAccess => ChatAccess.Subscriber;

    public async Task<string> ExecuteAsync(BotRequest request, CancellationToken cancellationToken)
    {
        var status = await sender.SendAsync(new GetEditionStatusQuery(), cancellationToken);
        if (status.IsFailure)
        {
            return status.Error.Message;
        }

        var value = status.Value;
        var next = value.NextScheduledAt?.ToString("u", CultureInfo.InvariantCulture) ?? "not scheduled";
        var last = value.LastReport is { } report
            ? $"{report.ArticlesAdded} new articles, {report.Summarized} summaries"
            : "no runs yet";
        return $"<b>State:</b> {value.State}\n<b>Next run:</b> {next}\n<b>Last run:</b> {last}";
    }
}
