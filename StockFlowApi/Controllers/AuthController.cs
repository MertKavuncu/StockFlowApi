using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockFlowApi.Common;
using StockFlowApi.DTOs;
using StockFlowApi.Services;
using System.Security.Claims;


namespace StockFlowApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<ActionResult<ServiceResponse<UserResponseDto>>> Register(AuthRegisterDto dto)
        {
            ServiceResponse<UserResponseDto> result = await _authService.RegisterAsync(dto);

            if (result.IsSuccess == false)
            {
                if (result.ErrorType == ServiceErrorType.Conflict)
                {
                    return Conflict(result.Message);
                }
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<ServiceResponse<AuthResponseDto>>> Login(AuthLoginDto dto)
        {
            ServiceResponse<AuthResponseDto> result = await _authService.LoginAsync(dto);

            if (result.IsSuccess == false)
            {
                if (result.ErrorType == ServiceErrorType.Unauthorized)
                {
                    return Unauthorized(result.Message);
                }
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<ServiceResponse<UserResponseDto>>> GetMe()
        {
            int? currentUserId = GetCurrentUserId();
            if(currentUserId == null)
            {
                return Unauthorized("Invalid user token.");
            }

            ServiceResponse<UserResponseDto> result = await _authService.GetMeAsync(currentUserId.Value);

            if (result.IsSuccess == false)
            {
                if (result.ErrorType == ServiceErrorType.NotFound)
                {
                    return NotFound(result.Message);
                }
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize]
        [HttpPut("me")]
        public async Task<ActionResult<ServiceResponse<UserResponseDto>>> UpdateMe(UserUpdateDto dto)
        {
            int? currentUserId = GetCurrentUserId();
            if (currentUserId == null)
            {
                return Unauthorized("Invalid user token.");
            }

            ServiceResponse<UserResponseDto> result = await _authService.UpdateMeAsync(currentUserId.Value, dto);

            if (result.IsSuccess == false)
            {
                if (result.ErrorType == ServiceErrorType.NotFound)
                {
                    return NotFound(result.Message);
                }
                if (result.ErrorType == ServiceErrorType.Conflict)
                {
                    return Conflict(result.Message);
                }
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize]
        [HttpPut("change-password")]
        public async Task<ActionResult<ServiceResponse>> ChangePassword(ChangePasswordDto dto)
        {
            int? currentUserId = GetCurrentUserId();
            if (currentUserId == null)
            {
                return Unauthorized("Invalid user token.");
            }

            ServiceResponse result = await _authService.ChangePasswordAsync(currentUserId.Value, dto);

            if (result.IsSuccess == false)
            {
                if (result.ErrorType == ServiceErrorType.NotFound)
                {
                    return NotFound(result.Message);
                }
                if (result.ErrorType == ServiceErrorType.Unauthorized)
                {
                    return Unauthorized(result.Message);
                }
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("users")]
        public async Task<ActionResult<List<UserResponseDto>>> GetAllUsers()
        {
            List<UserResponseDto> response = await _authService.GetAllUsersAsync();

            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("users/{id}/role")]
        public async Task<ActionResult<ServiceResponse<UserResponseDto>>> UpdateUserRole(int id, RoleUpdateDto dto)
        {
            int? currentUserId = GetCurrentUserId();
            if (currentUserId == null)
            {
                return Unauthorized("Invalid user token.");
            }

            ServiceResponse<UserResponseDto> result = await _authService.UpdateUserRoleAsync(currentUserId.Value, id, dto);

            if (result.IsSuccess == false)
            {
                if (result.ErrorType == ServiceErrorType.NotFound)
                {
                    return NotFound(result.Message);
                }
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("users/{id}")]
        public async Task<ActionResult<ServiceResponse>> DeleteUser(int id)
        {
            int? currentUserId = GetCurrentUserId();
            if (currentUserId == null)
            {
                return Unauthorized("Invalid user token.");
            }

            ServiceResponse result = await _authService.DeleteUserAsync(currentUserId.Value, id);

            if (result.IsSuccess == false)
            {
                if (result.ErrorType == ServiceErrorType.NotFound)
                {
                    return NotFound(result.Message);
                }
                return BadRequest(result.Message);
            }
            return Ok(result);
        }



        //helper methods
        private int? GetCurrentUserId()
        {
            string? currentUserIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(currentUserIdString) || !int.TryParse(currentUserIdString, out int currentUserId))
            {
                return null;
            }

            return currentUserId;
        }
    }
}
