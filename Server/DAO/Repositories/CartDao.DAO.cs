using Microsoft.Data.SqlClient;

namespace TrangSach.DAO;

public class CartDao
{
    public List<(string BookId, string Title, string Author, decimal SalePrice, int AvailableStock, int Quantity, string CoverImagePath)>
        GetCartItems(string customerId)
    {
        var list = new List<(string, string, string, decimal, int, int, string)>();
        using var conn = DbConnection.Open();
        var sql = @"
            SELECT gh.MaSach, s.TenSach,
                   ISNULL((SELECT TOP 1 tg.TenTacGia FROM TacGiaSach tgs JOIN TacGia tg ON tgs.IDTacGia = tg.IDTacGia WHERE tgs.MaSach = s.MaSach ORDER BY tg.TenTacGia), N'ChÆ°a cáº­p nháº­t'),
                   s.DGBan, s.SLCo, gh.SoLuong, s.CoverImagePath
            FROM GioHang gh
            JOIN Sach s ON gh.MaSach = s.MaSach
            WHERE gh.MaKH = @cusId";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@cusId", customerId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add((
                r.GetString(0),
                r.GetString(1),
                r.GetString(2),
                r.GetDecimal(3),
                r.GetInt32(4),
                r.GetInt32(5),
                r.IsDBNull(6) ? null : r.GetString(6)
            ));
        }
        return list;
    }

    public List<(string BookId, string Title, string Author, decimal SalePrice, int AvailableStock, int Quantity, string CoverImagePath)>
        GetCustomerCart(string customerId) => GetCartItems(customerId);

    public void SetCartItem(string customerId, string bookId, int quantity)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            IF EXISTS (SELECT 1 FROM GioHang WHERE MaKH = @c AND MaSach = @b)
                UPDATE GioHang SET SoLuong = @q WHERE MaKH = @c AND MaSach = @b
            ELSE
                INSERT INTO GioHang (MaKH, MaSach, SoLuong) VALUES (@c, @b, @q)";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@c", customerId);
        cmd.Parameters.AddWithValue("@b", bookId);
        cmd.Parameters.AddWithValue("@q", quantity);
        cmd.ExecuteNonQuery();
    }

    public void RemoveCartItem(string customerId, string bookId)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("DELETE FROM GioHang WHERE MaKH = @c AND MaSach = @b", conn);
        cmd.Parameters.AddWithValue("@c", customerId);
        cmd.Parameters.AddWithValue("@b", bookId);
        cmd.ExecuteNonQuery();
    }

    public void ClearCart(string customerId)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("DELETE FROM GioHang WHERE MaKH = @c", conn);
        cmd.Parameters.AddWithValue("@c", customerId);
        cmd.ExecuteNonQuery();
    }
}
