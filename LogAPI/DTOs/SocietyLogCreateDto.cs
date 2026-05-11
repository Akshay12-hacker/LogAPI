namespace LogAPI.DTOs;

public sealed class SocietyLogCreateDto
{
    public string EndPoint { get; set; } = string.Empty;

    public string Request { get; set; } = string.Empty;

    public string Response { get; set; } = string.Empty;

    public string Ip { get; set; } = string.Empty;

    public string? UpdateBy { get; set; }

    public string HttpBurp { get; set; } = string.Empty;

    public string Method { get; set; } = string.Empty;
}
