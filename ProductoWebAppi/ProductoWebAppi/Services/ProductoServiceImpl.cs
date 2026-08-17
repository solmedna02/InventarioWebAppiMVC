using Dapper;
using ProductoWebAppi.Data;
using ProductoWebAppi.Entities;

namespace ProductoWebAppi.Services
{
    public class ProductoServiceImpl : IProductoService
    {
        private readonly DapperContext _repoContext;
        public ProductoServiceImpl(DapperContext dapperContext)
        {
            _repoContext = dapperContext;
        }

        public async Task<Producto> ActualizarParcial(int id, Producto producto)
        {
            var campos = new List<string>();
            var parametros = new DynamicParameters();

            parametros.Add("Id", id);

            if (producto.Nombre != null)
            {
                campos.Add("Nombre = @Nombre");
                parametros.Add("Nombre", producto.Nombre);
            }

            if (producto.Categoria != null)
            {
                campos.Add("Categoria = @Categoria");
                parametros.Add("Categoria", producto.Categoria);
            }

            if (producto.Stock != null)
            {
                campos.Add("Stock = @Stock");
                parametros.Add("Stock", producto.Stock);

                campos.Add("Estado = @Estado");
                parametros.Add("Estado", CalcularEstado((int)producto.Stock));
            }

            if (producto.Precio != 0)
            {
                campos.Add("Precio = @Precio");
                parametros.Add("Precio", producto.Precio);
            }

            if (campos.Count == 0)
            {
                throw new Exception("No se enviaron campos para actualizar");
            }

            var query = $@"
                UPDATE Productos
                SET {string.Join(", ", campos)}
                WHERE Id = @Id
            ";

            using var connection = _repoContext.CreateConnection();

            var filas = await connection.ExecuteAsync(query, parametros);

            if (filas == 0)
            {
                throw new Exception("El producto no existe");
            }

            return await ObtenerPorID(id);
        }

        public async Task<Producto> ActualizarProducto(int id, Producto producto)
        {
            producto.Estado = CalcularEstado(producto.Stock);

            var query = @"
                UPDATE Productos
                SET Nombre = @Nombre,
                    Categoria = @Categoria,
                    Stock = @Stock,
                    Precio = @Precio,
                    Estado = @Estado
                WHERE Id = @Id
            ";

            using var connection = _repoContext.CreateConnection();

            var filas = await connection.ExecuteAsync(query, new
            {
                Id = id,
                producto.Nombre,
                producto.Categoria,
                producto.Stock,
                producto.Precio,
                producto.Estado
            });

            if (filas == 0)
            {
                throw new Exception("El producto no existe");
            }

            producto.Id = id;

            return producto;
        }

        public async Task<bool> EliminarLogico(int id)
        {
            var query = @"
                UPDATE Productos
                SET Activo = 0
                WHERE Id = @Id
                AND Activo = 1

            ";

            using var connection = _repoContext.CreateConnection();

            var filas = await connection.ExecuteAsync(
                query,
                new { Id = id }
            );

            return filas > 0;
        }

        public async Task<bool> EliminarProducto(int id)
        {
            var query = "DELETE FROM Productos WHERE Id = @Id";

            using var connection = _repoContext.CreateConnection();

            var filas = await connection.ExecuteAsync(
                query,
                new { Id = id }
            );

            return filas > 0;
        }

        public async Task<Producto> GuardarProducto(Producto producto)
        {
            producto.Estado = CalcularEstado(producto.Stock);

            var query = @"
                INSERT INTO Productos
                (Nombre, Categoria, Stock, Precio, Estado)
                VALUES
                (@Nombre, @Categoria, @Stock, @Precio, @Estado);

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            using var connection = _repoContext.CreateConnection();

            var id = await connection.QuerySingleAsync<int>(query, producto);

            producto.Id = id;

            return producto;
        }

        public async Task<List<Producto>> ListarProductos()
        {
            var query = @"
                SELECT *
                FROM Productos
                WHERE Activo = 1
            ";

            using var connection = _repoContext.CreateConnection();

            var productos = await connection.QueryAsync<Producto>(query);

            return productos.ToList();
        }

        public async Task<Producto> ObtenerPorID(int id)
        {
            var query = @"
                SELECT *
                FROM Productos
                WHERE Id = @Id
                AND Activo = 1
            ";

            using var connection = _repoContext.CreateConnection();

            var producto =
                await connection.QuerySingleOrDefaultAsync<Producto>(
                    query,
                    new { Id = id }
                );

            if (producto == null)
            {
                throw new Exception("El producto no existe");
            }

            return producto;
        }


        private Estado CalcularEstado(int stock)
        {
            if (stock < 5)
            {
                return Estado.Critico;
            }
            else if (stock <= 10)
            {
                return Estado.Bajo;
            }
            else
            {
                return Estado.Disponible;
            }
        }
    }
}
