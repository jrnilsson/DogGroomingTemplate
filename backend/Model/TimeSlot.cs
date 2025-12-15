namespace backend.Model
{
    public class TimeSlot
    {
        public int Id { get; set; }
        public DateOnly? Date { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public bool IsEnabled { get; set; }
        public ICollection<AppointmentTimeSlotLink> AppointmentTimeSlotLinks { get; set; } = new List<AppointmentTimeSlotLink>();

    }
}
