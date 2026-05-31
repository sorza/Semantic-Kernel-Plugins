using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace Demo03.Plugins
{
    public class ProductPlugin
    {
        private readonly List<Product> _products =
        [
            new Product(1, "Laptop", true, 10),
            new Product(2, "Smartphone", true, 25),
            new Product(3, "Headphones", false, 0),
            new Product(4, "Monitor", true, 5),
            new Product(5, "Keyboard", true, 15)
        ];

        [KernelFunction("get_products")]
        [Description("Busca uma lista de produtos com seus respectivos estados e quantidades")]
        public async Task<List<Product>> GetProductsAsync()
        {
            await Task.Delay(1); 
            return _products;
        }

        [KernelFunction("get_state")]
        [Description("Busca o estado de um produto específico")]
        public async Task<Product?> GetStateAsync([Description("O id do produto")]int id)
        {
            await Task.Delay(1);
            return _products.FirstOrDefault(p => p.Id == id);
        }

        [KernelFunction("change_state")]
        [Description("Altera as informações de um produto específico")]
        public async Task<Product?> ChnageStateAsync(
            [Description("O código do produto")] int id, 
            [Description("O modelo do produto com os novos dados")]Product model)
        {
            await Task.Delay(1);

            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product is null)
                return null;

            product = new Product(model.Id, model.Title, model.IsActive, model.QuantityOnHand);

            return product;

        }
    }

    public record Product(int Id, string Title, bool IsActive, int QuantityOnHand);
}
