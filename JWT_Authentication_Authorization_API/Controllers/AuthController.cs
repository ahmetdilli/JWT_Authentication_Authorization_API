
using JWT_Authentication_Authorization_API.ApiModels.Requests;
using JWT_Authentication_Authorization_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Authentication_Authorization_API.Controllers
{
    /// <summary>
    /// AuthController, kullanıcıların kimlik doğrulama
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;
        private readonly IConfiguration _configuration;
        public AuthController(JwtService jwtService, IConfiguration configuration)
        {
            _jwtService = jwtService;
            _configuration = configuration;
        }

        /// <summary>
        /// Login icin Token Alma
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] AuthLoginRequest request)
        {
            if (request.Password != "1234" && request.UserName != "ahmet")
                return Unauthorized(new { message = "Invalid credentials" });

            // Admin kullanıcısı için kullanıcı adı ve şifreyi appsettings.json dosyasından alıyoruz
            var adminUserName = _configuration.GetSection("Jwt:AdminUserName").Value;

            var token = _jwtService.GenerateToken(request.Password, request.UserName, request.UserName == adminUserName);

            return Ok($"Token: {token}");
        }
    }
}
