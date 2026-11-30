using System.Data;
using Microsoft.Data.SqlClient;

namespace TrangSach.DAO;

/// <summary>
/// Lớp MyConnection đáp ứng trực tiếp yêu cầu số 1 trong Đề án:
/// "1. Mô hình 3-Layer ver2 (tạo class MyConnection)"
/// Cung cấp kết nối CSDL và các hàm tiện ích thực thi SQL (ExecuteNonQuery, ExecuteReader, ExecuteScalar)
/// </summary>
public static class MyConnection
{
    public static string ConnectionString => DbConnection.ConnectionString;

    public static string ConnectionCaption => DbConnection.ConnectionCaption;

    /// <summary>
    /// Mở kết nối SqlConnection mới tới cơ sở dữ liệu
    /// </summary>
    public static SqlConnection Connect() => DbConnection.Open();

    /// <summary>
    /// Lấy kết nối mới (chưa open)
    /// </summary>
    public static SqlConnection GetConnection() => DbConnection.Create();

    /// <summary>
    /// Thực thi lệnh SQL không trả về dữ liệu (INSERT, UPDATE, DELETE)
    /// </summary>
    public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
    {
        using var conn = Connect();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters != null && parameters.Length > 0)
        {
            cmd.Parameters.AddRange(parameters);
        }
        return cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Thực thi lệnh SQL trả về giá trị đơn (COUNT, SUM, MAX, SCOPE_IDENTITY)
    /// </summary>
    public static object? ExecuteScalar(string sql, params SqlParameter[] parameters)
    {
        using var conn = Connect();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters != null && parameters.Length > 0)
        {
            cmd.Parameters.AddRange(parameters);
        }
        return cmd.ExecuteScalar();
    }

    /// <summary>
    /// Thực thi truy vấn trả về DataTable
    /// </summary>
    public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
    {
        using var conn = Connect();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters != null && parameters.Length > 0)
        {
            cmd.Parameters.AddRange(parameters);
        }
        using var adapter = new SqlDataAdapter(cmd);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }
}
