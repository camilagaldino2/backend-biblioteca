using backendbiblioteca.DTOs;
using backendbiblioteca.Model;
using backendbiblioteca.Repositories;

namespace backendbiblioteca.Services;

public class LivroService
{
    private readonly LivroRepository _repository;

    public LivroService(LivroRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<LivroDTO>> ListarAtivosAsync()
    {
        List<Livro> Livros =
            await _repository.ListarAtivosAsync();

        List<LivroDTO> LivrosDto =
            new List<LivroDTO>();

        foreach (Livro Livro in Livros)
        {
            LivroDTO LivroDto =
                LivroDTO.DeLivro(Livro);

            LivrosDto.Add(LivroDto);
        }

        return LivrosDto;
    }
  }
