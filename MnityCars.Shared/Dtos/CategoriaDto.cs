namespace MnityCars.Shared.Dtos;

// Categoria ou subcategoria enviada ao frontend (friso das categorias)
public class CategoriaDto
{
    public int CategoriaId { get; set; }
    public string CategoriaNome { get; set; } = string.Empty;
    public string? CategoriaDescricao { get; set; }
    public string? CategoriaImagemURL { get; set; }
    public int? CategoriaPaiId { get; set; }
}
