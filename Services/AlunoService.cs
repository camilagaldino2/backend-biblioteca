using backendbiblioteca.DTOs;
using backendbiblioteca.Model;
using backendbiblioteca.Repositories;

namespace backendbiblioteca.Services;

public class AlunoService
{
    private readonly AlunoRepository _repository;

    public AlunoService(AlunoRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<AlunoDTO>> ListarAtivosAsync()
    {
        List<Aluno> Alunos =
            await _repository.ListarAtivosAsync();

        List<AlunoDTO> AlunosDto =
            new List<AlunoDTO>();

        foreach (Aluno Aluno in Alunos)
        {
            AlunoDTO AlunoDto =
                AlunoDTO.DeAluno(Aluno);

            AlunosDto.Add(AlunoDto);
        }

        return AlunosDto;
    }
  }
