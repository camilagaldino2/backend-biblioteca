using System.ComponentModel.DataAnnotations;

namespace backendbiblioteca.Model;

public class Livro
{
    private int _idLivro;
    private string _titulo = string.Empty;
    private string _autor = string.Empty;
    private string _editora = string.Empty;
    private int _ano_publicacao;
    private int _quantidade_total;
    private int _quantidade_disponivel;
    

    public int IdLivro
    {
        get
        {
            return _idLivro;
        }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("ID inválido.");
            }

            _idLivro = value;
        }
    }

    public string Titulo
    {
        get
        {
            return _titulo;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("O título é obrigatório.");
            }

            if (value.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "O título deve possuir no máximo 100 caracteres."
                );
            }

            _titulo = value.Trim();
        }
    }

    public string Autor
    {
        get
        {
            return _autor;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Autor obrigatório.");
            }

            value = value.Trim();

            if (value.Length > 100)
            {
                throw new ArgumentException(
                    "Autor deve possuir no máximo 100 caractéres."
                );
            }

            _autor = value;
        }
    }

    public string Editora
    {
        get
        {
            return _editora;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Editora obrigatória.");
            }

            value = value.Trim().ToLowerInvariant();

            if (value.Length > 150)
            {
                throw new ArgumentException(
                    "Editora deve possuir no máximo 150 caracteres."
                );
            }

            _editora = value;
        }
    }

    public int Ano_publicacao
    {
        get
        {
            return _ano_publicacao;
        }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Ano inválido.");
            }

            _ano_publicacao = value;
        }
    }

    public int Quantidadetotal
    {
        get
        {
            return _quantidade_total;
        }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Ano inválido.");
            }

            _quantidade_total = value;
        }
    }

    public int Quantidadedisponivel
   {
        get
        {
            return _quantidade_disponivel;
        }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Ano inválido.");
            }

            _quantidade_disponivel = value;
        }
    }


    public Livro(
        int idLivro,
        string titulo,
        string autor,
        string editora,
        int ano_publicacao,
        int quantidade_total,
        int quantidade_disponivel)
    {
        IdLivro = idLivro;
        Titulo = titulo;
        Autor = autor;
        Editora = editora;
        Ano_publicacao = ano_publicacao;
        Quantidadetotal = quantidade_total;
        Quantidadedisponivel = quantidade_disponivel;
    }

    public Livro(
        string titulo,
        string autor,
        string editora,
        int ano_publicacao,
        int quantidade_total,
        int quantidade_disponivel)
    {
        IdLivro = 0;
        Titulo = titulo;
        Autor = autor;
        Editora = editora;
        Ano_publicacao = ano_publicacao;
        Quantidadetotal = _quantidade_total;
        Quantidadedisponivel = _quantidade_disponivel;
    }
}