using System.ComponentModel.DataAnnotations;

namespace backendbiblioteca.Model;

public class Aluno
{
    private int _idAluno;
    private string _matricula = string.Empty;
    private string _nome = string.Empty;
    private string _email = string.Empty;
    private string? _telefone;
    private DateOnly? _data_nascimento;

    public int IdAluno
    {
        get
        {
            return _idAluno;
        }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("ID inválido.");
            }

            _idAluno = value;
        }
    }

    public string Nome
    {
        get
        {
            return _nome;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Nome obrigatório.");
            }

            if (value.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Nome deve possuir no máximo 100 caracteres."
                );
            }

            _nome = value.Trim();
        }
    }

    public string Matricula
    {
        get
        {
            return _matricula;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Número de matrícula obrigatório.");
            }

            if (value.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Número de matrícula deve possuir no máximo 4 caracteres."
                );
            }

            _matricula = value.Trim();
        }
    }


    public string Email
    {
        get
        {
            return _email;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("E-mail obrigatório.");
            }

            value = value.Trim().ToLowerInvariant();

            if (value.Length > 150)
            {
                throw new ArgumentException(
                    "E-mail deve possuir no máximo 150 caracteres."
                );
            }

            if (!new EmailAddressAttribute().IsValid(value))
            {
                throw new ArgumentException("E-mail inválido.");
            }

            _email = value;
        }
    }

    public string? Telefone
    {
        get
        {
            return _telefone;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _telefone = null;
            }
            else
            {
                if (value.Trim().Length > 15)
                {
                    throw new ArgumentException(
                        "Telefone deve possuir no máximo 15 caracteres."
                    );
                }

                _telefone = value.Trim();
            }
        }
    }

    public DateOnly? DataNascimento
    {
        get
        {
            return _data_nascimento;
        }
        private set
        {
            if (value > DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException(
                    "Data de nascimento não pode ser futura."
                );
            }

            _data_nascimento = value;
        }
    }

    public Aluno(
        int idAluno,
        string matricula,
        string nome,
        string email,
        string? telefone,
        DateOnly? data_nascimento)
    {
        IdAluno = idAluno;
        Nome = nome;
        Matricula = matricula;
        Email = email;
        Telefone = telefone;
        DataNascimento = data_nascimento;
    }
    public Aluno(
        string nome,
        string matricula,
        string email,
        string? telefone,
        DateOnly? data_nascimento)
    {
        IdAluno = 0;
        Nome = nome;
        Matricula = matricula;
        Email = email;
        Telefone = telefone;
        DataNascimento = data_nascimento;
    }
}