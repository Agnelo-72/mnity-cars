using MnityCars.Shared.Dtos;

namespace RCLComum.Services;

// Guarda as viaturas que o utilizador escolheu para o test drive, enquanto navega no catálogo.
// Uma marcação só pode ter viaturas de um concessionário (regra de negócio do enunciado).
public class MarcacaoEmCursoService
{
    private readonly List<ViaturaDto> viaturas = new();

    public IReadOnlyList<ViaturaDto> Viaturas => viaturas;
    public int ConcessionarioId { get; private set; }
    public string ConcessionarioNome { get; private set; } = string.Empty;

    // avisa a barra de topo e a página da marcação de que a lista mudou
    public event Action? AoAlterar;

    // Devolve uma mensagem de erro se não puder adicionar, ou null se correu bem
    public string? Adicionar(ViaturaDto viatura)
    {
        if (viaturas.Count > 0 && viatura.ConcessionarioId != ConcessionarioId)
        {
            return "A marcação em curso é do concessionário " + ConcessionarioNome +
                   ". Conclua-a ou remova as viaturas antes de escolher outro concessionário.";
        }

        if (viaturas.Any(v => v.ViaturaId == viatura.ViaturaId))
        {
            return null;   // já estava na marcação
        }

        if (viaturas.Count == 0)
        {
            ConcessionarioId = viatura.ConcessionarioId;
            ConcessionarioNome = viatura.ConcessionarioNome;
        }

        viaturas.Add(viatura);
        AoAlterar?.Invoke();
        return null;
    }

    public void Remover(ViaturaDto viatura)
    {
        viaturas.RemoveAll(v => v.ViaturaId == viatura.ViaturaId);
        AoAlterar?.Invoke();
    }

    public void Limpar()
    {
        viaturas.Clear();
        AoAlterar?.Invoke();
    }
}
