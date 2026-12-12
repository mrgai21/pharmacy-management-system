using System.Reflection;
using Pharmacy.Application.Auditing;
using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Tests;

/// <summary>
/// The activity log is only as good as its labels: a command without an entry in
/// <see cref="AuditLabels"/> would show up as "CreateSomethingCommand" in front of a supervisor. This
/// test fails the build when a new command is added without its Arabic sentence.
/// </summary>
public sealed class AuditLabelsTests
{
    [Fact]
    public void Every_command_has_an_activity_log_label()
    {
        var commands = typeof(ICommand<>).Assembly
            .GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false })
            .Where(type => type.GetInterfaces().Any(candidate =>
                candidate.IsGenericType && candidate.GetGenericTypeDefinition() == typeof(ICommand<>)))
            .Select(type => type.Name)
            .OrderBy(name => name)
            .ToList();

        Assert.NotEmpty(commands);

        var missing = commands.Where(name => !AuditLabels.KnownActions.Contains(name)).ToList();

        Assert.True(
            missing.Count == 0,
            $"Commands without an audit label: {string.Join(", ", missing)}");
    }

    [Fact]
    public void A_known_action_reads_as_a_sentence()
    {
        Assert.True(AuditLabels.TryGet("CreateSaleCommand", out var summary, out var entity));
        Assert.Equal("إتمام عملية بيع", summary);
        Assert.Equal("SalesInvoice", entity);
    }

    [Fact]
    public void An_unknown_action_falls_back_to_its_name()
    {
        Assert.False(AuditLabels.TryGet("SomethingCommand", out var summary, out var entity));
        Assert.Equal("SomethingCommand", summary);
        Assert.Equal("Something", entity);
    }
}
