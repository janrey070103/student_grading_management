using MySql.Data.MySqlClient;
using StudentManagementSystem.Config;

namespace StudentManagementSystem.Data
{
    public static class MySqlConnectionFactory
    {
        public static MySqlConnection CreateConnection()
        {
            return new MySqlConnection(DbConfig.ConnectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (var connection = CreateConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using (var connection = CreateConnection())
                {
                    connection.Open();
                    errorMessage = string.Empty;
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
