using LivrosAutoresMongoDb.Models;
using LivrosAutoresMongoDb.Services;
using MongoDB.Driver;

GerenciadorLivros gerenciadorLivros = new GerenciadorLivros();

async Task CadastrarLivro()
{
    Console.Clear();
    Console.WriteLine("Digite o nome do autor: ");
    string nomeAutor = Console.ReadLine()!;
    Console.WriteLine("Digite a nacionalidade do autor: ");
    string nacionalidadeAutor = Console.ReadLine()!;
    Console.WriteLine("Digite o título do livro: ");
    string tituloLivro = Console.ReadLine()!;
    Console.WriteLine("Digite o ano de lançamento do livro: ");
    string anoPublicacao = Console.ReadLine()!;
    ResultadoVerificado resultadoOperacao = await gerenciadorLivros.CadastrarLivro(nomeAutor, nacionalidadeAutor, tituloLivro, anoPublicacao);

    Console.Clear();
    Console.WriteLine(resultadoOperacao);
    Console.ReadKey();

}

async Task ListarLivros()
{
   List<LivroCompleto> livros;
   livros = await gerenciadorLivros.RetornaLivrosCompletos();
    Console.Clear();
    Console.WriteLine("#### LISVROS CADASTRADOS ####");
    if (livros.Count == 0)
    {
        Console.WriteLine("Nenhum livro cadastrado");
        Console.ReadKey();
    }
    else
    {
        foreach (LivroCompleto livroCompleto in livros)
        {
            Console.WriteLine("-------------");
            Console.WriteLine(livroCompleto);
            Console.WriteLine("-------------");
        }
        Console.ReadKey();
    }

}
async Task AtualizarTituloLivro()
{
    Console.Clear();
    Console.WriteLine("Digite o titulo do livro: ");
    string tituloLivro = Console.ReadLine()!;
    Console.WriteLine("Digite o novo título do livro: ");
    string novoTituloLivro = Console.ReadLine()!;
    ResultadoVerificado resultadoOperacao = await gerenciadorLivros.AtualizarTituloLivro( tituloLivro, novoTituloLivro);
    Console.Clear();
    Console.WriteLine(resultadoOperacao);
    Console.ReadKey();
}


async Task AtualizarAnoPublicacao()
{
    Console.Clear();
    Console.WriteLine("Digite o titulo do livro: ");
    string tituloLivro = Console.ReadLine()!;
    Console.WriteLine("Digite a atualização do ano de publicação do livro: ");
    string novoAnoLivro = Console.ReadLine()!;
    ResultadoVerificado resultadoOperacao = await gerenciadorLivros.AtualizarAnoLivro(tituloLivro, novoAnoLivro);
    Console.Clear();
    Console.WriteLine(resultadoOperacao);
    Console.ReadKey();
}

async Task AtualizarAutorLivro()
{
    Console.Clear();

    Console.WriteLine("Digite o titulo do livro: ");
    string tituloLivro = Console.ReadLine()!;
    Console.WriteLine("Digite o nome atualizado do autor do livro: ");
    string novoAutorLivro = Console.ReadLine()!;
    Console.WriteLine("Digite o pais do autor: ");
    string novoPaisAutor = Console.ReadLine()!;

    ResultadoVerificado resultadoOperacao = await gerenciadorLivros.AtualizarAutorLivro(tituloLivro, novoAutorLivro, novoPaisAutor);
    Console.Clear();
    Console.WriteLine(resultadoOperacao);
    Console.ReadKey();
}

async Task AtualizarLivro()
{
    string opcao = "0";
    do
    {
        Console.Clear();
        Console.WriteLine("#### MENU DE ATUALIZAÇÂO");
        Console.WriteLine("1 - Atualizar titulo do Livro");
        Console.WriteLine("2 - Atualizar ano de publicação do Livro");
        Console.WriteLine("3 - Atualizar Autor do Livro");
        Console.WriteLine("0 - voltar");
        opcao = Console.ReadLine()!;
        switch (opcao)
        {
            case "1":
                await AtualizarTituloLivro();
                break;
            case "2":
                await AtualizarAnoPublicacao();
                break;
            case "3":
                await AtualizarAutorLivro();
                break;
            case "0":
                Console.WriteLine("Voltando");
                Console.ReadKey();
                break;
            default:
                Console.WriteLine("Escolha uma opção válida");
                Console.ReadKey();
                break;
        }
    } while (opcao != "0");  
}
async Task DeletarLivro()
{
    Console.Clear();
    Console.WriteLine("Digite o titulo do livro: ");
    string tituloLivro = Console.ReadLine()!;
    ResultadoVerificado resultadoOperacao = await gerenciadorLivros.DeletarLivro(tituloLivro);
    Console.Clear();
    Console.WriteLine(resultadoOperacao);
    Console.ReadKey();
}


string opcao = "0";

do
{
    Console.Clear();
    Console.WriteLine("### Bem vindo ao Gerenciado de Livro ###");
    Console.WriteLine("1 - Cadastrar um novo livro");
    Console.WriteLine("2 - Atulalizar dados do livro");
    Console.WriteLine("3 - Deletar um livro do sistema");
    Console.WriteLine("4 - Listar todos os livros");
    Console.WriteLine("0 - sair");
    opcao = Console.ReadLine()!;
    switch (opcao)
    {
        case "1":
            await CadastrarLivro();
            break;
        case "2":
            await AtualizarLivro();
            break;
        case "3":
            await DeletarLivro();
            break;
        case "4":
            await ListarLivros();
            break;
        case "0":
            Console.WriteLine("Saindo...");
            Console.ReadKey();
            break;
        default:
            Console.WriteLine("Escolha uma opção válida");
            Console.ReadKey();
            break;
    }
} while (opcao != "0");
