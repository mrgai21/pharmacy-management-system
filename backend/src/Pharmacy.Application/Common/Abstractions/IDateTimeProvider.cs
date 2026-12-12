namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Testable clock. All "now" values in the application come from here.</summary>
public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
