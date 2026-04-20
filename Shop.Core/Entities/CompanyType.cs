
namespace Shop.Core.Entities
{
    public class CompanyType
    {
        public int CompanyTypeId { get; set; }

        public string CompanyTypeName { get; set; }

        public ICollection<Company> Companies { get; set; }

        public ICollection<MerchantApplication> MerchantApplications { get; set; }
    }
}
