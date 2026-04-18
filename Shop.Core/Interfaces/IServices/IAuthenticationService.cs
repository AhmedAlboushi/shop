
using Shop.Core.Dtos.Auth;

namespace Shop.Core.Interfaces.IServices
{
    public interface IAuthenticationService
    {

        public Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto request);
        public Task<LoginResponseDto> LoginAsync(LoginRequestDto request);

        public Task<RefreshTokenResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request);

        public Task LogoutAsync(LogoutRequestDto request);
    }
}
