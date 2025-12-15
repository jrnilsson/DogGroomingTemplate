namespace backend.Model
{
    public class AppointmentProductLink
    {
        public Appointment? Appointment { get; set; }
        public int AppointmentId { get; set; }
        public Product? Product { get; set; }
        public int ProductId { get; set; }
    }
}
