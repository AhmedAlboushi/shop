
using Shop.Core.Entities;

namespace Shop.Core.Dtos.Merchant
{
    public class MerchantDto
    {
        public int MerchantId { get; set; }
        public int UserId { get; set; }

        public string UserName { get; set; }

        public string CompanyName { get; set; }

        public bool IsActive { get; set; }


    }
}
