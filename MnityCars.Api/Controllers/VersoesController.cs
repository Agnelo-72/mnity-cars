using Microsoft.AspNetCore.Mvc;
using MnityCars.Api.Repositories;
using MnityCars.Data.Entities;
using MnityCars.Shared.Dtos;

namespace MnityCars.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VersoesController : ControllerBase
{
    private readonly IVersaoRepository versaoRepository;

    public VersoesController(IVersaoRepository versaoRepository)
    {
        this.versaoRepository = versaoRepository;
    }

    // Converte uma versão (entidade) no DTO enviado ao frontend
    private static VersaoDto ParaDto(Versao v)
    {
        return new VersaoDto
        {
            VersaoId = v.VersaoId,
            VersaoNome = v.VersaoNome,
            VersaoDescricao = v.VersaoDescricao,
            VersaoPreco = v.VersaoPreco,
            VersaoImagemURL = v.VersaoImagemURL,
            ModeloId = v.ModeloId,
            ModeloNome = v.Modelo.ModeloNome,
            TipoViatura = v.TipoViatura.TipoViaturaNome,
            TipoEnergia = v.TipoEnergia.TipoEnergiaNome
        };
    }

    // GET api/versoes?modeloId=1       versões de um modelo
    // GET api/versoes?categoriaId=2    versões de uma categoria
    // (público)
    [HttpGet]
    public async Task<IActionResult> GetVersoes(int? modeloId = null, int? categoriaId = null)
    {
        IEnumerable<Versao> versoes;

        if (modeloId != null)
        {
            versoes = await versaoRepository.ObterVersoesPorModeloAsync(modeloId.Value);
        }
        else if (categoriaId != null)
        {
            versoes = await versaoRepository.ObterVersoesPorCategoriaAsync(categoriaId.Value);
        }
        else
        {
            return BadRequest("Indique o modeloId ou a categoriaId.");
        }

        return Ok(versoes.Select(ParaDto));
    }

    // GET api/versoes/destaque  (público): uma versão diferente de cada vez que é chamado
    [HttpGet("destaque")]
    public async Task<IActionResult> GetDestaque()
    {
        var versao = await versaoRepository.ObterVersaoDestaqueAsync();

        if (versao is null)
        {
            return NotFound("Não há viaturas disponíveis para destaque.");
        }

        return Ok(ParaDto(versao));
    }

    // GET api/versoes/3  (público)
    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetalhesVersao(int id)
    {
        var versao = await versaoRepository.ObterDetalhesVersaoAsync(id);

        if (versao is null)
        {
            return NotFound($"Versão com id {id} não encontrada!");
        }

        var resultado = new VersaoDetalheDto
        {
            VersaoId = versao.VersaoId,
            VersaoNome = versao.VersaoNome,
            VersaoDescricao = versao.VersaoDescricao,
            VersaoPreco = versao.VersaoPreco,
            VersaoImagemURL = versao.VersaoImagemURL,
            ModeloId = versao.ModeloId,
            ModeloNome = versao.Modelo.ModeloNome,
            TipoViatura = versao.TipoViatura.TipoViaturaNome,
            TipoEnergia = versao.TipoEnergia.TipoEnergiaNome,

            Caracteristicas = versao.VersoesCaracteristicas
                .OrderBy(vc => vc.CaracteristicaId)
                .Select(vc => new CaracteristicaDto
                {
                    Nome = vc.Caracteristica.CaracteristicaNome,
                    Valor = vc.VersaoCaracteristicaValor
                })
                .ToList(),

            // vários exemplares da mesma versão podem estar no mesmo concessionário,
            // por isso agrupa-se para cada concessionário aparecer só uma vez
            Concessionarios = versao.Viaturas
                .Select(x => x.Concessionario)
                .DistinctBy(c => c.ConcessionarioId)
                .OrderBy(c => c.ConcessionarioLocalidade)
                .Select(c => new ConcessionarioDto
                {
                    ConcessionarioId = c.ConcessionarioId,
                    Nome = c.ConcessionarioNome,
                    Morada = c.ConcessionarioMorada,
                    CodigoPostal = c.ConcessionarioCodigoPostal,
                    Localidade = c.ConcessionarioLocalidade,
                    Telefone = c.ConcessionarioTelefone,
                    Email = c.ConcessionarioEmail
                })
                .ToList()
        };

        return Ok(resultado);
    }
}
