namespace AppointmentBooking;

public class AppointmentRequest
{
    // All properties read-only after construction. The request is an immutable value object.
    public Patient Patient { get; }
    public Doctor Doctor { get; }
    public DateTime RequestedDate { get; }

    public AppointmentRequest(Patient patient, Doctor doctor, DateTime requestedDate)
    {
        // Null-coalescing throw: reject null patient or doctor immediately at construction.
        // 'nameof' produces the parameter name as a string, so the error message
        // stays accurate even if the parameter is renamed later.
        Patient = patient ?? throw new ArgumentNullException(nameof(patient));
        Doctor = doctor ?? throw new ArgumentNullException(nameof(doctor));

        // Reject dates in the past. Only the Date portion is compared so that
        // requests made later in the same day still count as "today".
        if (requestedDate.Date < DateTime.Today)
            throw new ArgumentException("Requested appointment date cannot be in the past.");

        RequestedDate = requestedDate;
    }
}