using Microsoft.Data.SqlClient;
using TrangSach.Shared.DTO;

namespace TrangSach.DAO;

public class BookDao
{
    public List<BookItemDto> GetAllBooks()
    {
        var list = new List<BookItemDto>();
        using var conn = DbConnection.Open();
        var sql = @"
            SELECT s.MaSach, s.TenSach,
                   ISNULL(
                       (SELECT STRING_AGG(CAST(tg.TenTacGia AS NVARCHAR(MAX)), N', ')
                        FROM TacGiaSach tgs
                        JOIN TacGia tg ON tgs.IDTacGia = tg.IDTacGia
                        WHERE tgs.MaSach = s.MaSach),
                       N'ChÆ°a cáº­p nháº­t'
                   ) AS TacGia,
                   ISNULL(ls.TenLoai, N'ChÆ°a phÃ¢n loáº¡i') AS TheLoai,
                   ISNULL(s.DGBan, 0) AS DGBan,
                   ISNULL(s.TrangThai, 1) AS TrangThai,
                   ISNULL(s.MoTa, N'') AS MoTa,
                   ISNULL(s.SLCo, 0) AS SLCo,
                   ISNULL(nxb.TenNhaXuatBan, N'ChÆ°a cáº­p nháº­t') AS NXB,
                   ISNULL(s.CoverImagePath, N'') AS CoverImagePath,
                   ISNULL(s.ISBN, N'') AS ISBN,
                   ISNULL(s.DVTinh, N'Cuá»‘n') AS DVTinh
            FROM Sach s
            LEFT JOIN LoaiSach ls ON s.MaLoai = ls.MaLoai
            LEFT JOIN NhaXuatBan nxb ON s.IDNhaXuatBan = nxb.IDNhaXuatBan
            ORDER BY s.TenSach";
        using var cmd = new SqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var id = r.IsDBNull(0) ? "" : r.GetString(0);
            var title = r.IsDBNull(1) ? "" : r.GetString(1);
            var author = r.IsDBNull(2) ? "ChÆ°a cáº­p nháº­t" : r.GetString(2);
            var category = r.IsDBNull(3) ? "ChÆ°a phÃ¢n loáº¡i" : r.GetString(3);
            var price = r.IsDBNull(4) ? 0m : r.GetDecimal(4);
            var isActive = !r.IsDBNull(5) && r.GetBoolean(5);
            var desc = r.IsDBNull(6) ? "" : r.GetString(6);
            var stock = r.IsDBNull(7) ? 0 : r.GetInt32(7);
            var pub = r.IsDBNull(8) ? "ChÆ°a cáº­p nháº­t" : r.GetString(8);
            var cover = r.IsDBNull(9) ? "" : r.GetString(9);
            var isbn = r.IsDBNull(10) ? "" : r.GetString(10);
            var unit = r.IsDBNull(11) ? "Cuá»‘n" : r.GetString(11);

            list.Add(new BookItemDto(
                id, title, author, category,
                price, unit,
                isActive ? "ÄANG BÃN" : "ÄÃƒ áº¨N",
                desc,
                stock,
                pub,
                cover,
                isbn));
        }
        return list;
    }

    public BookEditDetailsDto GetBookForEdit(string id)
    {
        using var conn = DbConnection.Open();
        var sql = "SELECT MaSach, TenSach, DGBan, DVTinh, MaLoai, IDNhaXuatBan, TrangThai, MoTa, CoverImagePath, ISBN, SLCo FROM Sach WHERE MaSach = @id";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        var bookId = r.IsDBNull(0) ? "" : r.GetString(0);
        var title = r.IsDBNull(1) ? "" : r.GetString(1);
        var price = r.IsDBNull(2) ? 0m : r.GetDecimal(2);
        var unit = r.IsDBNull(3) ? "Cuá»‘n" : r.GetString(3);
        var categoryId = r.IsDBNull(4) ? "" : r.GetString(4);
        var publisherId = r.IsDBNull(5) ? (int?)null : r.GetInt32(5);
        var isActive = !r.IsDBNull(6) && r.GetBoolean(6);
        var desc = r.IsDBNull(7) ? "" : r.GetString(7);
        var coverImagePath = r.IsDBNull(8) ? "" : r.GetString(8);
        var isbn = r.IsDBNull(9) ? "" : r.GetString(9);
        var stock = r.IsDBNull(10) ? 0 : r.GetInt32(10);
        r.Close();

        var authorIds = new List<int>();
        using var cmdAuthors = new SqlCommand("SELECT IDTacGia FROM TacGiaSach WHERE MaSach = @id", conn);
        cmdAuthors.Parameters.AddWithValue("@id", id);
        using var rAuthors = cmdAuthors.ExecuteReader();
        while (rAuthors.Read()) authorIds.Add(rAuthors.GetInt32(0));

        return new BookEditDetailsDto(bookId, title, price, unit, categoryId, publisherId, authorIds, isActive, desc, coverImagePath, isbn, stock);
    }

    public void InsertBook(string id, BookManagementCommandDto cmdDto)
    {
        using var conn = DbConnection.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            var sql = @"INSERT INTO Sach (MaSach, TenSach, MoTa, ISBN, SLCo, DGBan, TrangThai, DVTinh, MaLoai, IDNhaXuatBan, CoverImagePath)
                        VALUES (@id, @title, @desc, @isbn, 0, @price, @status, @unit, @catId, @pubId, @cover)";
            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@title", cmdDto.Title.Trim());
                cmd.Parameters.AddWithValue("@desc", (object)cmdDto.Description?.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@isbn", (object)cmdDto.Isbn?.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@price", cmdDto.SalePrice);
                cmd.Parameters.AddWithValue("@status", cmdDto.IsActive);
                cmd.Parameters.AddWithValue("@unit", string.IsNullOrWhiteSpace(cmdDto.Unit) ? "Cuá»‘n" : cmdDto.Unit.Trim());
                cmd.Parameters.AddWithValue("@catId", cmdDto.CategoryId);
                cmd.Parameters.AddWithValue("@pubId", (object)cmdDto.PublisherId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cover", (object)cmdDto.CoverImagePath?.Trim() ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }

            foreach (var authorId in cmdDto.AuthorIds)
            {
                using var cmdAuthor = new SqlCommand("INSERT INTO TacGiaSach (MaSach, IDTacGia) VALUES (@bookId, @authorId)", conn, tx);
                cmdAuthor.Parameters.AddWithValue("@bookId", id);
                cmdAuthor.Parameters.AddWithValue("@authorId", authorId);
                cmdAuthor.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch { tx.Rollback(); throw; }
    }

    public void UpdateBook(string id, BookManagementCommandDto cmdDto)
    {
        using var conn = DbConnection.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            var sql = @"UPDATE Sach SET TenSach = @title, MoTa = @desc, DGBan = @price, DVTinh = @unit,
                                       MaLoai = @catId, IDNhaXuatBan = @pubId, ISBN = @isbn, CoverImagePath = @cover, TrangThai = @status
                        WHERE MaSach = @id";
            using (var cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@title", cmdDto.Title.Trim());
                cmd.Parameters.AddWithValue("@desc", (object)cmdDto.Description?.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@isbn", (object)cmdDto.Isbn?.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@price", cmdDto.SalePrice);
                cmd.Parameters.AddWithValue("@unit", string.IsNullOrWhiteSpace(cmdDto.Unit) ? "Cuá»‘n" : cmdDto.Unit.Trim());
                cmd.Parameters.AddWithValue("@catId", cmdDto.CategoryId);
                cmd.Parameters.AddWithValue("@pubId", (object)cmdDto.PublisherId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cover", (object)cmdDto.CoverImagePath?.Trim() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@status", cmdDto.IsActive);
                cmd.ExecuteNonQuery();
            }

            using (var cmdDel = new SqlCommand("DELETE FROM TacGiaSach WHERE MaSach = @id", conn, tx))
            {
                cmdDel.Parameters.AddWithValue("@id", id);
                cmdDel.ExecuteNonQuery();
            }

            foreach (var authorId in cmdDto.AuthorIds)
            {
                using var cmdAuthor = new SqlCommand("INSERT INTO TacGiaSach (MaSach, IDTacGia) VALUES (@bookId, @authorId)", conn, tx);
                cmdAuthor.Parameters.AddWithValue("@bookId", id);
                cmdAuthor.Parameters.AddWithValue("@authorId", authorId);
                cmdAuthor.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch { tx.Rollback(); throw; }
    }

    public void SetBookVisibility(string id, bool isActive)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("UPDATE Sach SET TrangThai = @active WHERE MaSach = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@active", isActive);
        cmd.ExecuteNonQuery();
    }

    public bool BookHasTransactions(string bookId)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand(@"
            SELECT CASE 
                WHEN EXISTS (SELECT 1 FROM CTHD WHERE MaSach = @id) THEN 1
                WHEN EXISTS (SELECT 1 FROM CTPNH WHERE MaSach = @id) THEN 1
                ELSE 0 
            END", conn);
        cmd.Parameters.AddWithValue("@id", bookId);
        return (int)cmd.ExecuteScalar() == 1;
    }

    public void DeleteBook(string id)
    {
        using var conn = DbConnection.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            using (var cmdCart = new SqlCommand("DELETE FROM GioHang WHERE MaSach = @id", conn, tx))
            {
                cmdCart.Parameters.AddWithValue("@id", id);
                cmdCart.ExecuteNonQuery();
            }

            using (var cmdKm = new SqlCommand("DELETE FROM KMTheoSach WHERE MaSach = @id", conn, tx))
            {
                cmdKm.Parameters.AddWithValue("@id", id);
                cmdKm.ExecuteNonQuery();
            }

            using (var cmdAuthors = new SqlCommand("DELETE FROM TacGiaSach WHERE MaSach = @id", conn, tx))
            {
                cmdAuthors.Parameters.AddWithValue("@id", id);
                cmdAuthors.ExecuteNonQuery();
            }

            using (var cmdBook = new SqlCommand("DELETE FROM Sach WHERE MaSach = @id", conn, tx))
            {
                cmdBook.Parameters.AddWithValue("@id", id);
                cmdBook.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<(string BookId, string Title, decimal Price, int Stock)> GetBooksForOrder(string[] bookIds)
    {
        var list = new List<(string, string, decimal, int)>();
        if (bookIds.Length == 0) return list;
        using var conn = DbConnection.Open();
        var paramNames = new List<string>();
        for (int i = 0; i < bookIds.Length; i++) paramNames.Add($"@id{i}");
        var ids = string.Join(",", paramNames);
        var sql = $"SELECT MaSach, TenSach, DGBan, SLCo FROM Sach WHERE TrangThai = 1 AND MaSach IN ({ids})";
        using var cmd = new SqlCommand(sql, conn);
        for (int i = 0; i < bookIds.Length; i++) cmd.Parameters.AddWithValue($"@id{i}", bookIds[i]);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add((r.GetString(0), r.GetString(1), r.GetDecimal(2), r.GetInt32(3)));
        return list;
    }

    public (string BookId, string Title, string Author, decimal Price, int Stock, string CoverImagePath)? GetBookForDirectBuy(string bookId)
    {
        using var conn = DbConnection.Open();
        var sql = @"
            SELECT s.MaSach, s.TenSach,
                   ISNULL((SELECT TOP 1 tg.TenTacGia FROM TacGiaSach tgs JOIN TacGia tg ON tgs.IDTacGia = tg.IDTacGia WHERE tgs.MaSach = s.MaSach ORDER BY tg.TenTacGia), N'ChÆ°a cáº­p nháº­t'),
                   s.DGBan, s.SLCo, s.CoverImagePath
            FROM Sach s
            WHERE s.TrangThai = 1 AND s.MaSach = @id";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", bookId);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return (r.GetString(0), r.GetString(1), r.GetString(2), r.GetDecimal(3), r.GetInt32(4), r.IsDBNull(5) ? null : r.GetString(5));
    }

    public (string BookId, string Title, decimal Price, int Stock)? GetBookForCart(string bookId)
    {
        using var conn = DbConnection.Open();
        var sql = "SELECT MaSach, TenSach, DGBan, SLCo FROM Sach WHERE TrangThai = 1 AND MaSach = @id";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", bookId);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return (r.GetString(0), r.GetString(1), r.GetDecimal(2), r.GetInt32(3));
    }
}
