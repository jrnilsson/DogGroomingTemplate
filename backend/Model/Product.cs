namespace backend.Model
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public ProductCategory? Category { get; set; }
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
        public ICollection<AppointmentProductLink> AppointmentProductLinks { get; set; } = new List<AppointmentProductLink>();

    }
}
