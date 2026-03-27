
using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Auth;
public class LoginDto
{
    [Required(ErrorMessage = "Email Obrigatório")]
    public string Email { get; set; }
     [Required(ErrorMessage = "Password Obrigatório")]
    public string Password { get; set; }
}