using Microsoft.EntityFrameworkCore;
using MnityCars.Data;
using MnityCars.Data.Entities;

namespace MnityCars.Api.Repositories;

public class ViaturaRepository : IViaturaRepository
{
    private readonly ApplicationDbContext dbContext;

    public ViaturaRepository(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    // Só entram as viaturas ativas, visíveis para os clientes e disponíveis para test drive
    public async Task<IEnumerable<Viatura>> ObterViaturasDisponiveisAsync(int versaoId, int concessionarioId)
    {
        return await dbContext.Viaturas
            .Where(v => v.VersaoId == versaoId && v.ConcessionarioId == concessionarioId)
            .Where(v => v.ViaturaAtiva && v.ViaturaVisivelClientes && v.ViaturaDisponivelTestDrive)
            .Include(v => v.Versao)
                .ThenInclude(ver => ver.Modelo)
            .Include(v => v.Concessionario)
            .OrderBy(v => v.ViaturaCodigoInterno)
            .ToListAsync();
    }

    public async Task<IEnumerable<Viatura>> ObterViaturasPorIdsAsync(IEnumerable<int> ids)
    {
        return await dbContext.Viaturas
            .Where(v => ids.Contains(v.ViaturaId))
            .Include(v => v.Versao)
                .ThenInclude(ver => ver.Modelo)
            .Include(v => v.Concessionario)
            .ToListAsync();
    }
}
