
namespace Shop.Core.Entities
{
    public class Merchant
    {
        public int MerchantId { get; set; }
        public int UserId { get; set; }

        public int CompanyId { get; set; }
        public User User { get; set; }

        public Company Company { get; set; }

    }
}
