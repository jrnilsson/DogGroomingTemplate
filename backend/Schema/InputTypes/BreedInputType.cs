using backend.Model.Input;

namespace backend.Schema.InputTypes
{
    public class BreedInputType : InputObjectType<BreedInput>
    {
        protected override void Configure(IInputObjectTypeDescriptor<BreedInput> descriptor)
        {
            descriptor.Name("BreedInput");
        }
    }
}