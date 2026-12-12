using Pharmacy.Application.Common.Abstractions;

namespace Pharmacy.Infrastructure.Time;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
