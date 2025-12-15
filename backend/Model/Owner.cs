namespace backend.Model
{
    public class Owner
    {
        public int Id { get; set; }
        public Person? Person { get; set; }
        public int PersonId { get; set; }
    }
}
