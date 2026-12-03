using backendbiblioteca.DTOs;
using backendbiblioteca.Services;
using Microsoft.AspNetCore.Mvc;
namespace backendbiblioteca.Controllers;

[ApiController]
[Route("api/livros")]
public class LivrosController : ControllerBase
{
    private readonly LivroService _service;
    public LivrosController(LivroService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<LivroDTO>>> Listar()
    {
        return Ok(await _service.ListarAtivosAsync());
    }
}