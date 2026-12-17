using MySql.Data.MySqlClient;

namespace Student_Assessment_System_with_Item_Analysis
{
    /// <summary>
    /// Database version of IAuthService (replaces DemoAuthService).
    /// Checks username + password + role against the users table.
    /// Only Active users can log in.
    /// </summary>
    public class DbAuthService : IAuthService
    {
        public bool Authenticate(string username, string password, out string role)
        {
            role = null;
            using (MySqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand("SELECT role, password FROM users WHERE username=@user AND status='Active' LIMIT 1", conn))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return false;
                        string stored = System.Convert.ToString(reader["password"]);
                        if (!PasswordHasher.Verify(password, stored)) return false;
                        role = System.Convert.ToString(reader["role"]);
                        return !string.IsNullOrWhiteSpace(role);
                    }
                }
            }
        }

        public bool Authenticate(string username, string password, string role)
        {
            using (MySqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sql = "SELECT password FROM users " +
                             "WHERE username = @user AND role = @role AND status = 'Active' LIMIT 1";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);
                    cmd.Parameters.AddWithValue("@role", role);
                    object stored = cmd.ExecuteScalar();
                    return stored != null && stored != System.DBNull.Value && PasswordHasher.Verify(password, System.Convert.ToString(stored));
                }
            }
        }
    }
}
