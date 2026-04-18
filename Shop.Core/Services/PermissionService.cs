
using Shop.Core.Entities;
using Shop.Core.Enums;
using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IServices;

namespace Shop.Core.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PermissionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task MerchantAuthorizationAsync(int userId,Merchant merchant)
        {
         

            // User cannot be null due to getting the userId from the jwt token
            var user = await _unitOfWork.Users.GetByIdAsync(userId);

            bool isOwner = userId == merchant.UserId;
            bool isAdmin = user.RoleId == (short)UserRole.Admin;

            if (!isOwner && !isAdmin)
                throw new UnauthorizedAccessException();
        
        }

        public void UserAuthorization(int userId, User user)
        {


            bool isOwner = userId == user.UserId;
            bool isAdmin = user.RoleId == (short)UserRole.Admin;

            if (!isOwner && !isAdmin)
                throw new UnauthorizedAccessException();

            return Task.CompletedTask;
        }
    }
}
