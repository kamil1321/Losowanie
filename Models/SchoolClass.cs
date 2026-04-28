namespace SystemLosowaniaOsob.Models;

public sealed class SchoolClass
{
    public required string Name { get; set; }

    public List<string> Students { get; set; } = [];
}

