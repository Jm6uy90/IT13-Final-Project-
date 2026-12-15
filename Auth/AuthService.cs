
using System;
using System.Configuration;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;

namespace Student_Assessment_System_with_Item_Analysis
{
    public interface IAuthService
    {
        bool Authenticate(string username, string password, string role);
    }

    public class DbAuthService : IAuthService
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings[
                "MySqlConnection"].ConnectionString;

        public bool Authenticate(string username, string password, string role)
        {
            using (MySqlConnection connection =
                   new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM users
                    WHERE username = @username
                    AND password = @password
                    AND role = @role
                    AND status = 'Active'";

                using (MySqlCommand command =
                       new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);
                    command.Parameters.AddWithValue("@role", role);

                    int result = Convert.ToInt32(command.ExecuteScalar());

                    return result > 0;
                }
            }
        }
    }
}
