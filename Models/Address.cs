

using System.ComponentModel.DataAnnotations;

namespace WebApi.Models;
public class Address
{
    [Required(ErrorMessage = "Rua é obrigatória")]
    public string Street { get; set; } = null!;
    [Required(ErrorMessage = "Numero da Residência é obrigatória")]
    public int Number { get; set; }
    [Required(ErrorMessage = "Bairro é obrigatória")]
    public string Neighborhood { get; set; } = null!;
    [Required(ErrorMessage = "Cidade é obrigatória")]
    public string City { get; set; } = null!;
    [Required(ErrorMessage = "Estado é obrigatória")]
    public string State { get; set; } = null!;
    [Required(ErrorMessage = "Cep é obrigatória")]
    public int Cep { get; set; }
}