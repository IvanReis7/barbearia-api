using System.ComponentModel.DataAnnotations;
using WebApi.Models;

namespace WebApi.DTOs;

public class CreateBarbershopDto
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Telefone é obrigatório")]
    public string Phone { get; set; } = null!;

    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Endereço é obrigatório")]
    public Address Address { get; set; } = null!;
}