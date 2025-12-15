namespace backend.Model
{
    public class Service
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public ServiceCategory? Category { get; set; }
        public int CategoryId { get; set; }
        public int DurationInMinutes { get; set; }
        public decimal Price { get; set; }
        public ICollection<AppointmentServiceLink> AppointmentServiceLinks { get; set; } = new List<AppointmentServiceLink>();
    }
}
