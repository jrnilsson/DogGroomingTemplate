using backend.Model.Input;

namespace backend.Schema.InputTypes
{
    public class ServiceCategoryInputType : InputObjectType<ServiceCategoryInput>
    {
        protected override void Configure(IInputObjectTypeDescriptor<ServiceCategoryInput> descriptor)
        {
            descriptor.Name("ServiceCategoryInput");
        }
    }
}