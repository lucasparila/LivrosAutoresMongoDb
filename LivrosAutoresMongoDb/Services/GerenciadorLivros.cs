using LivrosAutoresMongoDb.Models;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LivrosAutoresMongoDb.Services
{
    public class GerenciadorLivros
    {
        private MongoClient Conexao {  get; set; }
        private IMongoDatabase Banco { get; set; }
        private IMongoCollection<Author> Authors { get; set; }
        private IMongoCollection<Book> Books { get; set; }
        public GerenciadorLivros() { 
            Conexao = new MongoClient("mongodb://localhost:27017");
            Banco = Conexao.GetDatabase("BancoLivros");
            Authors = Banco.GetCollection<Author>("Authors");
            Books = Banco.GetCollection<Book>("Books");
        }

        public async Task<ResultadoVerificado> CadastrarLivro(string nomeAutor, string nacionalidadeAutor, string tituloLivro, string anoPublicacao)
        {
            try
            {
             
                if (string.IsNullOrWhiteSpace(nomeAutor) ||
                    string.IsNullOrWhiteSpace(tituloLivro) ||
                    string.IsNullOrWhiteSpace(nacionalidadeAutor)||
                    string.IsNullOrWhiteSpace(anoPublicacao))
                {
                    return new ResultadoVerificado(false, "ERRO: Todos os campos precisam ser preenchidos.", null);
                }
                var livroExistente = await Books.Find(b => b.Title == tituloLivro).FirstOrDefaultAsync();

                if (livroExistente != null)
                {
                    return new ResultadoVerificado(false, "ERRO: Livro já cadastrado. Não é permitido duplicação.", null);
                }
                

                Author autor = new Author(nomeAutor, nacionalidadeAutor);
                await Authors.InsertOneAsync(autor);

                var livro = new Book(tituloLivro, autor.Id, anoPublicacao);
                await Books.InsertOneAsync(livro);
                return new ResultadoVerificado(true, "SUCESSO: Livro cadastrado.", null);
            }
            catch(Exception ex) 
            {
                return new ResultadoVerificado(false, "ERRO: não foi possível se conectar ao servidor.",ex);
            }
        }


        public async Task<List<LivroCompleto>> RetornaLivrosCompletos()
        {
            try
            {
                var livros = await Books.Find(x => true).ToListAsync();
                var autores = await Authors.Find(x => true).ToListAsync();

                var livrosCompletos = new List<LivroCompleto>();

                var resultado =
                    from livro in livros
                    join autor in autores
                        on livro.AuthorId equals autor.Id
                    select new LivroCompleto(livro.Title, livro.Year, autor.Name, autor.Country);

                livrosCompletos = resultado.ToList();

                return livrosCompletos;

            }
            catch (Exception ex)
            {
                return new List<LivroCompleto>();
            }
            
        }

        public async Task<ResultadoVerificado> AtualizarTituloLivro(string tituloAtual, string tituloNovo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tituloNovo))
                {
                    return new ResultadoVerificado(false, "ERRO: O titulo não pode ser vazio.", null);
                }

                var filtro = Builders<Book>.Filter.Eq(b => b.Title, tituloAtual);

                var livro = await Books.Find(filtro).FirstOrDefaultAsync();

                if (livro == null)
                {
                    return new ResultadoVerificado(false, "ERRO: Não há nenhum autor com o titulo informado.", null);
                }

                var update = Builders<Book>.Update.Set(b => b.Title, tituloNovo);

                await Books.UpdateOneAsync(filtro, update);

                return new ResultadoVerificado(true, "SUCESSO: Titulo atualizado.", null);

            }
            catch (Exception ex)
            {
                return new ResultadoVerificado(false, "ERRO: não foi possível se conectar ao servidor.", ex);
            }
           
        }

        public async Task<ResultadoVerificado> AtualizarAnoLivro(string titulo, string anoNovo)
        {

            try
            {
                if (string.IsNullOrWhiteSpace(anoNovo))
                {
                    return new ResultadoVerificado(false, "ERRO: o ano não pode ser vazio.", null);
                }

                var filtro = Builders<Book>.Filter.Eq(b => b.Title, titulo);

                var livro = await Books.Find(filtro).FirstOrDefaultAsync();

                if (livro == null)
                {
                    return new ResultadoVerificado(false, "ERRO: Não há nenhum livro com o titulo informado.", null);
                }

                var update = Builders<Book>.Update.Set(b => b.Year, anoNovo);

                await Books.UpdateOneAsync(filtro, update);

                return new ResultadoVerificado(true, "SUCESSO: Livro atualizado.", null);

            }
            catch (Exception ex)
            {
                return new ResultadoVerificado(false, "ERRO: não foi possível se conectar ao servidor.", ex);
            }
           
        }


        public async Task<ResultadoVerificado> AtualizarAutorLivro(string tituloLivro, string nomeNovoAutor, string paisNovoAutor)
        {

            try
            {
                if (string.IsNullOrWhiteSpace(nomeNovoAutor) || string.IsNullOrWhiteSpace(paisNovoAutor))
                {
                    return new ResultadoVerificado(false, "ERRO: Os dados do autor não pode ser vazio.", null);
                }

                var filtroLivro = Builders<Book>.Filter.Eq(b => b.Title, tituloLivro);

                var livro = await Books.Find(filtroLivro).FirstOrDefaultAsync();

                if (livro == null)
                {
                    return new ResultadoVerificado(false, "ERRO: Não há nenhum livro com o titulo informado.", null);
                }

                var filtroAutor = Builders<Author>.Filter.Eq(a => a.Id, livro.AuthorId);
                var autor = await Authors.Find(filtroAutor).FirstOrDefaultAsync();
                autor.setName(nomeNovoAutor);
                autor.setCountry(paisNovoAutor);

                await Authors.ReplaceOneAsync(filtroAutor, autor);
                return new ResultadoVerificado(true, "SUCESSO: Autor atualizado.", null);

            }
            catch (Exception ex)
            {
                return new ResultadoVerificado(false, "ERRO: não foi possível se conectar ao servidor.", ex);
            }
            
        }

        public async Task<ResultadoVerificado> DeletarLivro(string tituloLivro)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tituloLivro))
                {
                    return new ResultadoVerificado(false, "O titulo do livro não pode ser vazio", null);
                }

                var filtroLivro = Builders<Book>.Filter.Eq(b => b.Title, tituloLivro);

                var livro = await Books.Find(filtroLivro).FirstOrDefaultAsync();

                if (livro == null)
                {
                    return new ResultadoVerificado(false, "Não há nenhum livro com o titulo informado", null);
                }

                var filtroAutor = Builders<Author>.Filter.Eq(a => a.Id, livro.AuthorId);

                await Books.DeleteOneAsync(filtroLivro);
                await Authors.DeleteOneAsync(filtroAutor);
                return new ResultadoVerificado(true, "O livro foi deletado com sucesso", null);

            }
            catch (Exception ex)
            {
                return new ResultadoVerificado(false, "Erro: não foi possível se conectar ao servidor", ex);
            }
        }
    }
}
