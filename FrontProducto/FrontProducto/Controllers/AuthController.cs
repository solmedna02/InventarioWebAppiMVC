using FrontProducto.Models;
using FrontProducto.Service;
using Microsoft.AspNetCore.Mvc;

namespace FrontProducto.Controllers
{
    public class AuthController : Controller
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel login)
        {
            var token = await _authService.Login(login);

            if (token == null)
            {
                ViewBag.Error = "Correo o contraseña incorrectos";
                return View(login);
            }

            HttpContext.Session.SetString("Token", token);

            return RedirectToAction(
                "Index",
                "Producto"
            );
        }

        [HttpPost]
        public async Task<IActionResult> Registrar(RegistroModel registro)
        {
            var resultado = await _authService.Registrar(registro);

            if (!resultado)
            {
                ViewBag.Error = "No se pudo registrar el usuario";
                return View("Registro", registro);
            }

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}
