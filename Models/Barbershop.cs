
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.Serialization.Attributes;

namespace WebApi.Models;

public class Barbershop
{
    [BsonId]
    [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
    public string? Id { get; set; }
    [Required(ErrorMessage = "Nome é obrigatório")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Telefone é Obrigatorio")]
    public string Phone { get; set; } = null!;
    [Required(ErrorMessage = "Email é Obrigatorio")]
    public string Email { get; set; } = null!;
    [Required]
    public Address Address { get; set; } = null!;
}