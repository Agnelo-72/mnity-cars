using Microsoft.EntityFrameworkCore;
using MnityCars.Data;
using MnityCars.Data.Entities;

namespace MnityCars.Api.Repositories;

public class MarcacaoRepository : IMarcacaoRepository
{
    private readonly ApplicationDbContext dbContext;

    public MarcacaoRepository(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    // Grava a marcação e os seus itens (ItemMarcacao) numa só operação
    public async Task AdicionarAsync(Marcacao marcacao)
    {
        dbContext.Marcacoes.Add(marcacao);
        await dbContext.SaveChangesAsync();
    }

    // Histórico de um cliente, com os itens, as viaturas (versão, modelo, concessionário)
    public async Task<IEnumerable<Marcacao>> ObterMarcacoesPorClienteAsync(int clienteId)
    {
        return await dbContext.Marcacoes
            .Where(m => m.ClienteId == clienteId)
            .Include(m => m.Concessionario)
            .Include(m => m.ItensMarcacao)
                .ThenInclude(i => i.Viatura)
                    .ThenInclude(v => v.Versao)
                        .ThenInclude(ver => ver.Modelo)
            .Include(m => m.ItensMarcacao)
                .ThenInclude(i => i.Viatura)
                    .ThenInclude(v => v.Concessionario)
            .OrderByDescending(m => m.MarcacaoDataPretendida)
            .ToListAsync();
    }
}
