using Shop.Core.Entities;

namespace Shop.Core.Interfaces.IServices
{
    public interface IPermissionService
    {
        public Task MerchantAuthorizationAsync(int userId, Merchant merchant);

        public void UserAuthorization(int userId, User user);

        public Task CompanyAuthorizationAsync(int userId, Company company);


    }
}
