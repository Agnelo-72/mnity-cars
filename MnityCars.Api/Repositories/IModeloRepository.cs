using MnityCars.Data.Entities;

namespace MnityCars.Api.Repositories;

public interface IModeloRepository
{
    Task<IEnumerable<Modelo>> GetModelosAsync();
}
