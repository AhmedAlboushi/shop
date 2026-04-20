
using Shop.Core.Entities;
using Shop.Core.Enums;
using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IServices;
using System.Threading.Tasks;

namespace Shop.Core.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PermissionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task CompanyAuthorizationAsync(int requestUserId, Company company)
        {

            var merchant = await _unitOfWork.Merchants.GetByIdAsync(company.MerchantId);


            bool isOwner = requestUserId == merchant.UserId;
            bool isAdmin = merchant.User.RoleId == (short)UserRole.Admin;

            if (!isOwner && !isAdmin)
                throw new UnauthorizedAccessException();
        }

        public void MerchantAuthorizationAsync(int requestUserId, Merchant merchant)
        {


            bool isOwner = requestUserId == merchant.UserId;
            bool isAdmin = merchant.User.RoleId == (short)UserRole.Admin;

            if (!isOwner && !isAdmin)
                throw new UnauthorizedAccessException();

        }

        public void UserAuthorization(int requestUserId, User user)
        {


            bool isOwner = requestUserId == user.UserId;
            bool isAdmin = user.RoleId == (short)UserRole.Admin;

            if (!isOwner && !isAdmin)
                throw new UnauthorizedAccessException();

        }

        public async Task MerchantApplicationAuthorizationAsync(int requestUserId,MerchantApplication merchantApplication)
        {
            bool isOwner = requestUserId == merchantApplication.UserId;

            if (isOwner)
                return;

            var user = await _unitOfWork.Users.GetByIdAsync(requestUserId);

            bool isAdmin = user.RoleId == (short)UserRole.Admin;

            if(!isAdmin)
                throw new UnauthorizedAccessException();


        }
    }
}
