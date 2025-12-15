using backend.Model.Input;

namespace backend.Schema.InputTypes
{
    public class TimeSlotInputType : InputObjectType<TimeSlotInput>
    {
        protected override void Configure(IInputObjectTypeDescriptor<TimeSlotInput> descriptor)
        {
            descriptor.Name("TimeSlotInput");
            descriptor.Field(f => f.Date).Type<DateType>();
            descriptor.Field(f => f.StartTime).Type<TimeSpanType>();
            descriptor.Field(f => f.EndTime).Type<TimeSpanType>();
        }
    }
}