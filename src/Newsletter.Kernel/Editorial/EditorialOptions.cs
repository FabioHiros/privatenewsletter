namespace Newsletter.Kernel.Editorial;

public sealed class EditorialOptions
{
    public const string SectionName = "Editorial";

    public string Language { get; set; } = "English";

    public string TimeZone { get; set; } = "UTC";
}
