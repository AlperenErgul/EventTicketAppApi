using System.Threading.Tasks;
using Application.Common.Responses;
using Application.DTOs.Auth;
using Application.Exceptions;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;
        private readonly IUserContext _userContext;

        public AuthController(IAuthService authService, IUserContext userContext)
        {
            _authService = authService;
            _userContext = userContext;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserRequest request)
        {
            var response = await _authService.RegisterAsync(request);
            return Ok(ApiResponse<string>.SuccessResponse(response, "User Registired Successfully"));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserRequest request)
        {
            var response = await _authService.LoginAsync(request);
            return Ok(ApiResponse<AuthResponse>.SuccessResponse(response, "Login Successfully"));
        }

        [HttpGet("me")]
        public IActionResult GetCurrentUser()
        {
            var user = _userContext.GetCurrentUser();
            if (user == null)
            {
                throw new UnauthorizedException("User not found");
            }

            return Ok(ApiResponse<AuthUser>.SuccessResponse(user));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("register/organizer")]
        public async Task<IActionResult> RegisterOrganizer([FromBody] RegisterOrganizerRequest request)
        {
            var result = await _authService.RegisterOrganizerAsync(request);
            return Ok(ApiResponse<string>.SuccessResponse(result));
        }

    }
}