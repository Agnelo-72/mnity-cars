using MnityCars.Data.Entities;

namespace MnityCars.Api.Repositories;

public interface ICategoriaRepository
{
    // sem categoriaPaiId devolve as categorias principais;
    // com categoriaPaiId devolve as subcategorias dessa categoria
    Task<IEnumerable<Categoria>> ObterCategoriasAsync(int? categoriaPaiId);
}
