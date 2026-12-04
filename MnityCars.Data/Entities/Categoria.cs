using System.ComponentModel.DataAnnotations;

namespace MnityCars.Data.Entities;

public class Categoria
{
    public int CategoriaId { get; set; }

    [Required, MaxLength(200)]
    public string CategoriaNome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? CategoriaDescricao { get; set; }

    [MaxLength(500)]
    public string? CategoriaImagemURL { get; set; }

    public bool CategoriaAtiva { get; set; } = true;

    // Hierarquia: uma categoria pode ter uma categoria-pai (opcional)
    public int? CategoriaPaiId { get; set; }
    public Categoria? CategoriaPai { get; set; }
    public ICollection<Categoria> SubCategorias { get; set; } = new List<Categoria>();


    public ICollection<CategoriaVersao> CategoriasVersoes { get; set; } = new List<CategoriaVersao>();
}


//lembrar: uma categoria principal nao tem pai