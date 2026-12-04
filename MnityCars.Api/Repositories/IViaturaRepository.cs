using MnityCars.Data.Entities;

namespace MnityCars.Api.Repositories;

public interface IViaturaRepository
{
    // viaturas de uma versão, num concessionário, que se podem marcar para test drive
    Task<IEnumerable<Viatura>> ObterViaturasDisponiveisAsync(int versaoId, int concessionarioId);

    // viaturas com os ids indicados (usado para validar uma marcação)
    Task<IEnumerable<Viatura>> ObterViaturasPorIdsAsync(IEnumerable<int> ids);
}
