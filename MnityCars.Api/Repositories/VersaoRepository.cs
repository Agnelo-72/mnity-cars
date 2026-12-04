using Microsoft.EntityFrameworkCore;
using MnityCars.Data;
using MnityCars.Data.Entities;

namespace MnityCars.Api.Repositories;

public class VersaoRepository : IVersaoRepository
{
    private readonly ApplicationDbContext dbContext;

    public VersaoRepository(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    // Versões de um modelo que têm pelo menos uma viatura ativa e visível para os clientes
    public async Task<IEnumerable<Versao>> ObterVersoesPorModeloAsync(int modeloId)
    {
        return await dbContext.Versoes
            .Where(v => v.ModeloId == modeloId)
            .Where(v => v.Viaturas.Any(x => x.ViaturaAtiva && x.ViaturaVisivelClientes))
            .Include(v => v.Modelo)
            .Include(v => v.TipoViatura)
            .Include(v => v.TipoEnergia)
            .OrderBy(v => v.VersaoPreco)
            .ToListAsync();
    }

    // Versões de uma categoria. Se a categoria tiver subcategorias, entram também as
    // versões destas (por exemplo "Ecológicas" mostra as elétricas e as híbridas).
    public async Task<IEnumerable<Versao>> ObterVersoesPorCategoriaAsync(int categoriaId)
    {
        return await dbContext.Versoes
            .Where(v => v.CategoriasVersoes.Any(cv =>
                cv.CategoriaId == categoriaId || cv.Categoria.CategoriaPaiId == categoriaId))
            .Where(v => v.Viaturas.Any(x => x.ViaturaAtiva && x.ViaturaVisivelClientes))
            .Include(v => v.Modelo)
            .Include(v => v.TipoViatura)
            .Include(v => v.TipoEnergia)
            .OrderBy(v => v.VersaoPreco)
            .ToListAsync();
    }

    // Escolhe uma versão ao acaso entre as que têm viaturas ativas e visíveis.
    // OrderBy(Guid.NewGuid()) é traduzido pelo EF Core para uma ordenação aleatória no SQL Server.
    public async Task<Versao?> ObterVersaoDestaqueAsync()
    {
        return await dbContext.Versoes
            .Where(v => v.Viaturas.Any(x => x.ViaturaAtiva && x.ViaturaVisivelClientes))
            .Include(v => v.Modelo)
            .Include(v => v.TipoViatura)
            .Include(v => v.TipoEnergia)
            .OrderBy(v => Guid.NewGuid())
            .FirstOrDefaultAsync();
    }

    // Detalhe de uma versão com as características e as viaturas (e respetivos concessionários)
    // que estão ativas e visíveis para os clientes
    public async Task<Versao?> ObterDetalhesVersaoAsync(int id)
    {
        return await dbContext.Versoes
            .Where(v => v.VersaoId == id)
            .Where(v => v.Viaturas.Any(x => x.ViaturaAtiva && x.ViaturaVisivelClientes))
            .Include(v => v.Modelo)
            .Include(v => v.TipoViatura)
            .Include(v => v.TipoEnergia)
            .Include(v => v.VersoesCaracteristicas)
                .ThenInclude(vc => vc.Caracteristica)
            .Include(v => v.Viaturas.Where(x => x.ViaturaAtiva && x.ViaturaVisivelClientes))
                .ThenInclude(x => x.Concessionario)
            .FirstOrDefaultAsync();
    }
}
