using backend.Model.Input;

namespace backend.Schema.InputTypes
{
    public class PetInputType : InputObjectType<PetInput>
    {
        protected override void Configure(IInputObjectTypeDescriptor<PetInput> descriptor)
        {
            descriptor.Name("PetInput");
        }
    }
}