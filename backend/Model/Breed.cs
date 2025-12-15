namespace backend.Model
{
    public class Breed
    {
        public int Id { get; set; }
        public string? Name { get; set; } = string.Empty;
        public Animal? Animal { get; set; }
        public int AnimalId { get; set; }
    }
}
