using FrontProducto.Models;
using FrontProducto.Service;
using Microsoft.AspNetCore.Mvc;

namespace FrontProducto.Controllers
{
    public class ProductoController : Controller
    {
        private readonly ProductoService _productoService;

        public ProductoController(
            ProductoService productoService)
        {
            _productoService = productoService;
        }

        public async Task<IActionResult> Index()
        {
            var token =
                HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return RedirectToAction(
                    "Login",
                    "Auth"
                );
            }

            var productos =
                await _productoService.ListarProductos(token);

            return View(productos);
        }

        //MOSTRAR FORMULARIO

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        // Guarda el producto
        [HttpPost]
        public async Task<IActionResult> Guardar(Producto producto)
        {
            var token = HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var resultado =
                await _productoService.CrearProducto(producto, token);

            if (!resultado)
            {
                ViewBag.Error = "No se pudo guardar el producto";
                return View("Crear", producto);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var token = HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var producto =
                await _productoService.ObtenerPorId(id, token);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        [HttpPost]
        public async Task<IActionResult> Actualizar(Producto producto)
        {
            var token = HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var resultado =
                await _productoService.EditarProducto(
                    producto.Id,
                    producto,
                    token
                );

            if (!resultado)
            {
                ViewBag.Error = "No se pudo actualizar el producto";

                return View("Editar", producto);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var token = HttpContext.Session.GetString("Token");

            if (token == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var resultado =
                await _productoService.EliminarProducto(id, token);

            if (!resultado)
            {
                TempData["Error"] = "No se pudo eliminar el producto";
            }

            return RedirectToAction("Index");
        }

    }
}
