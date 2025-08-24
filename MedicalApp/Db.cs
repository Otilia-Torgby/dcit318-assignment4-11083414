using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace MedicalApp
{
    internal static class Db
    {
        private static readonly string _cs =
            ConfigurationManager.ConnectionStrings["MedicalDb"].ConnectionString;

        public static SqlConnection GetConn() => new SqlConnection(_cs);

        public static SqlCommand Cmd(SqlConnection conn, string sql,
                                     CommandType type = CommandType.Text)
        {
            var cmd = new SqlCommand(sql, conn) { CommandType = type };
            return cmd;
        }
    }
}
