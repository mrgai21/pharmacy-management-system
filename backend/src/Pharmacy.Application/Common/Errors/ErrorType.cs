namespace Pharmacy.Application.Common.Errors;

/// <summary>Category of a failure, mapped to an HTTP status code by the API layer.</summary>
public enum ErrorType
{
    Failure = 0,
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    Unauthorized = 4,
    Forbidden = 5
}
