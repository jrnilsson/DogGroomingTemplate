namespace backend.Model.Input
{
    public class TimeSlotInput
    {
        public DateOnly? Date { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public bool IsEnabled { get; set; }
    }
}
