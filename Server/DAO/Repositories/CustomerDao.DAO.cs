using Microsoft.Data.SqlClient;
using TrangSach.Shared.DTO;

namespace TrangSach.DAO;

public class CustomerDao
{
    public List<ManagerCustomerDto> GetAllCustomers()
    {
        var list = new List<ManagerCustomerDto>();
        using var conn = DbConnection.Open();
        var sql = @"
            SELECT kh.MaKH, kh.HoTen, kh.NgaySinh, kh.SoDienThoai, kh.DiaChiGiaoHang,
                   kh.IDTaiKhoan, tk.TenDangNhap, tk.Email, tk.TrangThai
            FROM KH kh
            LEFT JOIN TaiKhoan tk ON kh.IDTaiKhoan = tk.IDTaiKhoan
            ORDER BY kh.HoTen";
        using var cmd = new SqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var id = r.GetString(0);
            var name = r.IsDBNull(1) ? "" : r.GetString(1);
            var birth = r.IsDBNull(2) ? (DateOnly?)null : DateOnly.FromDateTime(r.GetDateTime(2));
            var phone = r.IsDBNull(3) ? "" : r.GetString(3);
            var addr = r.IsDBNull(4) ? "" : r.GetString(4);
            var accId = r.IsDBNull(5) ? (int?)null : r.GetInt32(5);
            var uName = r.IsDBNull(6) ? "" : r.GetString(6);
            var email = r.IsDBNull(7) ? "" : r.GetString(7);
            var accStatus = r.IsDBNull(8) ? "Active" : r.GetString(8);

            list.Add(new ManagerCustomerDto(id, name, birth, phone, addr, accId, uName, email, accStatus));
        }
        return list;
    }

    public void InsertCustomer(SaveCustomerDto dto, int? accountId)
    {
        using var conn = DbConnection.Open();
        var sql = @"INSERT INTO KH (MaKH, HoTen, NgaySinh, SoDienThoai, DiaChiGiaoHang, IDTaiKhoan)
                    VALUES (@id, @name, @birth, @phone, @addr, @accId)";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", dto.Id ?? string.Empty);
        cmd.Parameters.AddWithValue("@name", dto.FullName.Trim());
        cmd.Parameters.AddWithValue("@birth", dto.BirthDate.HasValue ? dto.BirthDate.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value);
        cmd.Parameters.AddWithValue("@phone", (object?)dto.PhoneNumber ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@addr", (object?)dto.Address ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@accId", (object?)accountId ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void EnsureCustomerRecord(string id, string fullName, string? phoneNumber, string? shippingAddress)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            IF NOT EXISTS (SELECT 1 FROM KH WHERE MaKH = @id)
                INSERT INTO KH (MaKH, HoTen, SoDienThoai, DiaChiGiaoHang, IDTaiKhoan)
                VALUES (@id, @name, @phone, @addr, NULL);
            ELSE
            BEGIN
                UPDATE KH
                SET HoTen = CASE WHEN @name <> 'Khách vãng lai' AND @name <> '' THEN @name ELSE HoTen END,
                    SoDienThoai = COALESCE(@phone, SoDienThoai),
                    DiaChiGiaoHang = COALESCE(@addr, DiaChiGiaoHang)
                WHERE MaKH = @id;
            END";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@name", string.IsNullOrWhiteSpace(fullName) ? "Khách vãng lai" : fullName.Trim());
        cmd.Parameters.AddWithValue("@phone", (object?)phoneNumber ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@addr", (object?)shippingAddress ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void UpdateCustomer(string id, SaveCustomerDto dto, int? accountId)
    {
        using var conn = DbConnection.Open();
        var sql = @"UPDATE KH SET HoTen = @name, NgaySinh = @birth, SoDienThoai = @phone, DiaChiGiaoHang = @addr, IDTaiKhoan = @accId
                    WHERE MaKH = @id";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@name", dto.FullName.Trim());
        cmd.Parameters.AddWithValue("@birth", dto.BirthDate.HasValue ? dto.BirthDate.Value.ToDateTime(TimeOnly.MinValue) : DBNull.Value);
        cmd.Parameters.AddWithValue("@phone", (object?)dto.PhoneNumber ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@addr", (object?)dto.Address ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@accId", (object?)accountId ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void DeleteCustomer(string id, int? accountId)
    {
        using var conn = DbConnection.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            using (var cmd = new SqlCommand("DELETE FROM KH WHERE MaKH = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            if (accountId.HasValue)
            {
                using var cmdAcc = new SqlCommand("DELETE FROM TaiKhoan WHERE IDTaiKhoan = @accId", conn, tx);
                cmdAcc.Parameters.AddWithValue("@accId", accountId.Value);
                cmdAcc.ExecuteNonQuery();
            }
            tx.Commit();
        }
        catch { tx.Rollback(); throw; }
    }

    public bool CustomerHasOrders(string id)
    {
        using var conn = DbConnection.Open();
        var sql = "SELECT COUNT(1) FROM HD WHERE MaKH = @id";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        return (int)cmd.ExecuteScalar() > 0;
    }
}
