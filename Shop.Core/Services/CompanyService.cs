
using Shop.Core.Dtos.Company;
using Shop.Core.Entities;
using Shop.Core.Helpers;
using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IServices;
using System.ComponentModel.Design;

namespace Shop.Core.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPermissionService _permissionService;
        public CompanyService(IUnitOfWork unitOfWork, IPermissionService permissionService)
        {
            _unitOfWork = unitOfWork;
            _permissionService = permissionService;
        }

        public async Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto companyDto)
        {
            if(!await _unitOfWork.Merchants.DoesMerchantExistAsync(companyDto.MerchantId))
                throw new KeyNotFoundException("Merchant doesn't exist");

            if (await _unitOfWork.Companies.DoesCompanyNameExistAsync(companyDto.CompanyName))
                throw new InvalidOperationException("Company name already exists");

            if (await _unitOfWork.Companies.DoesMerchantHaveCompanyAsync(companyDto.MerchantId))
                throw new InvalidOperationException("Merchant already connected to a company");

            var company = new Company()
            {
                CompanyName = companyDto.CompanyName,
                Description = companyDto.Description,
                MerchantId = companyDto.MerchantId,
                IsActive = true,

            };
            await _unitOfWork.Companies.AddAsync(company);

            await _unitOfWork.CompleteAsync();



            return new CompanyDto
            {
                CompanyName = company.CompanyName,
                CompanyId = company.CompanyId,
                Description = company.Description,
                MerchantId = company.MerchantId,
            };
        }

        public async Task<IReadOnlyList<CompanyDto>> GetAllAsync(int page, int pageSize)
        {
            PaginationHelper.Verify(page, pageSize);

            var companies = await _unitOfWork.Companies.GetAllAsync(page, pageSize);

            return companies.Select(c => new CompanyDto()
            {
                CompanyId = c.CompanyId,
                CompanyName= c.CompanyName,
                Description= c.Description,
                MerchantId= c.MerchantId,
            }).ToList();
        }

        public async Task<CompanyDto?> GetByCompanyNameAsync(string companyName)
        {
            var company = await _unitOfWork.Companies.GetByCompanyNameAsync(companyName);

            if(company == null)
                throw new KeyNotFoundException("Company doesn't exist");

            if (company.IsActive == false)
                throw new KeyNotFoundException("Company isn't active");

            return new CompanyDto()
            {
                CompanyId= company.CompanyId,
                CompanyName= company.CompanyName,
                Description= company.Description,
                MerchantId= company.MerchantId,
            };
        }

        public async Task<CompanyDto?> GetByIdAsync(int companyId)
        {
            var company = await _unitOfWork.Companies.GetByIdAsync(companyId)
                ?? throw new KeyNotFoundException("Company doesn't exist");


            if (company.IsActive == false)
                throw new InvalidOperationException("Company isn't active");

            return new CompanyDto()
            {
                CompanyId = company.CompanyId,
                CompanyName = company.CompanyName,
                Description = company.Description,
                MerchantId = company.MerchantId,
            };
        }

        public async Task<CompanyDto?> GetByMerchantIdAsync(int merchantId)
        {
            var company = await _unitOfWork.Companies.GetByMerchantIdAsync(merchantId)
                ?? throw new KeyNotFoundException("Company doesn't exist");

            if (company.IsActive == false)
                throw new InvalidOperationException("Company isn't active");

            return new CompanyDto()
            {
                CompanyId = company.CompanyId,
                CompanyName = company.CompanyName,
                Description = company.Description,
                MerchantId = company.MerchantId,
            };
        }

        public async Task UpdateCompanyAsync(int userId,int companyId,UpdateCompanyDto companyDto)
        {
            var company = await _unitOfWork.Companies.GetByIdAsync(companyId);

            if(company == null)
                throw new KeyNotFoundException("Company doesn't exist");

            if(company.IsActive == false)
                throw new KeyNotFoundException("Company isn't active");


            await _permissionService.CompanyAuthorizationAsync(userId, company);

            company.CompanyName = companyDto.CompanyName;
            company.Description = companyDto.Description;
            company.IsActive = companyDto.IsActive;


            _unitOfWork.Companies.Update(company);

            await _unitOfWork.CompleteAsync();
        }
    }
}
