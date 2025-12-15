using backend.Model.Input;

namespace backend.Schema.InputTypes
{
    public class AnimalInputType : InputObjectType<AnimalInput>
    {
        protected override void Configure(IInputObjectTypeDescriptor<AnimalInput> descriptor)
        {
            descriptor.Name("AnimalInput");
        }
    }
}