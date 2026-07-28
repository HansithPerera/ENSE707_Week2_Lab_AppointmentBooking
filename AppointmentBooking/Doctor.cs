namespace AppointmentBooking;

public class Doctor
{
    // Public getters only - external code cannot change these after construction.
    public string Id { get; }
    public string FullName { get; }
    public int AvailableSlots { get; private set; }

    // NEW: maximum number of appointments a doctor can have per day.
    // Read-only so the limit cannot be changed after construction.
    public int MaxDailyAppointments { get; }

    // NEW: how many appointments have been booked for the current day.
    // Only the Doctor class can modify this.
    public int AppointmentsBookedToday { get; private set; }

    public Doctor(string id, string fullName, int availableSlots, int maxDailyAppointments = 10)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Doctor ID is required.");

        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Doctor name is required.");

        if (availableSlots < 0)
            throw new ArgumentException("Available slots cannot be negative.");

        if (maxDailyAppointments <= 0)
            throw new ArgumentException("Maximum daily appointments must be positive.");

        Id = id;
        FullName = fullName;
        AvailableSlots = availableSlots;
        MaxDailyAppointments = maxDailyAppointments;
        AppointmentsBookedToday = 0;
    }

    public bool HasAvailableSlot()
    {
        return AvailableSlots > 0;
    }

    // NEW: checks whether the doctor has capacity for one more appointment today.
    public bool HasDailyCapacity()
    {
        return AppointmentsBookedToday < MaxDailyAppointments;
    }

    public void ReserveSlot()
    {
        if (!HasAvailableSlot())
            throw new InvalidOperationException("No appointment slots are available.");

        if (!HasDailyCapacity())
            throw new InvalidOperationException("Doctor has reached the maximum daily appointment limit.");

        AvailableSlots--;
        AppointmentsBookedToday++;
    }
}