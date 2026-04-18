
using System.ComponentModel.DataAnnotations;

namespace Shop.Core.Dtos.Company
{
    public class UpdateCompanyDto
    {
        [Required]
        [StringLength(50)]
        public string CompanyName { get; set; }
        [StringLength(500)]

        public string? Description { get; set; }

        public bool IsActive { get; set; }

    }
}
