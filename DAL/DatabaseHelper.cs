using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace CafeManagement.DAL
{
    public class DatabaseHelper
    {
        private static readonly string ConnectionString =
            ConfigurationManager.AppSettings["MySqlConnectionString"]
            ?? "Server=localhost;Port=3306;Database=quanlycaffe;Uid=root;Pwd=;SslMode=none;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static DataTable ExecuteQuery(string sql, MySqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            if (parameters != null) cmd.Parameters.AddRange(parameters);

            var dt = new DataTable();
            using var adapter = new MySqlDataAdapter(cmd);
            conn.Open();
            adapter.Fill(dt);
            return dt;
        }

        public static int ExecuteNonQuery(string sql, MySqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            if (parameters != null) cmd.Parameters.AddRange(parameters);

            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public static long ExecuteInsertReturnId(string sql, MySqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            if (parameters != null) cmd.Parameters.AddRange(parameters);

            conn.Open();
            cmd.ExecuteNonQuery();
            return cmd.LastInsertedId;
        }

        public static object? ExecuteScalar(string sql, MySqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            if (parameters != null) cmd.Parameters.AddRange(parameters);

            conn.Open();
            return cmd.ExecuteScalar();
        }
    }
}
