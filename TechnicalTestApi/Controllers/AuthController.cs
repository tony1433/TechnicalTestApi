using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using TechnicalTestApi.Services;
using TechnicalTestApi.Models;

namespace TechnicalTestApi.Controllers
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

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginSimpleRequest request)
        {
            var result = _authService.Login(request.Email, request.Password);

            if (result == null)
                return Unauthorized(new { message = "Usuario o contraseña incorrectos" });

            return Ok(result);
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterSimpleRequest request)
        {
            var result = _authService.Register(request.Username, request.Password, request.Email);

            if (result == null)
                return BadRequest(new { message = "El usuario ya existe" });

            return Ok(result);
        }
    }
}
