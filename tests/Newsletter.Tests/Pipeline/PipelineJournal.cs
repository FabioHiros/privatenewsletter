using System.Collections.Concurrent;

namespace Newsletter.Tests.Pipeline;

internal sealed class PipelineJournal
{
    private readonly ConcurrentQueue<string> _entries = new();

    public IReadOnlyList<string> Entries => [.. _entries];

    public void Record(string entry) => _entries.Enqueue(entry);
}
