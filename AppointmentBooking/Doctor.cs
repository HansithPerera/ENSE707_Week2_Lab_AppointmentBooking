namespace AppointmentBooking;

public class Doctor
{
    // Public getters only - external code cannot change these after construction.
    // AvailableSlots has a private setter so only the Doctor class itself can update it.
    public string Id { get; }
    public string FullName { get; }
    public int AvailableSlots { get; private set; }

    // Constructor validates all inputs. If any input is invalid, the object is never created,
    // so the rest of the system can trust that any Doctor instance is in a valid state.
    public Doctor(string id, string fullName, int availableSlots)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Doctor ID is required.");

        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Doctor name is required.");

        if (availableSlots < 0)
            throw new ArgumentException("Available slots cannot be negative.");

        Id = id;
        FullName = fullName;
        AvailableSlots = availableSlots;
    }

    // Encapsulates the rule "does this doctor have any slots?" in one place.
    // Callers don't need to know the internal detail (that it's a count > 0).
    public bool HasAvailableSlot()
    {
        return AvailableSlots > 0;
    }

    // Encapsulates the rule for reserving a slot. Refuses to decrement below zero
    // by throwing a clear exception. Only this method can change AvailableSlots.
    public void ReserveSlot()
    {
        if (!HasAvailableSlot())
            throw new InvalidOperationException("No appointment slots are available.");

        AvailableSlots--;
    }
}