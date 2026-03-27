using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WebApi.Models
{
    public class Scheduling
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string ClientId { get; set; }
        public string BarberId { get; set; }
        public string ServiceId { get; set; }
        public string ClientName { get; set; }
        public string BarberName { get; set; }
        public string ServiceName { get; set; }
        public decimal Valor { get; set; }
        public DateTime? Date { get; set; }

    }
}
