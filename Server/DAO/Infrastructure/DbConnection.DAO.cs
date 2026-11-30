using System.Data;
using Microsoft.Data.SqlClient;

namespace TrangSach.DAO;

/// <summary>
/// Quản lý kết nối SQL Server và thực thi câu lệnh SQL thuần (theo phong cách MySqlConnect trong giáo trình).
/// </summary>
public static class DbConnection
{
    public const string ConnectionString = "Server=LAPTOP-L9F9N1TE;Database=TrangSachDb;User Id=sa;Password=123456;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=true;Connect Timeout=15";

    public static string ConnectionCaption
    {
        get
        {
            var b = new SqlConnectionStringBuilder(ConnectionString);
            return $"{b.DataSource} / {b.InitialCatalog}";
        }
    }

    public static SqlConnection Create() => new(ConnectionString);

    private static bool _schemaChecked = false;
    private static readonly object _schemaLock = new();

    public static SqlConnection Open()
    {
        var conn = Create();
        conn.Open();
        if (!_schemaChecked)
        {
            lock (_schemaLock)
            {
                if (!_schemaChecked)
                {
                    EnsureDatabaseSchema(conn);
                    _schemaChecked = true;
                }
            }
        }
        return conn;
    }

    public static void TestConnection()
    {
        using var conn = Open();
        EnsureDatabaseSchema(conn);
    }

    private static void EnsureDatabaseSchema(SqlConnection conn)
    {
        try
        {
            // 1. Tự động kiểm tra và thêm cột NgaySinh vào bảng KH nếu chưa tồn tại
            var checkKhSql = @"
                IF NOT EXISTS (
                    SELECT 1 FROM sys.columns 
                    WHERE object_id = OBJECT_ID(N'dbo.KH') AND name = 'NgaySinh'
                )
                BEGIN
                    ALTER TABLE dbo.KH ADD NgaySinh DATE NULL;
                END";
            using var cmdKh = new SqlCommand(checkKhSql, conn);
            cmdKh.ExecuteNonQuery();

            // 2. Tự động kiểm tra và tạo bảng ThamSo (Table tham số - Yêu cầu 9 Đồ án)
            var checkThamSoSql = @"
                IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ThamSo')
                BEGIN
                    CREATE TABLE dbo.ThamSo (
                        TenThamSo NVARCHAR(50) NOT NULL PRIMARY KEY,
                        GiaTri NVARCHAR(255) NOT NULL,
                        MoTa NVARCHAR(255) NULL,
                        NgayCapNhat DATETIME DEFAULT GETDATE()
                    );

                    INSERT INTO dbo.ThamSo (TenThamSo, GiaTri, MoTa) VALUES
                    (N'TyLeVAT', N'10', N'Tỷ lệ thuế VAT (%)'),
                    (N'SoLuongTonToiThieu', N'5', N'Số lượng tồn tối thiểu cảnh báo'),
                    (N'TuoiToiThieuNhanVien', N'18', N'Tuổi tối thiểu của nhân viên'),
                    (N'GiamGiaToiDa', N'50', N'Phần trăm giảm giá tối đa cho phép (%)'),
                    (N'PhiVanChuyenMacDinh', N'30000', N'Phí vận chuyển mặc định (VNĐ)');
                END";
            using var cmdTs = new SqlCommand(checkThamSoSql, conn);
            cmdTs.ExecuteNonQuery();
        }
        catch
        {
            // Bỏ qua nếu không có quyền DDL hoặc cột/bảng đã có
        }
    }

    public static int ExecuteNonQuery(string sql, SqlParameter[]? parameters = null, SqlTransaction? tx = null)
    {
        if (tx != null)
        {
            using var cmd = new SqlCommand(sql, tx.Connection, tx);
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteNonQuery();
        }

        using var conn = Open();
        using var cmd2 = new SqlCommand(sql, conn);
        if (parameters != null) cmd2.Parameters.AddRange(parameters);
        return cmd2.ExecuteNonQuery();
    }

    public static object? ExecuteScalar(string sql, SqlParameter[]? parameters = null, SqlTransaction? tx = null)
    {
        if (tx != null)
        {
            using var cmd = new SqlCommand(sql, tx.Connection, tx);
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteScalar();
        }

        using var conn = Open();
        using var cmd2 = new SqlCommand(sql, conn);
        if (parameters != null) cmd2.Parameters.AddRange(parameters);
        return cmd2.ExecuteScalar();
    }
}
