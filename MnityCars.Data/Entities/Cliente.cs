using System.ComponentModel.DataAnnotations;
using MnityCars.Data.Enums;
using MnityCars.Data.Identity;


namespace MnityCars.Data.Entities;

public class Cliente
{
    public int ClienteId { get; set; }

    [StringLength(9, MinimumLength = 9)]
    public string? ClienteNIF { get; set; }

    [StringLength(9, MinimumLength = 9)]
    public string? ClienteTelefone { get; set; }

    [MaxLength(200)]
    public string? ClienteMorada { get; set; }

    public ClienteEstado ClienteEstado { get; set; } = ClienteEstado.Pendente;

    // FK 1:1 com o utilizador do Identity
    [Required]
    public string UtilizadorId { get; set; } = string.Empty;
    public ApplicationUser Utilizador { get; set; } = null!;   // fala compilador EF ku na preenchil na runtime.


    public ICollection<Marcacao> Marcacoes { get; set; } = new List<Marcacao>();
}