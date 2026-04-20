

using Shop.Core.Dtos.MerchantApplication;
using Shop.Core.Entities;
using Shop.Core.Enums;
using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IServices;

namespace Shop.Core.Services
{
    public class MerchantApplicationService : IMerchantApplicationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICompanyTypeService _companyTypeService;
        private readonly IPermissionService _permissionService;
        public MerchantApplicationService(IUnitOfWork unitOfWork,ICompanyTypeService companyTypeService, IPermissionService permissionService)
        {
            _unitOfWork = unitOfWork;
            _companyTypeService = companyTypeService;
            _permissionService = permissionService;
        }

        public async Task<MerchantApplicationDto> CreateMerchantApplicationAsync(int userId, CreateMerchantApplicationDto merchantApplicationDto)
        {
            if (await _unitOfWork.MerchantApplications.DoesActiveApplicationExistAsync(userId))
                throw new InvalidOperationException("You already have an on going application");

            var merchantApplication = new MerchantApplication()
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                CompanyName = merchantApplicationDto.CompanyName,
                CompanyTypeId = merchantApplicationDto.CompanyTypeId,
                Description = merchantApplicationDto.Description,
                Status = ApplicationStatus.Pending,
                
            };

            await _unitOfWork.MerchantApplications.AddAsync(merchantApplication);

            await _unitOfWork.CompleteAsync();


            return new MerchantApplicationDto()
            {
                MerchantApplicationId = merchantApplication.MerchantApplicationId,
                UserId = merchantApplication.UserId,
                CompanyName = merchantApplication.CompanyName,
                Description = merchantApplication.Description,
                Status = ApplicationStatus.Pending,
                CreatedAt = merchantApplication.CreatedAt,
                CompanyTypeName = await _companyTypeService.GetTypeNameByIdAsync(userId),

            };
        }

        public async Task ApproveApplication(int merchantApplicationId)
        {
          var merchantApplication = await _unitOfWork.MerchantApplications.GetByIdAsync(merchantApplicationId);

            if (merchantApplication == null)
                throw new KeyNotFoundException("Application doesn't exist");

            if (merchantApplication.Status == ApplicationStatus.Approved ||
                merchantApplication.Status == ApplicationStatus.Rejected)
                throw new InvalidOperationException("Application has been already approved/rejected");

            merchantApplication.Status = ApplicationStatus.Approved;

            await _unitOfWork.CompleteAsync();



        }

        public async Task<IReadOnlyList<MerchantApplicationDto>> GetAllApprovedAsync(int page, int pageSize)
        {
            var merchantApplications = await _unitOfWork.MerchantApplications
                .GetAllApprovedAsync(page, pageSize);

            var companyTypes = await _companyTypeService.GetAllAsync();

            return merchantApplications.Select(ma => new MerchantApplicationDto
            {
                MerchantApplicationId = ma.MerchantApplicationId,
                UserId = ma.UserId,
                CompanyName = ma.CompanyName,
                CompanyTypeName = companyTypes
                 .First(ct => ct.CompanyTypeId == ma.CompanyTypeId)
                 .CompanyTypeName,
                Status = ma.Status,
                Description = ma.Description,
                CreatedAt = ma.CreatedAt,

            }).ToList();
        }

        public async Task<IReadOnlyList<MerchantApplicationDto>> GetAllAsync(int page, int pageSize)
        {
            var merchantApplications = await _unitOfWork.MerchantApplications
             .GetAllAsync(page, pageSize);

            var companyTypes = await _companyTypeService.GetAllAsync();

            return merchantApplications.Select(ma => new MerchantApplicationDto
            {
                MerchantApplicationId = ma.MerchantApplicationId,
                UserId = ma.UserId,
                CompanyName = ma.CompanyName,
                CompanyTypeName = companyTypes
                .First(ct => ct.CompanyTypeId == ma.CompanyTypeId)
                .CompanyTypeName,
                Status = ma.Status,
                Description = ma.Description,
                CreatedAt = ma.CreatedAt,

            }).ToList();
        }

        public async Task<IReadOnlyList<MerchantApplicationDto>> GetAllPendingAsync(int page, int pageSize)
        {
            var merchantApplications = await _unitOfWork.MerchantApplications
             .GetAllPendingAsync(page, pageSize);

            var companyTypes = await _companyTypeService.GetAllAsync();

            return merchantApplications.Select(ma => new MerchantApplicationDto
            {
                MerchantApplicationId = ma.MerchantApplicationId,
                UserId = ma.UserId,
                CompanyName = ma.CompanyName,
                CompanyTypeName = companyTypes
             .First(ct => ct.CompanyTypeId == ma.CompanyTypeId)
             .CompanyTypeName,
                Status = ma.Status,
                Description = ma.Description,
                CreatedAt = ma.CreatedAt,

            }).ToList();
        }

        public async Task<IReadOnlyList<MerchantApplicationDto>> GetAllRejectedAsync(int page, int pageSize)
        {
            var merchantApplications = await _unitOfWork.MerchantApplications
             .GetAllRejectedAsync(page, pageSize);

            var companyTypes = await _companyTypeService.GetAllAsync();

            return merchantApplications.Select(ma => new MerchantApplicationDto
            {
                MerchantApplicationId = ma.MerchantApplicationId,
                UserId = ma.UserId,
                CompanyName = ma.CompanyName,
                CompanyTypeName = companyTypes
                    .First(ct => ct.CompanyTypeId == ma.CompanyTypeId)
                    .CompanyTypeName,
                Status = ma.Status,
                Description = ma.Description,
                CreatedAt = ma.CreatedAt,

            }).ToList();
        }

        public async Task<MerchantApplicationDto?> GetByIdAsync(int userId, int merchantApplicationId)
        {
            var merchantApplication = await _unitOfWork.MerchantApplications
                .GetByIdAsync(merchantApplicationId);

            if (merchantApplication == null)
                throw new KeyNotFoundException("Application doesn't exist");


           await _permissionService.MerchantApplicationAuthorizationAsync(userId, merchantApplication);

            var companyTypes = await _companyTypeService.GetAllAsync();

            return new MerchantApplicationDto()
            {
                MerchantApplicationId = merchantApplication.MerchantApplicationId,
                UserId = merchantApplication.UserId,
                CompanyName = merchantApplication.CompanyName,
                CompanyTypeName = companyTypes
                    .First(ct => ct.CompanyTypeId == merchantApplication.CompanyTypeId)
                    .CompanyTypeName,
                Status = merchantApplication.Status,
                Description = merchantApplication.Description,
                CreatedAt = merchantApplication.CreatedAt,
            };
        }

        public async Task<MerchantApplicationDto?> GetByUserIdAsync(int requestUserId, int userId)
        {
            var merchantApplication = await _unitOfWork.MerchantApplications
                       .GetByUserIdAsync(userId);

            if (merchantApplication == null)
                throw new KeyNotFoundException("Application doesn't exist");


            await _permissionService.MerchantApplicationAuthorizationAsync(userId, merchantApplication);

            var companyTypes = await _companyTypeService.GetAllAsync();

            return new MerchantApplicationDto()
            {
                MerchantApplicationId = merchantApplication.MerchantApplicationId,
                UserId = merchantApplication.UserId,
                CompanyName = merchantApplication.CompanyName,
                CompanyTypeName = companyTypes
                    .First(ct => ct.CompanyTypeId == merchantApplication.CompanyTypeId)
                    .CompanyTypeName,
                Status = merchantApplication.Status,
                Description = merchantApplication.Description,
                CreatedAt = merchantApplication.CreatedAt,
            };
        }

        public async Task RejectApplication(int merchantId)
        {
            var merchantApplication = await _unitOfWork.MerchantApplications.GetByIdAsync(merchantId);

            if (merchantApplication == null)
                throw new KeyNotFoundException("Application doesn't exist");

            if (merchantApplication.Status == ApplicationStatus.Approved ||
                merchantApplication.Status == ApplicationStatus.Rejected)
                throw new InvalidOperationException("Application has been already approved/rejected");

            merchantApplication.Status = ApplicationStatus.Rejected;

            await _unitOfWork.CompleteAsync();
        }
    }
}
