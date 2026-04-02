namespace WebApi.DTOs.Response;

public class ServiceResponseDto
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public decimal Price { get; set; }
    public TimeSpan Duracao { get; set; }
}