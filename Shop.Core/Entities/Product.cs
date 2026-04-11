
namespace Shop.Core.Entities
{
    public class Product
    {

        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public decimal Price { get; set; }

        public ICollection<ProductCategory> ProductCategories { get; set; }


        public ICollection<BasketItem> BasketItems { get; set; }

    }
}
