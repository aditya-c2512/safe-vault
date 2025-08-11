namespace SafeVault.Forms;

public partial class Login : System.Web.UI.Page
{
    private string connectionString = "Server=localhost;Database=MyDB;User Id=myuser;Password=mypassword;";

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text.Trim();

        if (AuthenticateUser(username, password))
        {
            Response.Redirect("Welcome.aspx");
        }
        else
        {
            lblMessage.Text = "Invalid username or password.";
        }
    }

    private bool AuthenticateUser(string username, string password)
    {
        string hashedPassword = HashPassword(password);
        string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND PasswordHash = @PasswordHash";

        using (SqlConnection conn = new SqlConnection(connectionString))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

            conn.Open();
            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }
    }

    private string HashPassword(string password)
    {
        // Replace with PBKDF2, BCrypt, or Argon2 in production
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashBytes);
        }
    }
}