using Microsoft.Data.SqlClient;
using TrangSach.Shared.DTO;

namespace TrangSach.DAO;

public class CategoryDao
{
    public List<CategoryOptionDto> GetAllCategories()
    {
        var list = new List<CategoryOptionDto>();
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("SELECT MaLoai, TenLoai FROM LoaiSach ORDER BY TenLoai", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(new CategoryOptionDto(r.GetString(0), r.GetString(1)));
        return list;
    }

    public List<ManagerCategoryDto> GetAllCategoryDetails()
    {
        var list = new List<ManagerCategoryDto>();
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("SELECT MaLoai, TenLoai FROM LoaiSach ORDER BY TenLoai", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(new ManagerCategoryDto(r.GetString(0), r.GetString(1)));
        return list;
    }

    public void InsertCategory(string id, string name)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("INSERT INTO LoaiSach (MaLoai, TenLoai) VALUES (@id, @name)", conn);
        cmd.Parameters.AddWithValue("@id", id.Trim());
        cmd.Parameters.AddWithValue("@name", name.Trim());
        cmd.ExecuteNonQuery();
    }

    public void UpdateCategory(string id, string name)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("UPDATE LoaiSach SET TenLoai = @name WHERE MaLoai = @id", conn);
        cmd.Parameters.AddWithValue("@id", id.Trim());
        cmd.Parameters.AddWithValue("@name", name.Trim());
        cmd.ExecuteNonQuery();
    }

    public void DeleteCategory(string id)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("DELETE FROM LoaiSach WHERE MaLoai = @id", conn);
        cmd.Parameters.AddWithValue("@id", id.Trim());
        cmd.ExecuteNonQuery();
    }

    public bool CategoryExists(string id)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("SELECT COUNT(1) FROM LoaiSach WHERE MaLoai = @id", conn);
        cmd.Parameters.AddWithValue("@id", id.Trim());
        return (int)cmd.ExecuteScalar() > 0;
    }

    public bool CategoryHasBooks(string id)
    {
        using var conn = DbConnection.Open();
        using var cmd = new SqlCommand("SELECT COUNT(1) FROM Sach WHERE MaLoai = @id", conn);
        cmd.Parameters.AddWithValue("@id", id.Trim());
        return (int)cmd.ExecuteScalar() > 0;
    }
}
