namespace backend.Model
{
    public class AppointmentTimeSlotLink
    {
        public Appointment? Appointment { get; set; }
        public int AppointmentId { get; set; }
        public TimeSlot? TimeSlot { get; set; }
        public int TimeSlotId { get; set; }
    }
}
