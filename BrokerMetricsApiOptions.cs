using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

public class BrokerMetricsApiOptions
{
    [Required]
    public string? AllowedHosts { get; init; }

    [Required]
    [NotNull]
    public List<string>? AllowedOrigins { get; init; }

    [Required, ValidateObject]
    [NotNull]
    public ConnectionStrings? ConnectionStrings { get; init; }

    [Required]
    [NotNull]
    public string? Syncfusion { get; init; }
}

[ExcludeFromCodeCoverage]
public class ConnectionStrings
{
    [Required]
    [NotNull]
    public string? Database { get; init; }
    //[Required]
    //[NotNull]
    //public string? Storage { get; init; }
}

[ExcludeFromCodeCoverage]
public class ValidateObjectAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
            return new ValidationResult(string.Format("Validation for {0} failed!", validationContext.DisplayName));

        var results = new List<ValidationResult>();
        var context = new ValidationContext(value, null, null);

        _ = Validator.TryValidateObject(value, context, results, true);

        if (results.Count != 0)
        {
            var compositeResults = new CompositeValidationResult(string.Format("Validation for {0} failed!", validationContext.DisplayName));
            results.ForEach(compositeResults.AddResult);

            return compositeResults;
        }

        return ValidationResult.Success!;
    }
}
[ExcludeFromCodeCoverage]
public class CompositeValidationResult : ValidationResult
{
    private readonly List<ValidationResult> _results = new();

    public IEnumerable<ValidationResult> Results => _results;

    public CompositeValidationResult(string errorMessage) : base(errorMessage) { }
    public CompositeValidationResult(string errorMessage, IEnumerable<string> memberNames) : base(errorMessage, memberNames) { }
    protected CompositeValidationResult(ValidationResult validationResult) : base(validationResult) { }

    public void AddResult(ValidationResult validationResult) => _results.Add(validationResult);
}
