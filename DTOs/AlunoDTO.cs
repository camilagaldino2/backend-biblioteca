using backendbiblioteca.Model;

namespace backendbiblioteca.DTOs;

public class AlunoDTO
{
    public int IdAluno { get; private set; }
    public string Matricula { get; private set; }
    public string Nome { get; private set; }
    public string Email { get; private set; }
    public string? Telefone { get; private set; }
    public DateOnly? DataNascimento { get; private set; }

    public AlunoDTO(
        int idAluno,
        string matricula,
        string nome,
        string email,
        string? telefone,
        DateOnly? data_nascimento)
    
    {
        IdAluno = idAluno;
        Matricula = matricula;
        Nome = nome;
        Email = email;
        Telefone = telefone;
        DataNascimento = data_nascimento;
    }

    public static AlunoDTO DeAluno(Aluno Aluno)
    {
        return new AlunoDTO(
            Aluno.IdAluno,
            Aluno.Matricula,
            Aluno.Nome,
            Aluno.Email,
            Aluno.Telefone,
            Aluno.DataNascimento
        );
    }
}