using MnityCars.Data.Entities;

namespace MnityCars.Api.Repositories;

public interface IVersaoRepository
{
    Task<IEnumerable<Versao>> ObterVersoesPorModeloAsync(int modeloId);

    // inclui também as versões das subcategorias dessa categoria
    Task<IEnumerable<Versao>> ObterVersoesPorCategoriaAsync(int categoriaId);

    // devolve uma versão escolhida ao acaso (ou null se não houver nenhuma disponível)
    Task<Versao?> ObterVersaoDestaqueAsync();

    // devolve null se a versão não existir ou não tiver viaturas visíveis
    Task<Versao?> ObterDetalhesVersaoAsync(int id);
}
