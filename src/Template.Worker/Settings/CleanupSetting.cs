namespace Template.Worker.Settings;

using Microsoft.Extensions.Options;

public sealed class CleanupSetting : IValidatableObject
{
    [Range(1, Int32.MaxValue)]
    public int MaxFiles { get; set; }

    [Range(1, 86400)]
    public int MaxSeconds { get; set; }

    [ValidateEnumeratedItems]
    public IReadOnlyList<CleanupPolicySetting> Policies { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var policy in Policies)
        {
            if (!String.IsNullOrEmpty(policy.Name) && !names.Add(policy.Name))
            {
                yield return new ValidationResult($"Cleanup policy name is duplicated. name=[{policy.Name}]", [nameof(Policies)]);
            }
        }
    }
}
