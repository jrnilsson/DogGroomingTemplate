using backend.Model.Input;

namespace backend.Schema.InputTypes
{
    public class PersonInputType : InputObjectType<PersonInput>
    {
        protected override void Configure(IInputObjectTypeDescriptor<PersonInput> descriptor)
        {
            descriptor.Name("PersonInput");
        }
    }
}