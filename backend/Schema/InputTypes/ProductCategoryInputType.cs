using backend.Model.Input;

namespace backend.Schema.InputTypes
{
    public class ProductCategoryInputType : InputObjectType<ProductCategoryInput>
    {
        protected override void Configure(IInputObjectTypeDescriptor<ProductCategoryInput> descriptor)
        {
            descriptor.Name("ProductCategoryInput");
        }
    }
}