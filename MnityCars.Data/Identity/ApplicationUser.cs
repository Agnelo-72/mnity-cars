using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using MnityCars.Data.Entities;

namespace MnityCars.Data.Identity;

public class ApplicationUser : IdentityUser
{
    [Required, MaxLength(200)]
    public string Nome { get; set; } = string.Empty;

    // Perfil de cliente (0..1): só existe se o utilizador for Cliente
    public Cliente? Cliente { get; set; }
}