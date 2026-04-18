
namespace Shop.Core.Entities
{
    public class Company
    {
        public int CompanyId { get; set; }

        public int MerchantId { get; set; }

        public string CompanyName { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public Merchant Merchant { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}
