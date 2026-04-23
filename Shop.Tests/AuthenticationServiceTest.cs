using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using Shop.Core.Dtos.Auth;
using Shop.Core.Dtos.User;
using Shop.Core.Entities;
using Shop.Core.Enums;
using Shop.Core.Interfaces;
using Shop.Core.Services;
using System.Threading.Tasks;

namespace Shop.Tests
{
    public class AuthenticationServiceTest
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly IConfiguration _configuration;
        private readonly AuthenticationService _authenticationService;

        public AuthenticationServiceTest()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();

            var inMemorySettings = new Dictionary<string, string?>
            {
                {"JWT_SECRET_KEY", "this-is-a-very-long-secret-key-at-least-32-characters-for-hmacsha256"},
                {"JwtSettings:Issuer", "IssuerTest"},
                {"JwtSettings:Audience", "AudienceTest"},
                {"JwtSettings:ExpirationMinutes", "10"}
            };

            _configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            _authenticationService = new AuthenticationService(
                _unitOfWorkMock.Object,
                _configuration
            );
        }


        [Fact]
        public async Task LoginAsync_ValidCredentials_ReturnsLoginResponseDto()
        {


            //Arrange
            var request = new LoginRequestDto()
            {
                Email = "Test@gmail.com",
                Password = "Test"
            };
            var testUser = new User()
            {
                UserId = 1,
                UserName = "Test",
                Email = "Test@gmail.com",
                RoleId = 1,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Test"),

                UserCredential = new UserCredential()

            };

            _unitOfWorkMock.Setup(u => u.Users.GetByEmailAsync(request.Email))
                .ReturnsAsync(testUser);

            _unitOfWorkMock.Setup(u => u.CompleteAsync())
                .ReturnsAsync(1);


            //Act
            var result = await _authenticationService.LoginAsync(request);

            _unitOfWorkMock.Verify(u => u.Users.Update(testUser), Times.Once);
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Once);


            //Assert

            result.Token.Should().NotBeNull();
            result.RefreshToken.Should().NotBeNull();
            result.Should().BeOfType<LoginResponseDto>();


        }

        [Fact]
        public async Task LoginAsync_WrongEmail_ReturnsUnAuthorizedAccessException()
        {


            //Arrange
            var request = new LoginRequestDto()
            {
                Email = "WrongTest@gmail.com",
                Password = "Test"
            };


            _unitOfWorkMock.Setup(u => u.Users.GetByEmailAsync(request.Email))
                .ReturnsAsync((User?)null);



            //Act
            Func<Task> act = async () => await _authenticationService.LoginAsync(request);


            //Assert

            await act.Should().ThrowAsync<UnauthorizedAccessException>();



        }

        [Fact]
        public async Task LoginAsync_WrongPassword_ReturnsKeyNotFoundException()
        {


            //Arrange
            var request = new LoginRequestDto()
            {
                Email = "Test@gmail.com",
                Password = "WrongTest"
            };

            var testUser = new User()
            {
                UserId = 1,
                UserName = "Test",
                Email = "Test@gmail.com",
                RoleId = 1,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Test"),

                UserCredential = new UserCredential()

            };
            _unitOfWorkMock.Setup(u => u.Users.GetByEmailAsync(request.Email))
                .ReturnsAsync(testUser);



            //Act
            Func<Task> act = async () => await _authenticationService.LoginAsync(request);


            //Assert

            await act.Should().ThrowAsync<UnauthorizedAccessException>();



        }

        [Fact]
        public async Task RefreshTokenAsync_ValidCredentials_ReturnsRefreshTokenResponseDto()
        {


            //Arrange
            var request = new RefreshTokenRequestDto()
            {
                Email = "Test@gmail.com",
                RefreshToken = "valid-test-refresh-token-123"
            };

            var hashedToken = BCrypt.Net.BCrypt.HashPassword(request.RefreshToken);

            var testUser = new User()
            {
                UserId = 1,
                UserName = "Test",
                Email = "Test@gmail.com",
                RoleId = 1,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Test"),

                UserCredential = new UserCredential()
                {
                    RefreshTokenHash = hashedToken,
                    RefreshTokenRevokedAt = null,
                    RefreshTokenExpirationDate = DateTime.UtcNow.AddDays(1)

                }
            };
            _unitOfWorkMock.Setup(u => u.Users.GetByEmailAsync(request.Email))
                .ReturnsAsync(testUser);

            _unitOfWorkMock.Setup(u => u.CompleteAsync()).ReturnsAsync(1);



            //Act
            var result = await _authenticationService.RefreshTokenAsync(request);

            _unitOfWorkMock.Verify(u => u.Users.Update(testUser), Times.Once);
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Once);



            //Assert

            result.RefreshToken.Should().NotBeNull();
            result.Token.Should().NotBeNull();
            result.Should().BeOfType<RefreshTokenResponseDto>();



        }


        [Fact]
        public async Task RefreshTokenAsync_WrongEmail_ReturnsUnAthorizedAccessException()
        {


            //Arrange
            var request = new RefreshTokenRequestDto()
            {
                Email = "WrongTest@gmail.com",
                RefreshToken = "valid-test-refresh-token-123"
            };



            _unitOfWorkMock.Setup(u => u.Users.GetByEmailAsync(request.Email))
                .ReturnsAsync((User?)null);




            //Act
            Func<Task> act = async () => await _authenticationService.RefreshTokenAsync(request);



            //Assert

            await act.Should().ThrowAsync<UnauthorizedAccessException>();



        }

        [Fact]
        public async Task RefreshTokenAsync_WrongRefreshToken_ReturnsUnAthorizedAccessException()
        {


            //Arrange
            var request = new RefreshTokenRequestDto()
            {
                Email = "WrongTest@gmail.com",
                RefreshToken = "Invalid-test-refresh-token-123"
            };


            var testUser = new User()
            {
                UserId = 1,
                UserName = "Test",
                Email = "Test@gmail.com",
                RoleId = 1,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Test"),

                UserCredential = new UserCredential()
                {
                    RefreshTokenHash = BCrypt.Net.BCrypt.HashPassword("valid-test-refresh-token-123"),
                    RefreshTokenRevokedAt = null,
                    RefreshTokenExpirationDate = DateTime.UtcNow.AddDays(+1)

                }
            };

            _unitOfWorkMock.Setup(u => u.Users.GetByEmailAsync(request.Email))
                .ReturnsAsync(testUser);


            //Act
            Func<Task> act = async () => await _authenticationService.RefreshTokenAsync(request);



            //Assert

            await act.Should().ThrowAsync<UnauthorizedAccessException>();



        }

        [Fact]
        public async Task RefreshTokenAsync_ExpiredRefreshToken_ReturnsUnAthorizedAccessException()
        {


            //Arrange
            var request = new RefreshTokenRequestDto()
            {
                Email = "Test@gmail.com",
                RefreshToken = "Invalid-test-refresh-token-123"
            };

            var hashedToken = BCrypt.Net.BCrypt.HashPassword(request.RefreshToken);

            var testUser = new User()
            {
                UserId = 1,
                UserName = "Test",
                Email = "Test@gmail.com",
                RoleId = 1,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Test"),

                UserCredential = new UserCredential()
                {
                    RefreshTokenHash = BCrypt.Net.BCrypt.HashPassword(hashedToken),
                    RefreshTokenRevokedAt = DateTime.UtcNow,
                    RefreshTokenExpirationDate = DateTime.UtcNow.AddDays(-1)

                }
            };

            _unitOfWorkMock.Setup(u => u.Users.GetByEmailAsync(request.Email))
                .ReturnsAsync(testUser);


            //Act
            Func<Task> act = async () => await _authenticationService.RefreshTokenAsync(request);



            //Assert

            await act.Should().ThrowAsync<UnauthorizedAccessException>();

        }

        [Fact]

        public async Task RegisterAsync_ValidData_ReturnsRegisterResponseDto()
        {
            //Arrange
            var request = new RegisterRequestDto()
            {
                Email = "Test@gmail.com",
                Password = "Test",
                UserName = "Test",
                Phone = "0000000000"
            };

       

            _unitOfWorkMock.Setup(u=>u.Users.DoesUserNameExistAsync(request.UserName))
                .ReturnsAsync(false);

            _unitOfWorkMock.Setup(u => u.Users.DoesUserEmailExistAsync(request.Email))
                .ReturnsAsync(false);

            _unitOfWorkMock.Setup(u => u.CompleteAsync())
                .ReturnsAsync(1);
            //Act

            var result = await _authenticationService.RegisterAsync(request);


            _unitOfWorkMock.Verify(u=> u.Users.AddAsync(It.IsAny<User>()), Times.Once());
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Once());

            //Assert

            result.Should().NotBeNull();
            result.Should().BeOfType<RegisterResponseDto>();
        }

        [Fact]

        public async Task RegisterAsync_EmailExists_ReturnsInvalidOperationException()
        {
            //Arrange
            var request = new RegisterRequestDto()
            {
                Email = "Test@gmail.com",
                Password = "Test",
                UserName = "Test",
                Phone = "0000000000"
            };



            _unitOfWorkMock.Setup(u => u.Users.DoesUserNameExistAsync(request.UserName))
                .ReturnsAsync(false);

            _unitOfWorkMock.Setup(u => u.Users.DoesUserEmailExistAsync(request.Email))
                .ReturnsAsync(true);
            //Act

            Func<Task> act = async () => await _authenticationService.RegisterAsync(request);

            _unitOfWorkMock.Verify(u => u.Users.AddAsync(It.IsAny<User>()), Times.Never());
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Never());

            //Assert

            await act.Should().ThrowAsync<InvalidOperationException>();
        }

        [Fact]

        public async Task RegisterAsync_UsernameExists_InvalidOperationException()
        {
            //Arrange
            var request = new RegisterRequestDto()
            {
                Email = "Test@gmail.com",
                Password = "Test",
                UserName = "Test",
                Phone = "0000000000"
            };



            _unitOfWorkMock.Setup(u => u.Users.DoesUserNameExistAsync(request.UserName))
                .ReturnsAsync(true);

            _unitOfWorkMock.Setup(u => u.Users.DoesUserEmailExistAsync(request.Email))
                .ReturnsAsync(false);
            //Act

            Func<Task> act = async () => await _authenticationService.RegisterAsync(request);

            _unitOfWorkMock.Verify(u => u.Users.AddAsync(It.IsAny<User>()), Times.Never());
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Never());
            //Assert

            await act.Should().ThrowAsync<InvalidOperationException>();
        }
    }
}
