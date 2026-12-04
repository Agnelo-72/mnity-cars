namespace RCLComum.Services;

// Guarda quem está autenticado (o token JWT devolvido pela API no login).
// É partilhado pelo Web e pelo MAUI, por isso fica na RCLComum.
public class SessaoService
{
    public string? Token { get; private set; }
    public string? Nome { get; private set; }
    public List<string> Roles { get; private set; } = new();
    public DateTime Expiracao { get; private set; }

    // autenticado = tem token e o token ainda não expirou
    public bool EstaAutenticado => !string.IsNullOrEmpty(Token) && Expiracao > DateTime.UtcNow;

    // avisa os componentes (por exemplo a barra de topo) de que a sessão mudou
    public event Action? AoAlterar;

    public void Iniciar(string token, string nome, IEnumerable<string> roles, DateTime expiracao)
    {
        Token = token;
        Nome = nome;
        Roles = roles.ToList();
        Expiracao = expiracao;
        AoAlterar?.Invoke();
    }

    public void Terminar()
    {
        Token = null;
        Nome = null;
        Roles = new List<string>();
        Expiracao = DateTime.MinValue;
        AoAlterar?.Invoke();
    }
}
