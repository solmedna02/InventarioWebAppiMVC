using Microsoft.Data.SqlClient;

namespace ProductoWebAppi.Data
{
    public class DataInitializer
    {
        public static async Task SeedDataAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<DapperContext>();

            using var connection =
                (SqlConnection)context.CreateConnection();

            await connection.OpenAsync();

            var sql = @"
            IF NOT EXISTS (
                SELECT 1 FROM Usuarios WHERE Email = @Email
            )
            BEGIN
                INSERT INTO Usuarios (Nombre, Email, PasswordHash, Rol)
                VALUES (@Nombre, @Email, @PasswordHash, @Rol)
            END";

            using var command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@Nombre", "Admin");
            command.Parameters.AddWithValue("@Email", "admin@gmail.com");
            command.Parameters.AddWithValue(
                "@PasswordHash",
                BCrypt.Net.BCrypt.HashPassword("Admin123.")
            );
            command.Parameters.AddWithValue("@Rol", "Admin");

            await command.ExecuteNonQueryAsync();
        }
    }
}
