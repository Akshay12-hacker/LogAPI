namespace LogAPI.DTOs;

public sealed class SocietyLogResponseDto
{
    public int Id { get; set; }

    public string EndPoint { get; set; } = string.Empty;

    public string Request { get; set; } = string.Empty;

    public string Response { get; set; } = string.Empty;

    public string Ip { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string HttpBurp { get; set; } = string.Empty;

    public string Method { get; set; } = string.Empty;
}
