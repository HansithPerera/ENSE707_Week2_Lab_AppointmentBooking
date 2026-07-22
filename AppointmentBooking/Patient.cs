namespace AppointmentBooking;

public class Patient
{
    // Legal name is what appears on official records (passport, medical records).
    // Preferred name is what the patient wants to be called (chosen name, nickname,
    // culturally-preferred name). Both are read-only after construction.
    public string Id { get; }
    public string LegalName { get; }
    public string PreferredName { get; }

    // DisplayName picks the right name for user-facing messages.
    // If a preferred name exists, use it; otherwise fall back to legal name.
    public string DisplayName
    {
        get
        {
            if (string.IsNullOrWhiteSpace(PreferredName))
                return LegalName;

            return PreferredName;
        }
    }

    // Constructor validates required fields. PreferredName is optional.
    public Patient(string id, string legalName, string preferredName = "")
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Patient ID is required.");

        if (string.IsNullOrWhiteSpace(legalName))
            throw new ArgumentException("Legal name is required.");

        Id = id;
        LegalName = legalName;
        PreferredName = preferredName;
    }
}