using System;
using System.Data.SqlClient;

namespace SafeVault.Utilities;

public class AuthService
{
    private readonly string _connectionString;

    public AuthService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public bool Login(string username, string password)
    {
        const string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND PasswordHash = @PasswordHash";

        using (SqlConnection conn = new SqlConnection(_connectionString))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            // Parameterized query — prevents SQL injection
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(password)); // hash before checking

            conn.Open();
            int count = (int)cmd.ExecuteScalar();

            return count > 0;
        }
    }

    private string HashPassword(string password)
    {
        // For demo purposes only — replace with a strong hashing algorithm like BCrypt or PBKDF2
        using (var sha256 = System.Security.Cryptography.SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
