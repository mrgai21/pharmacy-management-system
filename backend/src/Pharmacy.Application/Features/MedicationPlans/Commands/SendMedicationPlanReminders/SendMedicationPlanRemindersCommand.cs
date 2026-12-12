using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.MedicationPlans;

namespace Pharmacy.Application.Features.MedicationPlans.Commands.SendMedicationPlanReminders;

/// <summary>
/// Hands a plan's dose times to the WhatsApp bridge, which sends each one when its moment comes. Sending
/// the same plan again is safe: the bridge keys a reminder on its schedule and time, so it answers with
/// the reminder it already holds instead of messaging the patient twice.
/// </summary>
public sealed record SendMedicationPlanRemindersCommand(int PlanId) : ICommand<ReminderDispatchDto>;
