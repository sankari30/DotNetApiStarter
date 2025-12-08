using DotNetApiStarter.Api.Models;
using DotNetApiStarter.Api.Models.Common;
using DotNetApiStarter.Api.Services;
using DotNetApiStarter.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DotNetApiStarter.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;

        public AuthController(IAuthService authService, IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest model)
        {
            try
            {
                var user = await _userService.RegisterAsync(model.Username, model.Password, model.Role);
                return Ok("User created successfully".ToSuccess());
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest model)
        {
            var user = await _userService.ValidateUserAsync(model.Username, model.Password);
            if (user == null) return Unauthorized("Invalid username or password");

            var token = _authService.GenerateJwtToken(user.Username, user.Role);
            return Ok(new { Token = token }.ToSuccess());
        }
    }
}
