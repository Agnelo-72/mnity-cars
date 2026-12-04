using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MnityCars.Api.Repositories;
using MnityCars.Data.Entities;
using MnityCars.Data.Enums;
using MnityCars.Data.Identity;
using MnityCars.Shared.Dtos;

namespace MnityCars.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = Roles.Cliente)]   // só um utilizador autenticado com o role Cliente
public class MarcacoesController : ControllerBase
{
    private readonly IMarcacaoRepository marcacaoRepository;
    private readonly IClienteRepository clienteRepository;
    private readonly IViaturaRepository viaturaRepository;

    public MarcacoesController(IMarcacaoRepository marcacaoRepository,
        IClienteRepository clienteRepository, IViaturaRepository viaturaRepository)
    {
        this.marcacaoRepository = marcacaoRepository;
        this.clienteRepository = clienteRepository;
        this.viaturaRepository = viaturaRepository;
    }

    // POST api/marcacoes
    [HttpPost]
    public async Task<IActionResult> CriarMarcacao(MarcacaoRequestDto dto)
    {
        // quem faz o pedido: o id do utilizador vem dentro do token JWT
        var utilizadorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var cliente = await clienteRepository.ObterPorUtilizadorAsync(utilizadorId!);

        if (cliente == null)
            return StatusCode(StatusCodes.Status403Forbidden, "O utilizador não tem perfil de cliente.");

        // regra de negócio: só o cliente Ativo pode concluir uma marcação
        if (cliente.ClienteEstado != ClienteEstado.Ativo)
        {
            var mensagem = cliente.ClienteEstado == ClienteEstado.Pendente
                ? "A sua conta ainda está a aguardar validação por um funcionário. Assim que for ativada, poderá concluir as suas marcações."
                : "A sua conta está inativa. Contacte um dos nossos concessionários para a voltar a ativar.";

            return StatusCode(StatusCodes.Status403Forbidden, mensagem);
        }

        if (dto.DataPretendida <= DateTime.Now)
            return BadRequest("A data do test drive tem de ser futura.");

        // viaturas escolhidas (sem repetidas)
        var ids = dto.ViaturaIds.Distinct().ToList();
        var viaturas = (await viaturaRepository.ObterViaturasPorIdsAsync(ids)).ToList();

        if (viaturas.Count != ids.Count)
            return BadRequest("Alguma das viaturas escolhidas não existe.");

        // todas as viaturas da marcação têm de ser do mesmo concessionário
        if (viaturas.Any(v => v.ConcessionarioId != dto.ConcessionarioId))
            return BadRequest("Todas as viaturas têm de pertencer ao concessionário escolhido.");

        if (viaturas.Any(v => !v.ViaturaAtiva || !v.ViaturaVisivelClientes || !v.ViaturaDisponivelTestDrive))
            return BadRequest("Alguma das viaturas não está disponível para test drive.");

        // o estado fica Pendente e a data de criação é a atual (valores por defeito da entidade)
        var marcacao = new Marcacao
        {
            ClienteId = cliente.ClienteId,
            ConcessionarioId = dto.ConcessionarioId,
            MarcacaoDataPretendida = dto.DataPretendida,
            MarcacaoObservacoes = dto.Observacoes,
            ItensMarcacao = ids.Select(id => new ItemMarcacao { ViaturaId = id }).ToList()
        };

        await marcacaoRepository.AdicionarAsync(marcacao);

        return Ok(new MarcacaoDto
        {
            MarcacaoId = marcacao.MarcacaoId,
            DataCriacao = marcacao.MarcacaoDataCriacao,
            DataPretendida = marcacao.MarcacaoDataPretendida,
            Estado = marcacao.MarcacaoEstado.ToString(),
            DataEnvioDocumentos = marcacao.MarcacaoDataEnvioDocumentos,
            Observacoes = marcacao.MarcacaoObservacoes,
            ConcessionarioId = dto.ConcessionarioId,
            ConcessionarioNome = viaturas.First().Concessionario.ConcessionarioNome,
            Viaturas = viaturas.Select(ViaturaParaDto).ToList()
        });
    }

    // GET api/marcacoes
    // Histórico de test drives do cliente autenticado (só vê as suas marcações)
    [HttpGet]
    public async Task<IActionResult> GetHistorico()
    {
        var utilizadorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var cliente = await clienteRepository.ObterPorUtilizadorAsync(utilizadorId!);

        if (cliente == null)
            return StatusCode(StatusCodes.Status403Forbidden, "O utilizador não tem perfil de cliente.");

        var marcacoes = await marcacaoRepository.ObterMarcacoesPorClienteAsync(cliente.ClienteId);

        var resultado = marcacoes.Select(m => new MarcacaoDto
        {
            MarcacaoId = m.MarcacaoId,
            DataCriacao = m.MarcacaoDataCriacao,
            DataPretendida = m.MarcacaoDataPretendida,
            Estado = m.MarcacaoEstado.ToString(),
            DataEnvioDocumentos = m.MarcacaoDataEnvioDocumentos,
            Observacoes = m.MarcacaoObservacoes,
            ConcessionarioId = m.ConcessionarioId,
            ConcessionarioNome = m.Concessionario.ConcessionarioNome,
            Viaturas = m.ItensMarcacao.Select(i => ViaturaParaDto(i.Viatura)).ToList()
        });

        return Ok(resultado);
    }

    // Converte uma viatura (entidade) no DTO enviado ao frontend
    private static ViaturaDto ViaturaParaDto(Viatura v)
    {
        return new ViaturaDto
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
        };
    }
}
