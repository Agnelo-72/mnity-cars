using Microsoft.AspNetCore.Mvc;
using MnityCars.Api.Repositories;
using MnityCars.Shared.Dtos;

namespace MnityCars.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ModelosController : ControllerBase
{
    private readonly IModeloRepository modeloRepository;

    public ModelosController(IModeloRepository modeloRepository)
    {
        this.modeloRepository = modeloRepository;
    }

    // GET api/modelos  (público: o utilizador anónimo também vê o catálogo)
    [HttpGet]
    public async Task<IActionResult> GetModelos()
    {
        var modelos = await modeloRepository.GetModelosAsync();

        var resultado = modelos.Select(m => new ModeloDto
        {
            ModeloId = m.ModeloId,
            ModeloNome = m.ModeloNome,
            ModeloDescricao = m.ModeloDescricao,
            ModeloImagemURL = m.ModeloImagemURL
        });

        return Ok(resultado);
    }
}
