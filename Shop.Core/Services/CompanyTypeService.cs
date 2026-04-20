using Shop.Core.Entities;
using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IServices;
using Microsoft.Extensions.Caching.Memory;
namespace Shop.Core.Services
{
    public class CompanyTypeService : ICompanyTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _cache;
        public CompanyTypeService(IUnitOfWork unitOfWork,IMemoryCache cache)
        {
            _unitOfWork = unitOfWork;
            _cache = cache;
        }        
          public async Task<IReadOnlyCollection<CompanyType>> GetAllAsync()
        {
            if (_cache.TryGetValue("company_types", out IReadOnlyCollection<CompanyType> cached))
                return cached;

            var data = await _unitOfWork.CompanyTypes
                .GetAllAsync();

            _cache.Set("company_types", data, TimeSpan.FromHours(3));

            return data;
        }
        

        public async Task<CompanyType?> GetByIdAsync(int companyTypeId)
        {
            var cachedList = await GetAllAsync();

            return cachedList
                .FirstOrDefault(ct => ct.CompanyTypeId == companyTypeId);
        }

        public async Task<string?> GetTypeNameByIdAsync(int companyTypeId)
        {
            var cachedList = await GetAllAsync();


            return cachedList
                .FirstOrDefault(ct => ct.CompanyTypeId == companyTypeId)
                ?.CompanyTypeName;
        }
    }
}
