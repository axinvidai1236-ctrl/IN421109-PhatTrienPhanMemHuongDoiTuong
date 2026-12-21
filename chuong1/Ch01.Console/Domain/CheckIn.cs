namespace EduHub.Ch01.Domain;

public static class CheckInMethod
{
    public const string Manual = "Manual";
    public const string QrCode = "QrCode";
}

public class CheckIn
{
    public Guid Id { get; private set; }
    public Guid RegistrationId { get; private set; }
    public DateTime CheckedInAt { get; private set; }
    public string Method { get; private set; }

    private CheckIn(Guid registrationId, string method)
    {
        Id = Guid.NewGuid();
        RegistrationId = registrationId;
        CheckedInAt = DateTime.UtcNow;
        Method = method;
    }

    public static CheckIn Create(Registration registration, string method = CheckInMethod.Manual)
    {
        ArgumentNullException.ThrowIfNull(registration);

        if (registration.Status != RegistrationStatus.Confirmed)
            throw new InvalidOperationException($"Không thể check-in khi phiếu đang ở trạng thái {registration.Status}.");

        if (method is not (CheckInMethod.Manual or CheckInMethod.QrCode))
            throw new ArgumentException($"Phương thức check-in không hợp lệ: {method}.", nameof(method));

        return new CheckIn(registration.Id, method);
    }

    public string Summary() => $"Check-in lúc {CheckedInAt:HH:mm:ss} UTC ({Method}) - Phiếu {RegistrationId.ToString()[..8]}";
}
