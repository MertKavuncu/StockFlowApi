using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using StockFlowApi.Common;
using StockFlowApi.DTOs;
using StockFlowApi.Models;
using StockFlowApi.Validators;
using System.Security.Cryptography;
using System.Text;

namespace StockFlowApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly ITokenService _tokenService;

        public AuthService(AppDbContext db, ITokenService tokenService)
        {
            _db = db;
            _tokenService = tokenService;
        }

        public async Task<ServiceResponse<UserResponseDto>> RegisterAsync(AuthRegisterDto dto)
        {
            AuthRegisterDtoValidator validator = new AuthRegisterDtoValidator();
            ValidationResult validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ServiceResponse<UserResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage))
                };
            }

            string cleanUserName = dto.UserName.Trim().ToLowerInvariant();
            string FullName = dto.FullName.Trim();
            string PhoneNumber = dto.PhoneNumber.Trim();

            if (await _db.Users.AnyAsync(u=> u.UserName == cleanUserName))
            {
                return new ServiceResponse<UserResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.Conflict,
                    Message = "This username already taken."
                };
            }

            using HMACSHA512 hmac = new HMACSHA512();

            byte[] passwordSalt = hmac.Key;
            byte[] passwordBytes = Encoding.UTF8.GetBytes(dto.Password);
            byte[] passwordHash = hmac.ComputeHash(passwordBytes);

            User newUser = new User
            {
                UserName = cleanUserName,
                FullName = FullName,
                PhoneNumber = PhoneNumber,
                PasswordSalt = passwordSalt,
                PasswordHash = passwordHash
            };

            _db.Users.Add(newUser);
            await _db.SaveChangesAsync();

            return new ServiceResponse<UserResponseDto>
            {
                IsSuccess = true,
                ErrorType = ServiceErrorType.None,
                Message = "User created successfully.",
                Data = new UserResponseDto
                {
                    Id = newUser.Id,
                    UserName = newUser.UserName,
                    FullName = newUser.FullName,
                    PhoneNumber  = newUser.PhoneNumber,
                    Role = newUser.Role
                }
            };
        }

        public async Task<ServiceResponse<AuthResponseDto>> LoginAsync(AuthLoginDto dto)
        {
            AuthLoginDtoValidator validator = new AuthLoginDtoValidator();
            ValidationResult validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ServiceResponse<AuthResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage))
                };
            }

            string cleanUserName = dto.UserName.Trim().ToLowerInvariant();

            User? user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == cleanUserName);

            if(user == null)
            {
                return new ServiceResponse<AuthResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.Unauthorized,
                    Message = "Invalid username or password."
                };
            }

            using HMACSHA512 hmac = new HMACSHA512(user.PasswordSalt);
            byte[] dtoPasswordBytes = Encoding.UTF8.GetBytes(dto.Password);
            byte[] dtoPasswordHash = hmac.ComputeHash(dtoPasswordBytes);

            if(!CryptographicOperations.FixedTimeEquals(user.PasswordHash, dtoPasswordHash))
            {
                return new ServiceResponse<AuthResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.Unauthorized,
                    Message = "Invalid username or password."
                };
            }

            string newToken = _tokenService.CreateToken(user);

            return new ServiceResponse<AuthResponseDto>
            {
                IsSuccess = true,
                ErrorType = ServiceErrorType.None,
                Message = "User login successfully.",
                Data = new AuthResponseDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    FullName = user.FullName,
                    PhoneNumber = user.PhoneNumber,
                    Role = user.Role,
                    Token = newToken
                }
            };
        }

        public async Task<ServiceResponse<UserResponseDto>> GetMeAsync(int currentUserId)
        {
            User? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == currentUserId);

            if(user == null)
            {
                return new ServiceResponse<UserResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.NotFound,
                    Message = "User not found."
                };
            }

            return new ServiceResponse<UserResponseDto>
            {
                IsSuccess = true,
                ErrorType = ServiceErrorType.None,
                Message = "User data found.",
                Data = new UserResponseDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    FullName = user.FullName,
                    PhoneNumber = user.PhoneNumber,
                    Role = user.Role
                }
            };
        }

        public async Task<ServiceResponse<UserResponseDto>> UpdateMeAsync(int currentUserId, UserUpdateDto dto)
        {
            UserUpdateDtoValidator validator = new UserUpdateDtoValidator();
            ValidationResult validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ServiceResponse<UserResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage))
                };
            }

            User? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == currentUserId);

            if (user == null)
            {
                return new ServiceResponse<UserResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.NotFound,
                    Message = "User not found."
                };
            }

            string cleanUserName = dto.UserName.Trim().ToLowerInvariant();
            string FullName = dto.FullName.Trim();
            string PhoneNumber = dto.PhoneNumber.Trim();

            if(await _db.Users.AnyAsync(u=> u.UserName == cleanUserName && u.Id != currentUserId))
            {
                return new ServiceResponse<UserResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.Conflict,
                    Message = "This username is already taken."
                };
            }

            user.UserName = cleanUserName;
            user.FullName = FullName;
            user.PhoneNumber = PhoneNumber;

            await _db.SaveChangesAsync();

            return new ServiceResponse<UserResponseDto>
            {
                IsSuccess = true,
                ErrorType = ServiceErrorType.None,
                Message = "User updated successfully.",
                Data = new UserResponseDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    FullName = user.FullName,
                    PhoneNumber = user.PhoneNumber,
                    Role = user.Role
                }
            };
        }

        public async Task<ServiceResponse> ChangePasswordAsync(int currentUserId, ChangePasswordDto dto)
        {
            ChangePasswordDtoValidator validator = new ChangePasswordDtoValidator();
            ValidationResult validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage))
                };
            }

            User? user = await _db.Users.FirstOrDefaultAsync(u => u.Id == currentUserId);

            if (user == null)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.NotFound,
                    Message = "User not found."
                };
            }

            using HMACSHA512 hmac = new HMACSHA512(user.PasswordSalt);
            byte[] dtoCurrentPasswordBytes = Encoding.UTF8.GetBytes(dto.CurrentPassword);
            byte[] dtoCurrentPasswordHash = hmac.ComputeHash(dtoCurrentPasswordBytes);

            if (!CryptographicOperations.FixedTimeEquals(user.PasswordHash, dtoCurrentPasswordHash))
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.Unauthorized,
                    Message = "Invalid password."
                };
            }

            using HMACSHA512 newHmac = new HMACSHA512();
            byte[] newSalt = newHmac.Key;
            byte[] newPasswordBytes = Encoding.UTF8.GetBytes(dto.NewPassword);
            byte[] newPasswordHash = newHmac.ComputeHash(newPasswordBytes);

            user.PasswordSalt = newSalt;
            user.PasswordHash = newPasswordHash;

            await _db.SaveChangesAsync();

            return new ServiceResponse
            {
                IsSuccess = true,
                ErrorType = ServiceErrorType.None,
                Message = "Password changed successfully."
            };
        }

        //admin
        public async Task<List<UserResponseDto>> GetAllUsersAsync()
        {
            List<UserResponseDto> list = await _db.Users.OrderBy(u => u.Id).Select(u => new UserResponseDto
            {
                Id = u.Id,
                UserName = u.UserName,
                FullName = u.FullName,
                PhoneNumber = u.PhoneNumber,
                Role = u.Role
            }).ToListAsync();

            return list;
        }

        public async Task<ServiceResponse<UserResponseDto>> UpdateUserRoleAsync(int currentUserId, int targetUserId, RoleUpdateDto dto)
        {
            RoleUpdateDtoValidator validator = new RoleUpdateDtoValidator();
            ValidationResult validationResult = await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return new ServiceResponse<UserResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage))
                };
            }

            if(currentUserId == targetUserId)
            {
                return new ServiceResponse<UserResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = "You cannot change your own role."
                };
            }

            if(!Enum.TryParse<UserRole>(dto.Role.Trim(), true, out UserRole parsedRole))
            {
                return new ServiceResponse<UserResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = "Invalid role."
                };
            }

            if(!Enum.IsDefined(typeof(UserRole), parsedRole))
            {
                return new ServiceResponse<UserResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = "Invalid role."
                };
            }

            User? targetUser = await _db.Users.FirstOrDefaultAsync(u => u.Id == targetUserId);

            if (targetUser == null)
            {
                return new ServiceResponse<UserResponseDto>
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.NotFound,
                    Message = "User not found."
                };
            }

            targetUser.Role = parsedRole.ToString();

            await _db.SaveChangesAsync();

            return new ServiceResponse<UserResponseDto>
            {
                IsSuccess = true,
                ErrorType = ServiceErrorType.None,
                Message = "User role updated successfully.",
                Data = new UserResponseDto
                {
                    Id = targetUser.Id,
                    UserName = targetUser.UserName,
                    FullName = targetUser.FullName,
                    PhoneNumber = targetUser.PhoneNumber,
                    Role = targetUser.Role
                }
            };
        }

        public async Task<ServiceResponse> DeleteUserAsync(int currentUserId, int targetUserId)
        {
            if (currentUserId == targetUserId)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.BadRequest,
                    Message = "You cannot delete your own account."
                };
            }

            User? targetUser = await _db.Users.FirstOrDefaultAsync(u => u.Id == targetUserId);

            if (targetUser == null)
            {
                return new ServiceResponse
                {
                    IsSuccess = false,
                    ErrorType = ServiceErrorType.NotFound,
                    Message = "User not found."
                };
            }

            _db.Users.Remove(targetUser);

            await _db.SaveChangesAsync();

            return new ServiceResponse
            {
                IsSuccess = true,
                ErrorType = ServiceErrorType.None,
                Message = "User deleted successfully."
            };
        }
    }
}
