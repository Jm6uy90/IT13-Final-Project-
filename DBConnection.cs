using System.Configuration;
using MySql.Data.MySqlClient;

namespace Student_Assessment_System_with_Item_Analysis
{
    public static class DBConnection
    {
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["db"].ConnectionString;

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
