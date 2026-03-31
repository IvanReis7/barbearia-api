using System.ComponentModel.DataAnnotations;
using WebApi.Models;

namespace WebApi.DTOs;

public class CreateBarberDto
{
    [Required(ErrorMessage = "The name field is required.")]
    public string Name { get; set; }
    [Required(ErrorMessage = "The Phone field is required.")]
    public string Phone { get; set; }
    [Required(ErrorMessage = "The Email field is required.")]
    public string Email { get; set; }
}