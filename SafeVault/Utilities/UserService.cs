namespace SafeVault.Utilities;

using System;
using System.Data.SqlClient;
using System.Security.Cryptography;

public class UserService
{
    private readonly string _connectionString;

    public UserService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public bool RegisterUser(string username, string password, string email)
    {
        // Generate a salt
        byte[] salt = GenerateSalt();

        // Hash password with salt
        byte[] hash = HashPassword(password, salt);

        // Store username, email, hash, and salt in DB
        const string query = "INSERT INTO Users (Username, Email, PasswordHash, Salt) VALUES (@Username, @Email, @PasswordHash, @Salt)";

        using (SqlConnection conn = new SqlConnection(_connectionString))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@PasswordHash", Convert.ToBase64String(hash));
            cmd.Parameters.AddWithValue("@Salt", Convert.ToBase64String(salt));

            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            return rows > 0;
        }
    }

    private byte[] GenerateSalt(int size = 16)
    {
        byte[] salt = new byte[size];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }
        return salt;
    }

    private byte[] HashPassword(string password, byte[] salt, int iterations = 10000, int hashByteSize = 32)
    {
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
        {
            return pbkdf2.GetBytes(hashByteSize);
        }
    }
}
