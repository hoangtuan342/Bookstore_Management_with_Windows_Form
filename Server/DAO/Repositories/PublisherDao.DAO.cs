using Microsoft.Data.SqlClient;
using TrangSach.Shared.DTO;

namespace TrangSach.DAO;

public class PublisherDao
{
    public List<IdNameOptionDto> GetAllPublishers()
    {
        var list = new List<IdNameOptionDto>();
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("SELECT IDNhaXuatBan, TenNhaXuatBan FROM NhaXuatBan ORDER BY TenNhaXuatBan", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(new IdNameOptionDto(r.GetInt32(0), r.GetString(1)));
        return list;
    }

    public List<ManagerPublisherDto> GetAllPublisherDetails()
    {
        var list = new List<ManagerPublisherDto>();
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("SELECT IDNhaXuatBan, TenNhaXuatBan, DiaChi FROM NhaXuatBan ORDER BY TenNhaXuatBan", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(new ManagerPublisherDto(r.GetInt32(0), r.GetString(1), r.IsDBNull(2) ? null : r.GetString(2)));
        return list;
    }

    public int InsertPublisher(string name, string? address)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("INSERT INTO NhaXuatBan (TenNhaXuatBan, DiaChi) OUTPUT INSERTED.IDNhaXuatBan VALUES (@name, @addr)", conn);
        cmd.Parameters.AddWithValue("@name", name.Trim());
        cmd.Parameters.AddWithValue("@addr", (object?)address?.Trim() ?? DBNull.Value);
        return (int)cmd.ExecuteScalar();
    }

    public void UpdatePublisher(int id, string name, string? address)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("UPDATE NhaXuatBan SET TenNhaXuatBan = @name, DiaChi = @addr WHERE IDNhaXuatBan = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@name", name.Trim());
        cmd.Parameters.AddWithValue("@addr", (object?)address?.Trim() ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void DeletePublisher(int id)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("DELETE FROM NhaXuatBan WHERE IDNhaXuatBan = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public bool PublisherHasBooks(int id)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("SELECT COUNT(1) FROM Sach WHERE IDNhaXuatBan = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return (int)cmd.ExecuteScalar() > 0;
    }
}
