using Shop.Core.Enums;

namespace Shop.Core.Dtos.MerchantApplication
{
    public class MerchantApplicationDto
    {
        public int MerchantApplicationId { get; set; }

        public int UserId { get; set; }

        public string CompanyTypeName { get; set; }
        public string CompanyName { get; set; }

        public string Description { get; set; }

        public ApplicationStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
