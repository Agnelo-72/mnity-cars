namespace MnityCars.Shared.Dtos;

// Resposta da API ao login: o token e alguns dados do utilizador
public class LoginRespostaDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime Expiracao { get; set; }
    public string Nome { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
}
