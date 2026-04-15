
namespace Shop.Core.Entities
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        public bool IsActive { get; set; }

        public ICollection<ProductCategory> ProductCategories { get; set; }
    }
}
