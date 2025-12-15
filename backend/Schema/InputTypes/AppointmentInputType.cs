using backend.Model.Input;

namespace backend.Schema.InputTypes
{
    public class AppointmentInputType : InputObjectType<AppointmentInput>
    {
        protected override void Configure(IInputObjectTypeDescriptor<AppointmentInput> descriptor)
        {
            descriptor.Name("AppointmentInput");
            // Configure DateTime fields to use proper DateTime scalar type
        }
    }
}