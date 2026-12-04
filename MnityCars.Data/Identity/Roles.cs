namespace MnityCars.Data.Identity;

public static class Roles
{
    public const string Administrador = "Administrador";
    public const string Funcionario = "Funcionario";
    public const string Cliente = "Cliente";

    // Gestão: quem pode entrar (Administrador ou Funcionário)
    public const string Gestao = Administrador + "," + Funcionario;
}