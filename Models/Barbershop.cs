
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.Serialization.Attributes;

namespace WebApi.Models;

public class Barbershop
{
    [BsonId]
    [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
    public string? Id { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string OwnerUserId { get; set; } 
    public Address Address { get; set; } = null!;
}