using Microsoft.EntityFrameworkCore;
using MnityCars.Data;
using MnityCars.Data.Entities;

namespace MnityCars.Api.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly ApplicationDbContext dbContext;

    public CategoriaRepository(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IEnumerable<Categoria>> ObterCategoriasAsync(int? categoriaPaiId)
    {
        // categoriaPaiId == null corresponde às categorias principais (que não têm pai)
        return await dbContext.Categorias
            .Where(c => c.CategoriaAtiva && c.CategoriaPaiId == categoriaPaiId)
            .OrderBy(c => c.CategoriaNome)
            .ToListAsync();
    }
}
