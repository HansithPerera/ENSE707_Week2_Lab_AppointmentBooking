namespace AppointmentBooking;

// A structured result object instead of a plain bool. Carries both the outcome
// (success or failure) and a human-readable message explaining why.
public class BookingResult
{
    public bool Success { get; }
    public string Message { get; }

    public BookingResult(bool success, string message)
    {
        Success = success;
        Message = message;
    }
}