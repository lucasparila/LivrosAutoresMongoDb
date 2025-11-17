using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LivrosAutoresMongoDb.Models
{
    public class LivroCompleto
    {
        public string Titulo { get; private set; }
        public string Ano { get; private set; }
        public string NomeAutor { get; private set; }
        public string NacionalidadeAutor { get; private set; }

        public LivroCompleto(string titulo, string ano, string nomeAutor, string nacionalidadeAutor)
        {
            Titulo = titulo;
            Ano = ano;
            NomeAutor = nomeAutor;
            NacionalidadeAutor = nacionalidadeAutor;
        }

        public override string ToString()
        {
            return $"Titulo: {Titulo}\n" +
                $"Ano de publicação: {Ano}\n" +
                $"Autor: {NomeAutor}\n" +
                $"Pais: {NacionalidadeAutor}";
        }

    }
}
