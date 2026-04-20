using Shop.Core.Enums;

namespace Shop.Core.Entities
{
    public class MerchantApplication
    {
        public int MerchantApplicationId { get; set; }

        public int UserId { get; set; }

        public int CompanyTypeId { get; set; }
        public string CompanyName { get; set; }

        public string Description { get; set; }

        public ApplicationStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public CompanyType CompanyType { get; set; }


    }
}
