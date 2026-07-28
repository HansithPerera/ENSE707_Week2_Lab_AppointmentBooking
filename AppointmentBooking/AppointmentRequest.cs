namespace AppointmentBooking;

public class AppointmentRequest
{
    public Patient Patient { get; }
    public Doctor Doctor { get; }
    public DateTime RequestedDate { get; }

    public AppointmentRequest(Patient patient, Doctor doctor, DateTime requestedDate)
    {
        Patient = patient ?? throw new ArgumentNullException(nameof(patient));
        Doctor = doctor ?? throw new ArgumentNullException(nameof(doctor));

        // NEW: clinic requires at least one day of notice, so today and past dates are rejected.
        if (requestedDate.Date <= DateTime.Today)
            throw new ArgumentException("Requested appointment date must be at least one day in the future.");

        RequestedDate = requestedDate;
    }
}