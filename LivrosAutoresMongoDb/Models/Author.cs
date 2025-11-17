using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LivrosAutoresMongoDb.Models
{
    public class Author
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Name {  get; set; } 
        public string Country { get; set; }

        public Author(string name, string country)
        {
            Name = name;
            Country = country;
        }

        public override string ToString()
        {
            return $"Autor: {Name}\n" +
                $"Nacionalidade: {Country}";
        }
    }
}
