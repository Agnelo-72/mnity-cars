using Microsoft.EntityFrameworkCore;
using MnityCars.Data;
using MnityCars.Data.Entities;

namespace MnityCars.Api.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly ApplicationDbContext dbContext;

    public ClienteRepository(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<Cliente?> ObterPorUtilizadorAsync(string utilizadorId)
    {
        return await dbContext.Clientes
            .FirstOrDefaultAsync(c => c.UtilizadorId == utilizadorId);
    }
}
