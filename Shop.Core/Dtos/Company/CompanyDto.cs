
namespace Shop.Core.Dtos.Company
{
    public class CompanyDto
    {
        public int CompanyId { get; set; }

        public int MerchantId { get; set; }

        public string CompanyName { get; set; } = null!;

        public string? Description { get; set; }

    }
}
