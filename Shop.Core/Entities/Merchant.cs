
namespace Shop.Core.Entities
{
    public class Merchant
    {
        public int MerchantId { get; set; }
        public int UserId { get; set; }

        public string CompanyName { get; set; }

        public string? Description { get; set; }
        public bool IsActive { get; set; }

        public User User { get; set; }

        public ICollection<Product> Products { get; set; }
 
    }
}
