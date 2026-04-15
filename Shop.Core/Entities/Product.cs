
namespace Shop.Core.Entities
{
    public class Product
    {

        public int ProductId { get; set; }

        public int MerchantId { get; set; }
        public string ProductName { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; }  

        public bool IsDeleted { get; set; }
        public Merchant Merchant { get; set; }
        public ICollection<ProductCategory> ProductCategories { get; set; }
 

    }
}
