using MongoDB.Bson.Serialization.Attributes;

namespace WebApi.Models
{
    public class Service
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string? Id { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public TimeSpan Duracao { get; set; }
        public string? BarbershopId { get; set; }
        public List<string> BarberIds { get; set; } = new();
    }
}
