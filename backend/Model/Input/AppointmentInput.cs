namespace backend.Model.Input
{
    public class AppointmentInput
    {
        public int PetId { get; set; }
        public int OwnerId { get; set; }
        public int ClientId { get; set; }
        public string Notes { get; set; } = string.Empty;
        public List<int>? ProductIds { get; set; }
        public List<int>? ServiceIds { get; set; }
        public bool? IsCancelled { get; set; } = false;
        public List<int>? TimeSlotIds { get; set; }
    }
}
