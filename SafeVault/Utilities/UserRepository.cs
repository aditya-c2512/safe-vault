using System;
using System.Data;
using System.Data.SqlClient;

amespace SafeVault.Utilities;

public class UserRepository
{
    private readonly string _connectionString;

    public UserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DataTable GetUserByUsername(string username)
    {
        const string query = "SELECT UserId, Username, Email, CreatedAt FROM Users WHERE Username = @Username";

        using (SqlConnection conn = new SqlConnection(_connectionString))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            // Always use parameters to prevent SQL injection
            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;

            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                DataTable resultTable = new DataTable();
                adapter.Fill(resultTable);
                return resultTable;
            }
        }
    }
}
