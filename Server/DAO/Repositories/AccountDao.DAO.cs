using Microsoft.Data.SqlClient;
using TrangSach.Shared.DTO;

namespace TrangSach.DAO;

public class AccountDao
{
    public AuthenticatedAccountDto? FindAccount(string usernameOrEmail)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            SELECT tk.IDTaiKhoan, tk.TenDangNhap, tk.Email, vt.TenVaiTro,
                   kh.MaKH, tk.MatKhauHash, tk.TrangThai
            FROM TaiKhoan tk
            JOIN VaiTro vt ON tk.IDVaiTro = vt.IDVaiTro
            LEFT JOIN KH kh ON tk.IDTaiKhoan = kh.IDTaiKhoan
            WHERE tk.TenDangNhap = @u OR tk.Email = @u";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", usernameOrEmail.Trim());
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new AuthenticatedAccountDto(
            r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3),
            r.IsDBNull(4) ? null : r.GetString(4));
    }

    public (int Id, string UserName, string Email, string PasswordHash, string Status, string RoleName, string? CustomerId, string? EmployeeId, string? EmployeeStatus)?
        FindFullAccount(string usernameOrEmail)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            SELECT tk.IDTaiKhoan, tk.TenDangNhap, tk.Email, tk.MatKhauHash, tk.TrangThai, vt.TenVaiTro,
                   kh.MaKH, nv.MaNV, nv.TrangThaiTaiKhoan
            FROM TaiKhoan tk
            JOIN VaiTro vt ON tk.IDVaiTro = vt.IDVaiTro
            LEFT JOIN KH kh ON tk.IDTaiKhoan = kh.IDTaiKhoan
            LEFT JOIN NV nv ON tk.IDTaiKhoan = nv.IDTaiKhoan
            WHERE tk.TenDangNhap = @u OR tk.Email = @u";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", usernameOrEmail.Trim());
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return (
            r.GetInt32(0),
            r.GetString(1),
            r.GetString(2),
            r.GetString(3),
            r.GetString(4),
            r.GetString(5),
            r.IsDBNull(6) ? null : r.GetString(6),
            r.IsDBNull(7) ? null : r.GetString(7),
            r.IsDBNull(8) ? null : r.GetString(8)
        );
    }

    public (int Id, string UserName, string Email, string PasswordHash, string Status, string RoleName, string? CustomerId, string? EmployeeId, string? EmployeeStatus)?
        FindAccountWithDetails(string usernameOrEmail)
    {
        return FindFullAccount(usernameOrEmail);
    }

    public (int Id, string UserName, string Email, string Status, string RoleName, string? EmployeeStatus)?
        FindAccountForTokenValidation(int accountId)
    {
        return FindAccountById(accountId);
    }

    public (int Id, string UserName, string Email, string Status, string RoleName, string? EmployeeStatus)?
        FindAccountById(int accountId)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            SELECT tk.IDTaiKhoan, tk.TenDangNhap, tk.Email, tk.TrangThai, vt.TenVaiTro, nv.TrangThaiTaiKhoan
            FROM TaiKhoan tk
            JOIN VaiTro vt ON tk.IDVaiTro = vt.IDVaiTro
            LEFT JOIN NV nv ON tk.IDTaiKhoan = nv.IDTaiKhoan
            WHERE tk.IDTaiKhoan = @id";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", accountId);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return (
            r.GetInt32(0),
            r.GetString(1),
            r.GetString(2),
            r.GetString(3),
            r.GetString(4),
            r.IsDBNull(5) ? null : r.GetString(5)
        );
    }

    public AccountProfileDto? FindCurrentUserProfile(int accountId)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            SELECT tk.TenDangNhap, tk.Email, vt.TenVaiTro,
                   ISNULL(kh.MaKH, ISNULL(nv.MaNV, CAST(tk.IDTaiKhoan AS NVARCHAR(20)))),
                   ISNULL(kh.HoTen, ISNULL(nv.HoLot + ' ' + nv.Ten, tk.TenDangNhap)),
                   kh.SoDienThoai,
                   ISNULL(kh.DiaChiGiaoHang, nv.DiaChi)
            FROM TaiKhoan tk
            JOIN VaiTro vt ON tk.IDVaiTro = vt.IDVaiTro
            LEFT JOIN KH kh ON tk.IDTaiKhoan = kh.IDTaiKhoan
            LEFT JOIN NV nv ON tk.IDTaiKhoan = nv.IDTaiKhoan
            WHERE tk.IDTaiKhoan = @id";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", accountId);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new AccountProfileDto(
            r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4),
            r.IsDBNull(5) ? null : r.GetString(5),
            r.IsDBNull(6) ? null : r.GetString(6));
    }

    public void UpdateCustomerProfile(int accountId, string fullName, string? phoneNumber, string? address)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            IF EXISTS (SELECT 1 FROM KH WHERE IDTaiKhoan = @accId)
                UPDATE KH SET HoTen = @name, SoDienThoai = @phone, DiaChiGiaoHang = @addr WHERE IDTaiKhoan = @accId";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@accId", accountId);
        cmd.Parameters.AddWithValue("@name", fullName.Trim());
        cmd.Parameters.AddWithValue("@phone", (object?)phoneNumber ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@addr", (object?)address ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public bool ExistsUserNameOrEmail(string userName, string email, int? excludeId = null)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            SELECT 1 FROM TaiKhoan
            WHERE (TenDangNhap = @u OR Email = @e)
              AND (@ex IS NULL OR IDTaiKhoan <> @ex)";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", userName.Trim());
        cmd.Parameters.AddWithValue("@e", email.Trim());
        cmd.Parameters.AddWithValue("@ex", (object?)excludeId ?? DBNull.Value);
        return cmd.ExecuteScalar() != null;
    }

    public int? GetRoleIdByName(string roleName)
    {
        using var conn = DbConnection.Open();
        var sql = "SELECT IDVaiTro FROM VaiTro WHERE TenVaiTro = @role";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@role", roleName);
        var res = cmd.ExecuteScalar();
        return res != null ? (int)res : null;
    }

    public int CountAccountsByRole(string roleName)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            SELECT COUNT(1)
            FROM TaiKhoan tk
            JOIN VaiTro vt ON tk.IDVaiTro = vt.IDVaiTro
            WHERE vt.TenVaiTro = @role";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@role", roleName);
        return (int)(cmd.ExecuteScalar() ?? 0);
    }

    public int CreateAccount(string userName, string email, string passwordHash, int roleId, string status = "Active")
    {
        using var conn = DbConnection.Open();
        var sql = @"
            INSERT INTO TaiKhoan (TenDangNhap, Email, MatKhauHash, IDVaiTro, TrangThai)
            OUTPUT INSERTED.IDTaiKhoan
            VALUES (@u, @e, @p, @r, @s)";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", userName.Trim());
        cmd.Parameters.AddWithValue("@e", email.Trim());
        cmd.Parameters.AddWithValue("@p", passwordHash);
        cmd.Parameters.AddWithValue("@r", roleId);
        cmd.Parameters.AddWithValue("@s", status);
        return (int)(cmd.ExecuteScalar() ?? 0);
    }

    public void UpdateAccount(int accountId, string userName, string email, string? passwordHash, string? status, int? roleId)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            UPDATE TaiKhoan
            SET TenDangNhap = @u,
                Email = @e,
                MatKhauHash = COALESCE(@p, MatKhauHash),
                TrangThai = COALESCE(@s, TrangThai),
                IDVaiTro = COALESCE(@r, IDVaiTro)
            WHERE IDTaiKhoan = @id";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", accountId);
        cmd.Parameters.AddWithValue("@u", userName.Trim());
        cmd.Parameters.AddWithValue("@e", email.Trim());
        cmd.Parameters.AddWithValue("@p", (object?)passwordHash ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@s", (object?)status ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@r", (object?)roleId ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void DeleteAccount(int accountId)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("DELETE FROM TaiKhoan WHERE IDTaiKhoan = @id", conn);
        cmd.Parameters.AddWithValue("@id", accountId);
        cmd.ExecuteNonQuery();
    }

    public List<StaffRoleOptionDto> GetAllRoles()
    {
        var list = new List<StaffRoleOptionDto>();
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("SELECT TenVaiTro FROM VaiTro", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(new StaffRoleOptionDto(r.GetString(0), r.GetString(0)));
        return list;
    }
}
