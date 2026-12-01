using Microsoft.Data.SqlClient;
using TrangSach.Shared.DTO;

namespace TrangSach.DAO;

/// <summary>
/// Quản lý bảng ThamSo (Đáp ứng Yêu cầu 9 trong đồ án: Table tham số)
/// </summary>
public class ParameterDao
{
    public List<SystemParameterDto> GetAllParameters()
    {
        var list = new List<SystemParameterDto>();
        using var conn = DbConnection.Open();
        var sql = "SELECT TenThamSo, GiaTri, MoTa, NgayCapNhat FROM ThamSo ORDER BY TenThamSo";
        using var cmd = new SqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new SystemParameterDto(
                r.GetString(0),
                r.GetString(1),
                r.IsDBNull(2) ? null : r.GetString(2),
                r.IsDBNull(3) ? null : r.GetDateTime(3)));
        }
        return list;
    }

    public string? GetValue(string name)
    {
        using var conn = DbConnection.Open();
        var sql = "SELECT GiaTri FROM ThamSo WHERE TenThamSo = @name";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", name);
        var res = cmd.ExecuteScalar();
        return res != null ? res.ToString() : null;
    }

    public void SetValue(string name, string value, string? description = null)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            IF EXISTS (SELECT 1 FROM ThamSo WHERE TenThamSo = @name)
                UPDATE ThamSo SET GiaTri = @val, MoTa = COALESCE(@desc, MoTa), NgayCapNhat = GETDATE() WHERE TenThamSo = @name
            ELSE
                INSERT INTO ThamSo (TenThamSo, GiaTri, MoTa, NgayCapNhat) VALUES (@name, @val, @desc, GETDATE())";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@val", value);
        cmd.Parameters.AddWithValue("@desc", (object?)description ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }
}
