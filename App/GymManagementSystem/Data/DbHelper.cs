using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace GymManagementSystem.Data
{
    public static class DbHelper
    {
        // 1. جملة الاتصال بسيرفر SQL Server المحلي وقاعدة بيانات GYM
        private static readonly string ConnectionString =
            @"Server=.\SQLEXPRESS02;Database=GYM;Trusted_Connection=True;TrustServerCertificate=True;";

        // 2. دالة بترجع SqlConnection جديد (مهمة جداً لما نستخدم SqlTransaction)
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // 3. Disconnected Model: لتنفيذ SELECT وإرجاع DataTable لربطه بـ DataGridView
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
                    adapter.Fill(dt); // بيفتح الاتصال، يسحب البيانات للـ RAM، ويقفله أوتوماتيك
                    return dt;
                }
            }
        }

        // 4. لتنفيذ INSERT / UPDATE / DELETE وإرجاع عدد الصفوف المتأثرة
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

        // 5. Connected Model: لإرجاع قيمة واحدة فقط (زي COUNT أو SCOPE_IDENTITY)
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