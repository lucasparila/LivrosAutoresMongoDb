using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LivrosAutoresMongoDb.Models
{
    public class Book
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id {  get; set; }
        public string Title { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string AuthorId { get; set; }
        public string Year { get; set; }

        public Book(string title, string authorId, string year)
        {
            Title = title;
            AuthorId = authorId;
            Year = year;
        }

        public override string ToString()
        {
            return $"Título: {Title}\n" +
                $"Ano de publicação: {Year}\n";
        }

    }
}
