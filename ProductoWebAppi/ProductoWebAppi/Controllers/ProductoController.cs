using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductoWebAppi.Entities;
using ProductoWebAppi.Services;

namespace ProductoWebAppi.Controllers
{
    [Route("api/producto")]
    [ApiController]
    public class ProductoController: ControllerBase
    {
        private readonly IProductoService _productoService;

        public ProductoController(IProductoService productoService)
        {
            _productoService = productoService;
        }

        // GET: api/producto
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ListarProductos()
        {
            var productos = await _productoService.ListarProductos();

            return Ok(productos);
        }


        // GET: api/producto/5
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            try
            {
                var producto = await _productoService.ObtenerPorID(id);

                return Ok(producto);
            }
            catch (Exception ex)
            {
                return NotFound(new
                {
                    mensaje = ex.Message
                });
            }
        }


        // POST: api/producto
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GuardarProducto([FromBody] Producto producto)
        {
            var productoGuardado =
                await _productoService.GuardarProducto(producto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = productoGuardado.Id },
                productoGuardado
            );
        }


        // PUT: api/producto/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ActualizarProducto(
            int id,
            [FromBody] Producto producto)
        {
            try
            {
                var productoActualizado =
                    await _productoService.ActualizarProducto(id, producto);

                return Ok(productoActualizado);
            }
            catch (Exception ex)
            {
                return NotFound(new
                {
                    mensaje = ex.Message
                });
            }
        }


        // PATCH: api/producto/5
        [HttpPatch("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ActualizarParcial(
            int id,
            [FromBody] Producto producto)
        {
            try
            {
                var productoActualizado =
                    await _productoService.ActualizarParcial(id, producto);

                return Ok(productoActualizado);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }


        // DELETE físico: api/producto/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EliminarProducto(int id)
        {
            var eliminado =
                await _productoService.EliminarProducto(id);

            if (!eliminado)
            {
                return NotFound(new
                {
                    mensaje = "El producto no existe"
                });
            }

            return Ok(new
            {
                mensaje = "Producto eliminado correctamente"
            });
        }


        // DELETE lógico: api/producto/logico/5
        [HttpDelete("logico/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EliminarLogico(int id)
        {
            var eliminado =
                await _productoService.EliminarLogico(id);

            if (!eliminado)
            {
                return NotFound(new
                {
                    mensaje = "El producto no existe"
                });
            }

            return Ok(new
            {
                mensaje = "Producto eliminado lógicamente"
            });
        }
    }
}
