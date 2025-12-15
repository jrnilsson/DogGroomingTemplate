namespace backend.Model
{
    public class Pet
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public Breed? Breed { get; set; }
        public int BreedId { get; set; }
        public Owner? Owner { get; set; }
        public int OwnerId { get; set; }

    }
}
