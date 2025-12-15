namespace backend.Model.Input
{
    public class ProductInput
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
    }
}
