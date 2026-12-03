using backendbiblioteca.Data;
using backendbiblioteca.Model;
using Npgsql;

namespace backendbiblioteca.Repositories;

public class LivroRepository
{
    private readonly ConexaoBanco _conexaoBanco;

    public LivroRepository(ConexaoBanco conexaoBanco)
    {
        _conexaoBanco = conexaoBanco;
    }

    public async Task<List<Livro>> ListarAtivosAsync()
    {
        List<Livro> Livros = new List<Livro>();

        await using NpgsqlConnection conexao =
            await _conexaoBanco.CriarConexaoAsync();

        const string sql = """
            SELECT
                id_Livro,
                titulo,
                autor,
                editora,
                ano_publicacao,
                quantidade_total,
                quantidade_disponivel
            FROM Livro
            ORDER BY titulo, id_Livro;
            """;

        await using NpgsqlCommand comando =
            new NpgsqlCommand(sql, conexao);

        await using NpgsqlDataReader leitor =
            await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            int idLivro = leitor.GetInt32(0);
            string titulo = leitor.GetString(1);
            string autor = leitor.GetString(2);
            string editora = leitor.GetString(3);
            int ano_publicacao = leitor.GetInt32(0);
            int quantidade_total = leitor.GetInt32(5);
            int quantidade_disponivel = leitor.GetInt32(6);

            Livro Livro = new Livro(
                idLivro,
                titulo,
                autor,
                editora,
                ano_publicacao,
                quantidade_total,
                quantidade_disponivel
            );

            Livros.Add(Livro);
        }

        return Livros;
    }
}
