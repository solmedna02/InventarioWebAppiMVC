using Microsoft.AspNetCore.Mvc;
using ProductoWebAppi.Dtos;
using ProductoWebAppi.Services;

namespace ProductoWebAppi.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController: ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("registro")]
        public async Task<IActionResult> Registro(
            RegisterDto dto)
        {
            try
            {
                await _authService.Registrar(dto);

                return Ok(new
                {
                    mensaje =
                        "Usuario registrado correctamente"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginDto dto)
        {
            try
            {
                var token =
                    await _authService.Login(dto);

                return Ok(new
                {
                    token
                });
            }
            catch (Exception ex)
            {
                return Unauthorized(new
                {
                    mensaje = ex.Message
                });
            }
        }
    }
}
