using backend.Model.Input;

namespace backend.Schema.InputTypes
{
    public class ProductInputType : InputObjectType<ProductInput>
    {
        protected override void Configure(IInputObjectTypeDescriptor<ProductInput> descriptor)
        {
            descriptor.Name("ProductInput");
        }
    }
}