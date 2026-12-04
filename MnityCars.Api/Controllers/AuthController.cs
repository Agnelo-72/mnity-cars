using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MnityCars.Data;
using MnityCars.Data.Entities;
using MnityCars.Data.Enums;
using MnityCars.Data.Identity;
using MnityCars.Shared.Dtos;

namespace MnityCars.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly ApplicationDbContext dbContext;
    private readonly IConfiguration configuration;

    public AuthController(UserManager<ApplicationUser> userManager,
        ApplicationDbContext dbContext, IConfiguration configuration)
    {
        this.userManager = userManager;
        this.dbContext = dbContext;
        this.configuration = configuration;
    }

    // POST api/auth/registo
    // Cria o utilizador (Identity), dá-lhe o role Cliente e cria o Cliente com estado Pendente
    [HttpPost("registo")]
    public async Task<IActionResult> Registo(RegistoRequestDto dto)
    {
        // o Identity não obriga a emails únicos, por isso verifica-se aqui
        if (await userManager.FindByEmailAsync(dto.Email) != null)
            return Conflict("Já existe um utilizador com este email.");

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            Nome = dto.Nome,
            EmailConfirmed = true   // não há envio de emails; o controlo é feito pelo estado Pendente/Ativo
        };

        // o Identity valida a password (tamanho, maiúsculas, dígitos, etc.)
        var resultado = await userManager.CreateAsync(user, dto.Password);
        if (!resultado.Succeeded)
            return BadRequest(resultado.Errors.Select(e => e.Description));

        await userManager.AddToRoleAsync(user, Roles.Cliente);

        dbContext.Clientes.Add(new Cliente
        {
            UtilizadorId = user.Id,
            ClienteNIF = dto.Nif,
            ClienteTelefone = dto.Telefone,
            ClienteMorada = dto.Morada,
            ClienteEstado = ClienteEstado.Pendente
        });
        await dbContext.SaveChangesAsync();

        return Ok("Registo efetuado. A conta fica pendente até ser ativada por um funcionário.");
    }

    // POST api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto dto)
    {
        // o Identity verifica o email e a password
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user == null || !await userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized("Email ou password inválidos.");

        // uma conta bloqueada na Gestão não consegue entrar
        if (await userManager.IsLockedOutAsync(user))
            return Unauthorized("A conta está bloqueada. Contacte um dos nossos concessionários.");

        var roles = await userManager.GetRolesAsync(user);

        // dados que ficam dentro do token
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(ClaimTypes.Name, user.Nome)
        };
        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        // assina o token com a chave do appsettings (a mesma que o AddJwtBearer usa para validar)
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"]!));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);
        var expiracao = DateTime.UtcNow.AddHours(2);

        var token = new JwtSecurityToken(
            issuer: configuration["JWT:Issuer"],
            audience: configuration["JWT:Audience"],
            claims: claims,
            expires: expiracao,
            signingCredentials: credenciais);

        return Ok(new LoginRespostaDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiracao = expiracao,
            Nome = user.Nome,
            Roles = roles.ToList()
        });
    }
}
