namespace backend.Model
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateTime Created { get; set; } = DateTime.Now;
        public Pet? Pet { get; set; }
        public int PetId { get; set; }
        public Owner? Owner { get; set; }
        public int OwnerId { get; set; }
        public Client? Client { get; set; }
        public int ClientId { get; set; }
        public string Notes { get; set; } = string.Empty;
        public ICollection<AppointmentProductLink> AppointmentProductLinks { get; set; } = new List<AppointmentProductLink>();
        public ICollection<AppointmentServiceLink> AppointmentServiceLinks { get; set; } = new List<AppointmentServiceLink>();
        public bool? IsCancelled { get; set; } = false;
        public ICollection<AppointmentTimeSlotLink> AppointmentTimeSlotLinks { get; set; } = new List<AppointmentTimeSlotLink>();
    }
}
