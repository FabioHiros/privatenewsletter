using Microsoft.CodeAnalysis;

namespace Newsletter.Analyzers;

internal readonly struct DeclaredType
{
    public DeclaredType(string name, Location location)
    {
        Name = name;
        Location = location;
    }

    public string Name { get; }

    public Location Location { get; }
}
