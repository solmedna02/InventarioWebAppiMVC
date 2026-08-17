using FrontProducto.Models;
using System.Net.Http.Headers;

namespace FrontProducto.Service
{
    public class ProductoService
    {
        private readonly HttpClient _httpClient;

        public ProductoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Producto>> ListarProductos(
            string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token
                );

            var productos =
                await _httpClient.GetFromJsonAsync<List<Producto>>(
                    "api/producto"
                );

            return productos ?? new List<Producto>();
        }

        public async Task<bool> CrearProducto(
            Producto producto,
            string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response =
                await _httpClient.PostAsJsonAsync(
                    "api/producto",
                    producto
                );

            return response.IsSuccessStatusCode;
        }

        public async Task<Producto?> ObtenerPorId(int id, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync($"api/producto/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<Producto>();
        }


        public async Task<bool> EditarProducto(
            int id,
            Producto producto,
            string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.PutAsJsonAsync(
                $"api/producto/{id}",
                producto
            );

            return response.IsSuccessStatusCode;
        }


        public async Task<bool> EliminarProducto(int id, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.DeleteAsync(
                $"api/producto/logico/{id}"
            );

            return response.IsSuccessStatusCode;
        }
    }
}
