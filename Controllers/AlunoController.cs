using backendbiblioteca.DTOs;
using backendbiblioteca.Services;
using Microsoft.AspNetCore.Mvc;
namespace backendbiblioteca.Controllers;

[ApiController]
[Route("api/aluno")]
public class AlunoController : ControllerBase
{
    private readonly AlunoService _service;
    public AlunoController(AlunoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<AlunoDTO>>> Listar()
    {
        return Ok(await _service.ListarAtivosAsync());
    }
}