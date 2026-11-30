namespace TrangSach.Shared.DTO;

public class SystemParameterDto
{
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public SystemParameterDto() { }

    public SystemParameterDto(string name, string value, string? description, DateTime? updatedAt)
    {
        Name = name;
        Value = value;
        Description = description;
        UpdatedAt = updatedAt;
    }
}
