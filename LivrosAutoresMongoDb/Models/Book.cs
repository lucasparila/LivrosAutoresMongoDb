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
        public string Id {  get; private set; }
        public string Title { get; private set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string AuthorId { get; private set; }
        public string Year { get; private set; }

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
