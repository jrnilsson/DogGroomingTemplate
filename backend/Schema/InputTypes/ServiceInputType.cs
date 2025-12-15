using backend.Model.Input;

namespace backend.Schema.InputTypes
{
    public class ServiceInputType : InputObjectType<ServiceInput>
    {
        protected override void Configure(IInputObjectTypeDescriptor<ServiceInput> descriptor)
        {
            descriptor.Name("ServiceInput");
        }
    }
}