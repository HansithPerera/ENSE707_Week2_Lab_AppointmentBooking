namespace AppointmentBooking;

public class AppointmentBookingService
{
    public BookingResult BookAppointment(AppointmentRequest request)
    {
        if (request == null)
            return new BookingResult(false, "Appointment request is missing. Please provide patient, doctor, and requested date.");

        // NEW: verify the patient has a valid ID before proceeding.
        // This is a defensive check; Patient constructor already enforces it.
        if (string.IsNullOrWhiteSpace(request.Patient.Id))
        {
            return new BookingResult(
                false,
                "Booking cannot proceed because the patient does not have a valid ID. Please check the patient record and try again.");
        }

        if (!request.Doctor.HasAvailableSlot())
        {
            return new BookingResult(
                false,
                $"Appointment cannot be booked because {request.Doctor.FullName} has no available slots. Please choose another doctor or a later date.");
        }

        // NEW: check the doctor has not hit the daily maximum.
        if (!request.Doctor.HasDailyCapacity())
        {
            return new BookingResult(
                false,
                $"Appointment cannot be booked because {request.Doctor.FullName} has reached the daily appointment limit. Please book for another day.");
        }

        request.Doctor.ReserveSlot();

        return new BookingResult(
            true,
            $"Appointment booked successfully for {request.Patient.DisplayName} with {request.Doctor.FullName} on {request.RequestedDate:dd MMM yyyy}.");
    }
}