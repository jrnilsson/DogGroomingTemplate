namespace backend.Model
{
    public class AppointmentServiceLink
    {
        public Appointment? Appointment { get; set; }
        public int AppointmentId { get; set; }
        public Service? Service { get; set; }
        public int ServiceId { get; set; }
    }
}
