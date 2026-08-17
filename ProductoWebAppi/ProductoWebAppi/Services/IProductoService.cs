using ProductoWebAppi.Entities;

namespace ProductoWebAppi.Services
{
    public interface IProductoService
    {
        Task<List<Producto>> ListarProductos();
        Task<Producto> ObtenerPorID(int id);
        Task<Producto> ActualizarProducto(int id, Producto producto);
        Task<Producto> ActualizarParcial(int id, Producto producto);
        Task<bool> EliminarProducto(int id);
        Task<Producto> GuardarProducto(Producto producto);

        Task<bool> EliminarLogico(int id);
        
    }
}
