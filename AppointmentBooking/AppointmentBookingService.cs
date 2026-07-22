namespace AppointmentBooking;

public class AppointmentBookingService
{
    // The BookingService is now a thin coordinator. All the rules about
    // slots and validity live in Doctor and AppointmentRequest.
    public BookingResult BookAppointment(AppointmentRequest request)
    {
        // Defensive null check even though AppointmentRequest's constructor
        // validates its inputs - the request object itself could still be null.
        if (request == null)
            return new BookingResult(false, "Appointment request is missing.");

        // Delegate the "does this doctor have a slot?" check to the Doctor class.
        if (!request.Doctor.HasAvailableSlot())
        {
            return new BookingResult(
                false,
                $"Appointment cannot be booked because {request.Doctor.FullName} has no available slots.");
        }

        // Delegate the actual slot reservation to the Doctor class.
        // Doctor.ReserveSlot() enforces the rules internally.
        request.Doctor.ReserveSlot();

        // On success, build a friendly message using the patient's display name
        // (preferred name if set, legal name otherwise).
        return new BookingResult(
            true,
            $"Appointment booked successfully for {request.Patient.DisplayName} with {request.Doctor.FullName}.");
    }
}