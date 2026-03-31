using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs;

public class CreateNewBarberDto
{
    [Required(ErrorMessage = "Email é Obrigatório")]
    [EmailAddress(ErrorMessage ="Email Invalido")]
    public string Email { get; set; } = null!;
    [Required(ErrorMessage = "Senha é obrigatória")]
    [MinLength(6, ErrorMessage = "Mínimo 6 caracteres")]
    public string Password { get; set; } = null!;
    [Required(ErrorMessage = "o campo Nome é Obrigatório")]
    public string Name {get; set;}
    [Required(ErrorMessage = "o Campo Phone é obrigatorio!")]
    public string Phone { get; set; }
}