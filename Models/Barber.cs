using MongoDB.Bson.Serialization.Attributes;

namespace WebApi.Models
{
    public class Barber
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonElement("Name")]
        public string Name {  get; set; }
        public string Phone {  get; set; }
        public string Email {  get; set; }
    }
}
 