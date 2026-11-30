using Microsoft.Data.SqlClient;
using TrangSach.Shared.DTO;

namespace TrangSach.DAO;

public class AuthorDao
{
    public List<IdNameOptionDto> GetAllAuthors()
    {
        var list = new List<IdNameOptionDto>();
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("SELECT IDTacGia, TenTacGia FROM TacGia ORDER BY TenTacGia", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(new IdNameOptionDto(r.GetInt32(0), r.GetString(1)));
        return list;
    }

    public List<ManagerAuthorDto> GetAllAuthorDetails()
    {
        var list = new List<ManagerAuthorDto>();
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("SELECT IDTacGia, TenTacGia, TieuSu FROM TacGia ORDER BY TenTacGia", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(new ManagerAuthorDto(r.GetInt32(0), r.GetString(1), r.IsDBNull(2) ? null : r.GetString(2)));
        return list;
    }

    public List<ManagerAuthorDto> GetAuthorsByBookId(string bookId)
    {
        var list = new List<ManagerAuthorDto>();
        using var conn = DbConnection.Open();
        var sql = @"
            SELECT tg.IDTacGia, tg.TenTacGia, tg.TieuSu
            FROM TacGiaSach tgs
            JOIN TacGia tg ON tgs.IDTacGia = tg.IDTacGia
            WHERE tgs.MaSach = @bookId
            ORDER BY tg.TenTacGia";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@bookId", bookId);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(new ManagerAuthorDto(r.GetInt32(0), r.GetString(1), r.IsDBNull(2) ? null : r.GetString(2)));
        return list;
    }

    public int InsertAuthor(string name, string? biography)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("INSERT INTO TacGia (TenTacGia, TieuSu) OUTPUT INSERTED.IDTacGia VALUES (@name, @bio)", conn);
        cmd.Parameters.AddWithValue("@name", name.Trim());
        cmd.Parameters.AddWithValue("@bio", (object?)biography?.Trim() ?? DBNull.Value);
        return (int)cmd.ExecuteScalar();
    }

    public void UpdateAuthor(int id, string name, string? biography)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("UPDATE TacGia SET TenTacGia = @name, TieuSu = @bio WHERE IDTacGia = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@name", name.Trim());
        cmd.Parameters.AddWithValue("@bio", (object?)biography?.Trim() ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void DeleteAuthor(int id)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("DELETE FROM TacGia WHERE IDTacGia = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public bool AuthorHasBooks(int id)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("SELECT COUNT(1) FROM TacGiaSach WHERE IDTacGia = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return (int)cmd.ExecuteScalar() > 0;
    }
}
