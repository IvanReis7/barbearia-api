using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs;

public class CreateServiceDto
{
    [Required(ErrorMessage = "The name field is required.")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Set a value for the service.")]
    public decimal Price { get; set; }
    [Required(ErrorMessage = "Service duration not specified.")]
    public TimeSpan Duracao { get; set; }
    [Required(ErrorMessage = "select at least one professional to perform this service.")]
    public List<string> BarberIds { get; set; } = new();
}