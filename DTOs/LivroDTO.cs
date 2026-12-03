using backendbiblioteca.Model;

namespace backendbiblioteca.DTOs;

public class LivroDTO
{
    public int IdLivro { get; private set; }
    public string Titulo { get; private set; }
    public string Autor{ get; private set; }
    public string Editora { get; private set; }
    public int Ano_publicacao { get; private set; }
    public int Exemplaresbiblio { get; private set; }
    public int Exemplaresdispo { get; private set; }

    public LivroDTO(
        int idLivro,
        string titulo,
        string autor,
        string editora,
        int ano_publicacao,
        int exemplaresbiblio,
        int exemplaresdispo)
    {
        IdLivro = idLivro;
        Titulo = titulo;
        Autor= autor;
        Editora = editora;
        Ano_publicacao = ano_publicacao;
        Exemplaresbiblio = exemplaresbiblio;
        Exemplaresdispo = exemplaresdispo;
    }

    public static LivroDTO DeLivro(Livro Livro)
    {
        return new LivroDTO(
            Livro.IdLivro,
            Livro.Titulo,
            Livro.Autor,
            Livro.Editora,
            Livro.Ano_publicacao,
            Livro.Quantidadetotal,
            Livro.Quantidadedisponivel
        );
    }
}