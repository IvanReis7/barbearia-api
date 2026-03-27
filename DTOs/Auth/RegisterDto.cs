

using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Auth;

public class RegisterDto
{
    [Required(ErrorMessage = "Email é Obrigatório")]
    [EmailAddress(ErrorMessage ="Email Invalido")]
    public string Email { get; set; } = null!;
    [Required(ErrorMessage = "Senha é obrigatória")]
    [MinLength(6, ErrorMessage = "Mínimo 6 caracteres")]
    public string Password { get; set; } = null!;
    [Required(ErrorMessage = "o campo Nome é Obrigatório")]
    public string Name {get; set;}

}