namespace backend.Model.Input
{
    public class ServiceInput
    {
        public string? Name { get; set; }
        public int CategoryId { get; set; }
        public int DurationInMinutes { get; set; }
        public decimal Price { get; set; }
    }
}
