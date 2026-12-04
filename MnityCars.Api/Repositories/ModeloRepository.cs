using Microsoft.EntityFrameworkCore;
using MnityCars.Data;
using MnityCars.Data.Entities;

namespace MnityCars.Api.Repositories;

public class ModeloRepository : IModeloRepository
{
    private readonly ApplicationDbContext dbContext;

    public ModeloRepository(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    // Só devolve os modelos que têm pelo menos uma viatura ativa e visível para os clientes
    public async Task<IEnumerable<Modelo>> GetModelosAsync()
    {
        return await dbContext.Modelos
            .Where(m => m.Versoes.Any(v => v.Viaturas.Any(
                x => x.ViaturaAtiva && x.ViaturaVisivelClientes)))
            .OrderBy(m => m.ModeloNome)
            .ToListAsync();
    }
}
