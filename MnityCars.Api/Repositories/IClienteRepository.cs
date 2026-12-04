using MnityCars.Data.Entities;

namespace MnityCars.Api.Repositories;

public interface IClienteRepository
{
    // devolve o perfil de cliente de um utilizador do Identity (ou null se não tiver)
    Task<Cliente?> ObterPorUtilizadorAsync(string utilizadorId);
}
