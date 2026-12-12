namespace PharmacyBridge.Contracts;

public sealed record ReminderResponse(
    int Id,
    string PatientName,
    string MedicineName,
    string Dose,
    DateTime NextReminderTime,
    string Status);
