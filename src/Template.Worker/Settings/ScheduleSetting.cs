namespace Template.Worker.Settings;

using Mofucat.JobScheduler;

public sealed class ScheduleSetting
{
    [Required]
    public string Name { get; set; } = default!;

    [Required]
    public string Cron { get; set; } = default!;

    [Required]
    public string Action { get; set; } = default!;

    public IReadOnlyList<string> Arguments { get; set; } = [];

    public MisfirePolicy Misfire { get; set; } = MisfirePolicy.Skip;

    [Range(0, Int32.MaxValue)]
    public int MaxCatchUp { get; set; }
}
