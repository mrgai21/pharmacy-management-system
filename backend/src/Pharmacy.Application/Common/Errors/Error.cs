namespace Pharmacy.Application.Common.Errors;

/// <summary>
/// A failure the application layer can return instead of throwing. It carries a stable code, a
/// message safe to show a user, and, for validation, the field-level problems.
/// </summary>
public sealed record Error(
    string Code,
    string Message,
    ErrorType Type,
    IReadOnlyDictionary<string, string[]>? ValidationErrors = null)
{
    public static Error Validation(string field, string message) =>
        new("Validation.Failed", message, ErrorType.Validation,
            new Dictionary<string, string[]> { [field] = [message] });

    public static Error Validation(IReadOnlyDictionary<string, string[]> errors) =>
        new("Validation.Failed", "One or more fields are invalid.", ErrorType.Validation, errors);

    public static Error NotFound(string message) => new("Resource.NotFound", message, ErrorType.NotFound);
    public static Error Conflict(string message) => new("Resource.Conflict", message, ErrorType.Conflict);
    public static Error Unauthorized(string message) => new("Auth.Unauthorized", message, ErrorType.Unauthorized);
    public static Error Forbidden(string message) => new("Auth.Forbidden", message, ErrorType.Forbidden);
    public static Error Failure(string message) => new("General.Failure", message, ErrorType.Failure);
}
