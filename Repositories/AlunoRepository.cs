using backendbiblioteca.Data;
using backendbiblioteca.Model;
using Npgsql;

namespace backendbiblioteca.Repositories;

public class AlunoRepository
{
    private readonly ConexaoBanco _conexaoBanco;

    public AlunoRepository(ConexaoBanco conexaoBanco)
    {
        _conexaoBanco = conexaoBanco;
    }

    public async Task<List<Aluno>> ListarAtivosAsync()
    {
        List<Aluno> Alunos = new List<Aluno>();

        await using NpgsqlConnection conexao =
            await _conexaoBanco.CriarConexaoAsync();

        const string sql = """
            SELECT
                id_Aluno,
                nome,
                matricula,
                email,
                telefone,
                data_nascimento
            FROM Aluno
            ORDER BY nome, id_Aluno;
            """;

        await using NpgsqlCommand comando =
            new NpgsqlCommand(sql, conexao);

        await using NpgsqlDataReader leitor =
            await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            int idAluno = leitor.GetInt32(0);
            string nome = leitor.GetString(1);
            string matricula = leitor.GetString(2);
            string email = leitor.GetString(3);
            string telefone = "";
            DateOnly? dataNascimento = null;

            if (!leitor.IsDBNull(4))
            {
                telefone = leitor.GetString(4);
            }

            if (!leitor.IsDBNull(5))
            {
                dataNascimento = leitor.GetFieldValue<DateOnly>(5);
            }

            Aluno Aluno = new Aluno(
                idAluno,
                nome,
                matricula,
                email,
                telefone,
                dataNascimento
            );

            Alunos.Add(Aluno);
        }

        return Alunos;
    }
}
