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
        public string Id { get; private set; }
        public string Name {  get; private set; } 
        public string Country { get; private set; }

        public Author(string name, string country)
        {
            Name = name;
            Country = country;
        }

        public void setName (string name)
        {
            this.Name = name;
        }

        public void setCountry(string country)
        {
            this.Country = country;
        }
        public override string ToString()
        {
            return $"Autor: {Name}\n" +
                $"Nacionalidade: {Country}";
        }
    }
}
