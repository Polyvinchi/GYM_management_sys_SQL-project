using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace GymManagementSystem.Data
{
    public static class DbHelper
    {
        // Update Server name if your local SQL Server instance differs (e.g. .\SQLEXPRESS or .)
        private static readonly string ConnectionString =
            @"Server=.\SQLEXPRESS02;Database=GYM;Trusted_Connection=True;TrustServerCertificate=True;";

        // Opens a fresh connection (used when running multiple commands or a SqlTransaction)
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // Disconnected mode: fills a DataTable via SqlDataAdapter and closes the connection automatically
        public static DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        // Connected mode: executes INSERT, UPDATE, or DELETE and returns affected row count
        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Connected mode: returns a single value (e.g. COUNT, SUM, or SCOPE_IDENTITY)
        public static object? ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}