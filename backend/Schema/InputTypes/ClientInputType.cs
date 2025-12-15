using backend.Model.Input;

namespace backend.Schema.InputTypes
{
    public class ClientInputType : InputObjectType<ClientInput>
    {
        protected override void Configure(IInputObjectTypeDescriptor<ClientInput> descriptor)
        {
            descriptor.Name("ClientInput");
        }
    }
}