using Microsoft.AspNetCore.Mvc;
using MnityCars.Api.Repositories;
using MnityCars.Shared.Dtos;

namespace MnityCars.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ViaturasController : ControllerBase
{
    private readonly IViaturaRepository viaturaRepository;

    public ViaturasController(IViaturaRepository viaturaRepository)
    {
        this.viaturaRepository = viaturaRepository;
    }

    // GET api/viaturas?versaoId=1&concessionarioId=1  (público)
    // O utilizador anónimo também pode escolher a viatura; só se autentica ao finalizar a marcação.
    [HttpGet]
    public async Task<IActionResult> GetViaturas(int? versaoId = null, int? concessionarioId = null)
    {
        if (versaoId == null || concessionarioId == null)
        {
            return BadRequest("Indique o versaoId e o concessionarioId.");
        }

        var viaturas = await viaturaRepository.ObterViaturasDisponiveisAsync(
            versaoId.Value, concessionarioId.Value);

        var resultado = viaturas.Select(v => new ViaturaDto
        {
            ViaturaId = v.ViaturaId,
            ViaturaCodigoInterno = v.ViaturaCodigoInterno,
            ViaturaMatricula = v.ViaturaMatricula,
            ViaturaAno = v.ViaturaAno,
            ViaturaQuilometragem = v.ViaturaQuilometragem,
            VersaoId = v.VersaoId,
            VersaoNome = v.Versao.VersaoNome,
            ModeloNome = v.Versao.Modelo.ModeloNome,
            ConcessionarioId = v.ConcessionarioId,
            ConcessionarioNome = v.Concessionario.ConcessionarioNome
        });

        return Ok(resultado);
    }
}
