using Microsoft.EntityFrameworkCore;
using Moq;
using StockFlowApi.Common;
using StockFlowApi.DTOs;
using StockFlowApi.Models;
using StockFlowApi.Services;
using System.Security.Cryptography;
using System.Text;

namespace StockFlowApi.Tests
{
    public class AuthServiceTests
    {
        [Fact]
        public async Task Register_ValidUser_ReturnsSuccessAndHashesPassword()
        {
            AppDbContext db = CreateDbContext();
            AuthService aService = new AuthService(db, CreateMockTokenService().Object);

            AuthRegisterDto newU1 = new AuthRegisterDto
            {
                UserName = "   uSernAme1   ",
                Password = "Pass123!",
                FullName = "FULLname",
                PhoneNumber = "8962472204"
            };

            ServiceResponse<UserResponseDto> result = await aService.RegisterAsync(newU1);

            Assert.True(result.IsSuccess, result.Message);

            Assert.NotNull(result.Data);
            Assert.Equal(ServiceErrorType.None, result.ErrorType);
            Assert.Equal("User created successfully.", result.Message);
            Assert.Equal("username1", result.Data.UserName);
            Assert.Equal("Viewer", result.Data!.Role);

            User? newA1User = await db.Users.FirstOrDefaultAsync(u => u.UserName == result.Data.UserName);
            Assert.NotNull(newA1User);

            Assert.NotEmpty(newA1User!.PasswordSalt);
            Assert.NotEmpty(newA1User!.PasswordHash);
        }
        [Fact]
        public async Task Register_DuplicateUsername_ReturnsConflict()
        {
            AppDbContext db = CreateDbContext();
            AuthService aService = new AuthService(db, CreateMockTokenService().Object);

            User newU1 = new User
            {
                UserName = "username1",
                FullName = "u s e r N a M e 1 1",
                PhoneNumber = "76876585480"
            };

            db.Users.Add(newU1);
            await db.SaveChangesAsync();

            AuthRegisterDto newU2 = new AuthRegisterDto
            {
                UserName = "  uSernAme1      ",
                Password = "Pass456!",
                FullName = "FULLname2424",
                PhoneNumber = "8962472204"
            };

            ServiceResponse<UserResponseDto> result = await aService.RegisterAsync(newU2);

            Assert.False(result.IsSuccess, result.Message);
            Assert.Equal(ServiceErrorType.Conflict, result.ErrorType);
            Assert.Equal("This username already taken.", result.Message);
            Assert.Null(result.Data);
        }
        [Fact]
        public async Task Login_ValidCredentials_ReturnsSuccessWithToken()
        {
            AppDbContext db = CreateDbContext();
            AuthService aService = new AuthService(db, CreateMockTokenService().Object);

            await CreateUserAsync(db, "username1", "Pass123!");

            AuthLoginDto u1LoginDto = new AuthLoginDto
            {
                UserName = "   USErnAme1   ",
                Password = "Pass123!"
            };

            ServiceResponse<AuthResponseDto> result = await aService.LoginAsync(u1LoginDto);

            Assert.True(result.IsSuccess, result.Message);
            Assert.Equal(ServiceErrorType.None, result.ErrorType);
            Assert.Equal("User login successfully.", result.Message);
            Assert.NotNull(result.Data);
            Assert.Equal("username1", result.Data.UserName);
            Assert.Equal("fake-jwt-token", result.Data.Token);
        }
        [Fact]
        public async Task Login_InvalidPassword_ReturnsUnauthorized()
        {
            AppDbContext db = CreateDbContext();
            AuthService aService = new AuthService(db, CreateMockTokenService().Object);

            await CreateUserAsync(db, "username1", "Pass123!");

            AuthLoginDto u1LoginDto = new AuthLoginDto
            {
                UserName = "   USErnAme1   ",
                Password = "Pass321!"
            };

            ServiceResponse<AuthResponseDto> result = await aService.LoginAsync(u1LoginDto);

            Assert.False(result.IsSuccess, result.Message);
            Assert.Equal(ServiceErrorType.Unauthorized, result.ErrorType);
            Assert.Equal("Invalid username or password.", result.Message);
            Assert.Null(result.Data);
        }
        [Fact]
        public async Task ChangePassword_WrongCurrentPassword_ReturnsUnauthorized()
        {
            AppDbContext db = CreateDbContext();
            AuthService aService = new AuthService(db, CreateMockTokenService().Object);

            User existingUser = await CreateUserAsync(db, "username1", "Pass123!");

            ChangePasswordDto passDto = new ChangePasswordDto
            {
                CurrentPassword = "Pass321!",
                NewPassword = "newPass123!"
            };

            ServiceResponse result = await aService.ChangePasswordAsync(existingUser.Id, passDto);

            Assert.False(result.IsSuccess, result.Message);
            Assert.Equal(ServiceErrorType.Unauthorized, result.ErrorType);
            Assert.Equal("Invalid password.", result.Message);
        }
        [Fact]
        public async Task UpdateUserRole_SelfRoleChange_ReturnsBadRequest()
        {
            AppDbContext db = CreateDbContext();
            AuthService aService = new AuthService(db, CreateMockTokenService().Object);

            User existingUser = await CreateUserAsync(db, "username1", "Pass123!","Admin");

            RoleUpdateDto roleDto = new RoleUpdateDto
            {
                Role = "viewer"
            };

            ServiceResponse<UserResponseDto> result = await aService.UpdateUserRoleAsync(existingUser.Id, existingUser.Id, roleDto);

            Assert.False(result.IsSuccess, result.Message);
            Assert.Equal(ServiceErrorType.BadRequest, result.ErrorType);
            Assert.Equal("You cannot change your own role.", result.Message);
            Assert.Null(result.Data);
            Assert.Equal("Admin", existingUser.Role);
        }
        [Fact]
        public async Task DeleteUser_SelfDelete_ReturnsBadRequest()
        {
            AppDbContext db = CreateDbContext();
            AuthService aService = new AuthService(db, CreateMockTokenService().Object);

            User existingUser = await CreateUserAsync(db, "username1", "Pass123!", "Admin");

            ServiceResponse result = await aService.DeleteUserAsync(existingUser.Id, existingUser.Id);

            Assert.False(result.IsSuccess, result.Message);
            Assert.Equal(ServiceErrorType.BadRequest, result.ErrorType);
            Assert.Equal("You cannot delete your own account.", result.Message);
            Assert.True(await db.Users.AnyAsync(u => u.Id == existingUser.Id));
        }
        [Theory]
        [InlineData("      ", "  Jhon Mark   ", "10293847561", "Pass123!", "Username is required.")]
        [InlineData("   jhonmark   ", "     ", "10293847561", "Pass123!", "Full name is required.")]
        [InlineData("   jhonmark   ", "  Jhon Mark   ", "7563463635735475475478458484848484848458458345374371", "Pass123!", "Phone number cannot exceed 20 characters.")]
        [InlineData("   jhonmark   ", "  Jhon Mark   ", "10293847561", "Pass12", "Password must be at least 8 characters long.")]
        [InlineData("   jhonmark   ", "   A   ", "10293847561", "         ", "Full name must be at least 2 characters long. | Password is required.")]
        [InlineData("      ", "  Jhon Mark   ", "     1561       ", "Pass123!", "Username is required. | Phone number must be at least 7 characters long.")]
        public async Task Register_InvalidInput_ReturnsBadRequest(string userName, string fullName, string phoneNumber, string pass, string expectedMessage)
        {
            AuthService aService = new AuthService(CreateDbContext(), CreateMockTokenService().Object);

            AuthRegisterDto dto = new AuthRegisterDto
            {
                UserName = userName,
                FullName = fullName,
                PhoneNumber = phoneNumber,
                Password = pass
            };

            ServiceResponse<UserResponseDto> result = await aService.RegisterAsync(dto);

            Assert.False(result.IsSuccess, result.Message);
            Assert.Equal(ServiceErrorType.BadRequest, result.ErrorType);
            Assert.Equal(expectedMessage, result.Message);
        }



        //helper
        private AppDbContext CreateDbContext()
        {
            DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }
        private Mock<ITokenService> CreateMockTokenService()
        {
            Mock<ITokenService> mockTokenService = new Mock<ITokenService>();
            mockTokenService
                .Setup(t => t.CreateToken(It.IsAny<User>()))
                .Returns("fake-jwt-token");

            return mockTokenService;
        }
        private async Task<User> CreateUserAsync(AppDbContext db, string userName, string password, string role = "Viewer")
        {
            using HMACSHA512 hmac = new HMACSHA512();
            byte[] passwordSalt = hmac.Key;
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] passwordHash = hmac.ComputeHash(passwordBytes);

            User user = new User
            {
                UserName = userName.Trim().ToLowerInvariant(),
                FullName = "Test User",
                PhoneNumber = "05000000000",
                Role = role,
                PasswordSalt = passwordSalt,
                PasswordHash = passwordHash
            };

            db.Users.Add(user);
            await db.SaveChangesAsync();

            return user;
        }
    }
}
