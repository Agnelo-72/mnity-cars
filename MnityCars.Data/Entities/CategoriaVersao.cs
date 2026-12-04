using Microsoft.EntityFrameworkCore;

namespace MnityCars.Data.Entities;

[PrimaryKey(nameof(CategoriaId), nameof(VersaoId))]
public class CategoriaVersao
{
    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;

    public int VersaoId { get; set; }
    public Versao Versao { get; set; } = null!;
}