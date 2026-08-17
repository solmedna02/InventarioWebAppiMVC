using FrontProducto.Models;

namespace FrontProducto.Service
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string?> Login(LoginModel login)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/auth/login",
                login
            );

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var resultado =
                await response.Content.ReadFromJsonAsync<LoginResponse>();

            return resultado?.Token;
        }

        public async Task<bool> Registrar(RegistroModel registro)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/auth/registro",
                registro
            );

            return response.IsSuccessStatusCode;
        }
    }
}
