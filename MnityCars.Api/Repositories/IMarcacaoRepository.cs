using MnityCars.Data.Entities;

namespace MnityCars.Api.Repositories;

public interface IMarcacaoRepository
{
    Task AdicionarAsync(Marcacao marcacao);

    // marcações de um cliente, da mais recente para a mais antiga
    Task<IEnumerable<Marcacao>> ObterMarcacoesPorClienteAsync(int clienteId);
}
