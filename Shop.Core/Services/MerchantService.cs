using Shop.Core.Dtos.Merchant;
using Shop.Core.Entities;
using Shop.Core.Helpers;
using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IServices;

namespace Shop.Core.Services
{
    public class MerchantService : IMerchantService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPermissionService _permissionService;
        public MerchantService(IUnitOfWork unitOfWork, IPermissionService permissionService)
        {
            _unitOfWork = unitOfWork;
            _permissionService = permissionService;
        }

        public async Task<MerchantDto> CreateMerchantAsync(CreateMerchantDto merchantDto)
        {


            if (!await _unitOfWork.Users.DoesUserExistByIdAsync(merchantDto.UserId))
                throw new KeyNotFoundException("User doesn't exist");

            if (await _unitOfWork.Merchants.DoesMerchantExistForUserAsync(merchantDto.UserId))
                throw new InvalidOperationException("User already linked to a merchant");

            var merchant = new Merchant()
            {    
                UserId = merchantDto.UserId,
            };
            await _unitOfWork.Merchants.AddAsync(merchant);

            await _unitOfWork.CompleteAsync();

            return new MerchantDto()
            {
                IsActive = merchant.User.IsActive,
                MerchantId = merchant.MerchantId,
                UserId = merchant.UserId,
                UserName = merchant.User.UserName,
                CompanyName = merchant.Company?.CompanyName ?? "No Company Found",
            };
        }

        public async Task DisableMerchantAsync(int userId,int merchantId)
        {
            var merchant = await _unitOfWork.Merchants.GetByIdAsync(merchantId)
                ?? throw new KeyNotFoundException("Merchant doesn't exist");

             _permissionService.MerchantAuthorizationAsync(userId, merchant);



            if (merchant.User.IsActive == false)
                throw new InvalidOperationException("Merchant is disabled already");




            merchant.User.IsActive = false;

            _unitOfWork.Merchants.Update(merchant);

            await _unitOfWork.CompleteAsync();
        }

        public async Task EnableMerchantAsync(int userId, int merchantId)
        {
            var merchant = await _unitOfWork.Merchants.GetByIdAsync(merchantId)
           ?? throw new KeyNotFoundException("Merchant doesn't exist");

             _permissionService.MerchantAuthorizationAsync(userId, merchant);



            if (merchant.User.IsActive == true)
                throw new InvalidOperationException("Merchant is enabled already");




            merchant.User.IsActive = true;

            _unitOfWork.Merchants.Update(merchant);

            await _unitOfWork.CompleteAsync();
        }

        public async Task<IReadOnlyList<MerchantDto>> GetAllAsync(int page, int pageSize)
        {
            PaginationHelper.Verify(page, pageSize);

            var mechants = await _unitOfWork.Merchants.GetAllAsync(page, pageSize);

            return mechants.Select(m => new MerchantDto()
            {
                MerchantId = m.MerchantId,
                UserId = m.UserId,
                UserName = m.User.UserName,
                CompanyName = m.Company?.CompanyName ?? "No Company Found",
                IsActive = m.User.IsActive,
            }).ToList();
          
        }

        public async Task<MerchantDto?> GetByCompanyNameAsync(string companyName)
        {
            var merchant = await _unitOfWork.Merchants.GetByCompanyNameAsync(companyName) ?? throw new KeyNotFoundException("Merchant doesn't exist");
            if (merchant.User.IsActive == false)
                throw new KeyNotFoundException("Merchant isn't active");

            return new MerchantDto()
            {
                MerchantId = merchant.MerchantId,
                UserId = merchant.UserId,
                CompanyName = merchant.Company?.CompanyName ?? "No Company Found",
                UserName = merchant.User.UserName,
                IsActive=merchant.User.IsActive,
            };
        }

        public async Task<MerchantDto?> GetByEmailAsync(string email)
        {

            var merchant = await _unitOfWork.Merchants.GetByEmailAsync(email)
                ?? throw new KeyNotFoundException("Merchant doesn't exist");



            if (merchant.User.IsActive == false)
                throw new KeyNotFoundException("Merchant isn't active");

            return new MerchantDto()
            {
                MerchantId = merchant.MerchantId,
                UserId = merchant.UserId,
                CompanyName = merchant.Company?.CompanyName ?? "No Company Found",
                UserName = merchant.User.UserName,
                IsActive = merchant.User.IsActive,
            };
        }

        public async Task<MerchantDto?> GetByIdAsync(int merchantId)
        {
            var merchant = await _unitOfWork.Merchants.GetByIdAsync(merchantId)
                ?? throw new KeyNotFoundException("Merchant doesn't exist");



            if (merchant.User.IsActive == false)
                throw new KeyNotFoundException("Merchant isn't active");

            return new MerchantDto()
            {
                MerchantId = merchant.MerchantId,
                UserId = merchant.UserId,
                CompanyName = merchant.Company?.CompanyName ?? "No Company Found",
                UserName = merchant.User.UserName,
                IsActive = merchant.User.IsActive,
            };
        }

        public Task UpdateCompanyNameAsync(UpdateMerchantDto merchantDto)
        {
            throw new NotImplementedException();
        }
    }
}
