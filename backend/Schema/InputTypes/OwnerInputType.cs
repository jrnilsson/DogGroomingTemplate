using backend.Model.Input;

namespace backend.Schema.InputTypes
{
    public class OwnerInputType : InputObjectType<OwnerInput>
    {
        protected override void Configure(IInputObjectTypeDescriptor<OwnerInput> descriptor)
        {
            descriptor.Name("OwnerInput");
        }
    }
}