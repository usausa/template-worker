namespace Template.Worker.Settings;

using Microsoft.Extensions.Options;

public sealed class WorkerSetting : IValidatableObject
{
    [ValidateEnumeratedItems]
    public IReadOnlyList<ScheduleSetting> Schedules { get; set; } = [];

    [Required]
    [ValidateObjectMembers]
    public CleanupSetting Cleanup { get; set; } = default!;

    [Required]
    [ValidateObjectMembers]
    public HistorySetting History { get; set; } = default!;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var schedule in Schedules)
        {
            if (!String.IsNullOrEmpty(schedule.Name) && !names.Add(schedule.Name))
            {
                yield return new ValidationResult($"Schedule name is duplicated. name=[{schedule.Name}]", [nameof(Schedules)]);
            }
        }
    }
}
