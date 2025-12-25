using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticateAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogInController : ControllerBase
    {
        private readonly IAuthenticate _tokenService;

        public LogInController(IAuthenticate tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            // 🔴 Replace with DB validation
            if (request.Username != "admin" || request.Password != "1234")
                return Unauthorized();

            var token = _tokenService.GenerateToken(
                userId: "1",
                username: request.Username,
                role: "Admin"
            );

            return Ok(new { accessToken = token });
        }
    }
}
