namespace SharedKernel;

public sealed record ValidationError : Error
{
    public const string ValidationCode = "Validation.General";
    public const string ValidationDescription = "One or more validation errors occurred.";

    public ValidationError(IReadOnlyCollection<Error> errors)
        : base(ValidationCode, ValidationDescription)
    {
        ArgumentNullException.ThrowIfNull(errors);

        if (errors.Count == 0)
        {
            throw new ArgumentException("Validation errors collection cannot be empty.", nameof(errors));
        }

        Errors = [.. errors];
    }

    public IReadOnlyCollection<Error> Errors { get; }

    public static ValidationError Create(IEnumerable<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);

        return new([.. errors]);
    }
}
