namespace Template.Worker.Settings;

public sealed class CleanupPolicySetting : IValidatableObject
{
    [Required]
    public string Name { get; set; } = default!;

    [Required]
    public string Directory { get; set; } = default!;

    [Range(0, 3650)]
    public int RetainDays { get; set; }

    public IReadOnlyList<string> Extensions { get; set; } = [];

    [Range(0, 32)]
    public int MaxDepth { get; set; }

    [Range(0, Int64.MaxValue)]
    public long? MinSize { get; set; }

    [Range(0, Int64.MaxValue)]
    public long? MaxSize { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            yield return new ValidationResult($"Cleanup policy name contains invalid characters. name=[{Name}]", [nameof(Name)]);
        }

        if (MinSize > MaxSize)
        {
            yield return new ValidationResult($"Cleanup policy size range is invalid. name=[{Name}]", [nameof(MinSize), nameof(MaxSize)]);
        }
    }
}
