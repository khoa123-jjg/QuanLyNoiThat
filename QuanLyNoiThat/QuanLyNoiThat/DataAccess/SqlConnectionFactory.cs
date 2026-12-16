
using System.Configuration;
using System.Data.SqlClient;

namespace QuanLyNoiThat.DataAccess
{
    public static class SqlConnectionFactory
    {
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings[
                "QuanLyNoiThatConnection"
            ].ConnectionString;

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
