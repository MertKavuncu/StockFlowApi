using StockFlowApi.Common;
using StockFlowApi.DTOs;

namespace StockFlowApi.Services
{
    public interface IAuthService
    {
        //all
        Task<ServiceResponse<UserResponseDto>> RegisterAsync(AuthRegisterDto dto);
        Task<ServiceResponse<AuthResponseDto>> LoginAsync(AuthLoginDto dto);
        Task<ServiceResponse<UserResponseDto>> GetMeAsync(int currentUserId);
        Task<ServiceResponse<UserResponseDto>> UpdateMeAsync(int currentUserId, UserUpdateDto dto);
        Task<ServiceResponse> ChangePasswordAsync(int currentUserId, ChangePasswordDto dto);
        //admin
        Task<List<UserResponseDto>> GetAllUsersAsync();
        Task<ServiceResponse<UserResponseDto>> UpdateUserRoleAsync(int currentUserId, int targetUserId, RoleUpdateDto dto);
        Task<ServiceResponse> DeleteUserAsync(int currentUserId, int targetUserId);
    }
}
