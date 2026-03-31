using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs;

public class CreateServiceDto
{
    [Required(ErrorMessage = "O campo nome é Obrigatorio!")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Defina um valor Para o Serviço")]
    public decimal Price { get; set; }
}