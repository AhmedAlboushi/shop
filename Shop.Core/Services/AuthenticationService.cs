
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Shop.Core.Dtos.Auth;
using Shop.Core.Entities;
using Shop.Core.Enums;
using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IServices;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
namespace Shop.Core.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        public AuthenticationService(IUnitOfWork unitOfWork,IConfiguration config) 
        
        { 
            _config = config;
        _unitOfWork = unitOfWork;
        }

        private string _GenerateRefreshToken()
        {
            var bytes = new byte[64];

            using var rng = RandomNumberGenerator.Create();

            rng.GetBytes(bytes);

            return Convert.ToBase64String(bytes);
        }

        private string _GenerateToken(User user)
        {
 

            var claims = new[]
            {
            new Claim (ClaimTypes.NameIdentifier,user.UserId.ToString()),
            new Claim (ClaimTypes.Email,user.Email),
            new Claim (ClaimTypes.Role,((UserRole)user.RoleId).ToString()),
            };

            var secretKeyString = _config["JWT_SECRET_KEY"];

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKeyString));

            var signCreds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken
                (
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                signingCredentials: signCreds,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToInt32(_config["JwtSettings:ExpirationMinutes"]))
                );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return tokenString;

        }
        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);

            if (user == null)
                // we return this instead of KeyNotFound to hide whether the email exists in the system.
                throw new UnauthorizedAccessException("Credentials are wrong");

            if (!user.IsActive)
                throw new UnauthorizedAccessException("User is InActive");

            bool IsValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

            if (!IsValidPassword) 
                throw new UnauthorizedAccessException("Credentials are wrong");


            var tokenString =  _GenerateToken(user);

            var refreshToken = _GenerateRefreshToken();

            user.UserCredential.RefreshTokenHash = BCrypt.Net.BCrypt.HashPassword(refreshToken);
            user.UserCredential.RefreshTokenExpirationDate = DateTime.UtcNow.AddDays(7);

            // On login clear any previous refresh token revocation state
            user.UserCredential.RefreshTokenExpirationDate = null;

            _unitOfWork.Users.Update(user);

            await _unitOfWork.CompleteAsync();

            return new LoginResponseDto()
            {
                UserId = user.UserId,
                RoleName = ((UserRole)user.RoleId).ToString(),
                UserName = user.UserName,
                Phone = user.Phone,
                Token = tokenString,
                RefreshToken = refreshToken,
            };
        }

        public async Task<RefreshTokenResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);

            if (user == null)
                throw new UnauthorizedAccessException("Credentials are wrong");

            if (!user.IsActive)
                throw new UnauthorizedAccessException("User is InActive");

            if (user.UserCredential.RefreshTokenExpirationDate <= DateTime.UtcNow
             || user.UserCredential.RefreshTokenRevokedAt != null)
                throw new UnauthorizedAccessException("Refresh Token Expired");

            bool IsValidRefreshToken = BCrypt.Net.BCrypt.Verify(request.RefreshToken, user.UserCredential.RefreshTokenHash);
            if (!IsValidRefreshToken)
                throw new UnauthorizedAccessException("Invalid refresh token");

         

            


            var token = _GenerateToken(user);

            var refreshToken = _GenerateRefreshToken();

            user.UserCredential.RefreshTokenHash = BCrypt.Net.BCrypt.HashPassword(refreshToken);

            _unitOfWork.Users.Update(user);

            await   _unitOfWork.CompleteAsync();

            return new RefreshTokenResponseDto()
            {
                Token = token,
                RefreshToken = refreshToken
            };
        }

        public async Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            if (await _unitOfWork.Users.DoesUserNameExistAsync(request.UserName))
                throw new InvalidOperationException("Username already exists");

            if (await _unitOfWork.Users.DoesUserEmailExistAsync(request.Email))
                throw new InvalidOperationException("Email already exists");

            var user = new User()
            {
                UserName = request.UserName,
                CreatedAt = DateTime.UtcNow,
                Email = request.Email,
                Phone = request.Phone,
                IsActive = true,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                RoleId = (short)UserRole.Customer,
                UserCredential = new UserCredential()
            };

            await _unitOfWork.Users.AddAsync(user);

            await _unitOfWork.CompleteAsync();

            return new RegisterResponseDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                Phone = user.Phone,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                RoleName = ((UserRole)(user.RoleId)).ToString()
            };

        }

        public async Task LogoutAsync(LogoutRequestDto request)
        {
            var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);


            if (user == null) return;

            // Verify refresh token matches stored hash to prevent unauthorized session hijacking
            bool IsRefreshTokenValid = BCrypt.Net.BCrypt.Verify(request.RefreshToken,user.UserCredential.RefreshTokenHash);

            if (!IsRefreshTokenValid) return;

            user.UserCredential.RefreshTokenRevokedAt = DateTime.UtcNow;
            user.UserCredential.RefreshTokenHash = null;

            _unitOfWork.Users.Update(user);

            await _unitOfWork.CompleteAsync();


        }
    }
}
