using Microsoft.Data.SqlClient;
using TrangSach.Shared.DTO;

namespace TrangSach.DAO;

public class EmployeeDao
{
    public List<ManagerEmployeeDto> GetAllEmployees()
    {
        var list = new List<ManagerEmployeeDto>();
        using var conn = DbConnection.Open();
        var sql = @"
            SELECT nv.MaNV, nv.HoLot, nv.Ten, nv.NS, nv.DiaChi, nv.TrangThaiTaiKhoan, nv.LuongCB,
                   tk.IDTaiKhoan, tk.TenDangNhap, tk.Email, ISNULL(tk.TrangThai, nv.TrangThaiTaiKhoan), vt.TenVaiTro, nv.AnhChanDung
            FROM NV nv
            LEFT JOIN TaiKhoan tk ON nv.IDTaiKhoan = tk.IDTaiKhoan
            LEFT JOIN VaiTro vt ON tk.IDVaiTro = vt.IDVaiTro
            ORDER BY nv.Ten";
        using var cmd = new SqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var id = r.GetString(0);
            var ho = r.GetString(1);
            var ten = r.GetString(2);
            var ns = r.IsDBNull(3) ? (DateOnly?)null : DateOnly.FromDateTime(r.GetDateTime(3));
            var addr = r.IsDBNull(4) ? "" : r.GetString(4);
            var status = r.GetString(5);
            var salary = r.IsDBNull(6) ? 0m : r.GetDecimal(6);
            var accId = r.IsDBNull(7) ? (int?)null : r.GetInt32(7);
            var un = r.IsDBNull(8) ? null : r.GetString(8);
            var em = r.IsDBNull(9) ? null : r.GetString(9);
            var loginStatus = r.IsDBNull(10) ? null : r.GetString(10);
            var role = r.IsDBNull(11) ? null : r.GetString(11);
            var av = r.IsDBNull(12) ? null : r.GetString(12);

            list.Add(new ManagerEmployeeDto(
                id, ho, ten, ns, av, addr, status, salary, accId, un, em, loginStatus, role));
        }
        return list;
    }

    public void InsertEmployee(SaveEmployeeDto dto, int? accountId)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            INSERT INTO NV (MaNV, HoLot, Ten, NS, DiaChi, TrangThaiTaiKhoan, LuongCB, IDTaiKhoan, AnhChanDung)
            VALUES (@id, @ho, @ten, @ns, @dc, @st, @luong, @acc, @av)";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", dto.Id);
        cmd.Parameters.AddWithValue("@ho", dto.LastName.Trim());
        cmd.Parameters.AddWithValue("@ten", dto.FirstName.Trim());
        cmd.Parameters.AddWithValue("@ns", (object?)dto.BirthDate?.ToDateTime(TimeOnly.MinValue) ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@dc", (object?)dto.Address ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@st", dto.AccountStatus);
        cmd.Parameters.AddWithValue("@luong", dto.BaseSalary);
        cmd.Parameters.AddWithValue("@acc", (object?)accountId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@av", (object?)dto.AvatarPath ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void UpdateEmployee(string id, SaveEmployeeDto dto, int? accountId)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            UPDATE NV
            SET HoLot = @ho, Ten = @ten, NS = @ns, DiaChi = @dc,
                TrangThaiTaiKhoan = @st, LuongCB = @luong,
                IDTaiKhoan = COALESCE(@acc, IDTaiKhoan),
                AnhChanDung = @av
            WHERE MaNV = @id";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@ho", dto.LastName.Trim());
        cmd.Parameters.AddWithValue("@ten", dto.FirstName.Trim());
        cmd.Parameters.AddWithValue("@ns", (object?)dto.BirthDate?.ToDateTime(TimeOnly.MinValue) ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@dc", (object?)dto.Address ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@st", dto.AccountStatus);
        cmd.Parameters.AddWithValue("@luong", dto.BaseSalary);
        cmd.Parameters.AddWithValue("@acc", (object?)accountId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@av", (object?)dto.AvatarPath ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void DeleteEmployee(string id, int? accountId)
    {
        using var conn = DbConnection.Open();
        using var tran = conn.BeginTransaction();
        try
        {
            using (var cmd = new SqlCommand("DELETE FROM NV WHERE MaNV = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            if (accountId.HasValue)
            {
                using var cmdAcc = new SqlCommand("DELETE FROM TaiKhoan WHERE IDTaiKhoan = @accId", conn, tran);
                cmdAcc.Parameters.AddWithValue("@accId", accountId.Value);
                cmdAcc.ExecuteNonQuery();
            }

            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    public bool EmployeeHasTransactions(string id)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            SELECT CASE 
                WHEN EXISTS (SELECT 1 FROM HoaDon WHERE MaNV = @id) THEN 1
                WHEN EXISTS (SELECT 1 FROM PhieuNhap WHERE MaNV = @id) THEN 1
                ELSE 0 END";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        return (int)(cmd.ExecuteScalar() ?? 0) == 1;
    }
}
