namespace Template.Worker.Settings;

public sealed class HistorySetting
{
    [Required]
    public string Directory { get; set; } = default!;
}
