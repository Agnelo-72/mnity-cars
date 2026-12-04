using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using MnityCars.Shared.Dtos;

namespace RCLAPI;

// Serviço que faz os pedidos à API. As páginas das outras RCL usam esta classe
// em vez de chamarem o HttpClient diretamente.
public class ApiService
{
    private readonly HttpClient httpClient;

    public ApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    // GET api/modelos (1.º friso)
    public async Task<List<ModeloDto>> ObterModelosAsync()
    {
        var modelos = await httpClient.GetFromJsonAsync<List<ModeloDto>>("api/Modelos");
        return modelos ?? new List<ModeloDto>();
    }

    // GET api/versoes?modeloId=1 (2.º friso)
    public async Task<List<VersaoDto>> ObterVersoesPorModeloAsync(int modeloId)
    {
        var versoes = await httpClient.GetFromJsonAsync<List<VersaoDto>>($"api/Versoes?modeloId={modeloId}");
        return versoes ?? new List<VersaoDto>();
    }

    // GET api/versoes/3 (3.º friso: características e concessionários)
    public async Task<VersaoDetalheDto?> ObterDetalhesVersaoAsync(int id)
    {
        return await httpClient.GetFromJsonAsync<VersaoDetalheDto>($"api/Versoes/{id}");
    }

    // GET api/categorias (principais) ou api/categorias?categoriaPaiId=1 (subcategorias)
    public async Task<List<CategoriaDto>> ObterCategoriasAsync(int? categoriaPaiId = null)
    {
        var endereco = categoriaPaiId == null
            ? "api/Categorias"
            : $"api/Categorias?categoriaPaiId={categoriaPaiId}";

        var categorias = await httpClient.GetFromJsonAsync<List<CategoriaDto>>(endereco);
        return categorias ?? new List<CategoriaDto>();
    }

    // GET api/versoes?categoriaId=2 (inclui as versões das subcategorias)
    public async Task<List<VersaoDto>> ObterVersoesPorCategoriaAsync(int categoriaId)
    {
        var versoes = await httpClient.GetFromJsonAsync<List<VersaoDto>>($"api/Versoes?categoriaId={categoriaId}");
        return versoes ?? new List<VersaoDto>();
    }

    // GET api/versoes/destaque ("A nossa sugestão": uma versão diferente de cada vez)
    public async Task<VersaoDto?> ObterVersaoDestaqueAsync()
    {
        var resposta = await httpClient.GetAsync("api/Versoes/destaque");

        // 404 = não há nenhuma viatura disponível para destacar
        if (!resposta.IsSuccessStatusCode)
        {
            return null;
        }

        return await resposta.Content.ReadFromJsonAsync<VersaoDto>();
    }

    // GET api/viaturas?versaoId=1&concessionarioId=1 (viaturas disponíveis para test drive)
    public async Task<List<ViaturaDto>> ObterViaturasDisponiveisAsync(int versaoId, int concessionarioId)
    {
        var viaturas = await httpClient.GetFromJsonAsync<List<ViaturaDto>>(
            $"api/Viaturas?versaoId={versaoId}&concessionarioId={concessionarioId}");
        return viaturas ?? new List<ViaturaDto>();
    }

    // POST api/marcacoes (precisa do token do cliente autenticado)
    public async Task<(bool Sucesso, MarcacaoDto? Marcacao, string? Erro)> CriarMarcacaoAsync(
        string token, MarcacaoRequestDto pedido)
    {
        var pedidoHttp = new HttpRequestMessage(HttpMethod.Post, "api/Marcacoes")
        {
            Content = JsonContent.Create(pedido)
        };
        pedidoHttp.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var resposta = await httpClient.SendAsync(pedidoHttp);

        if (resposta.IsSuccessStatusCode)
        {
            return (true, await resposta.Content.ReadFromJsonAsync<MarcacaoDto>(), null);
        }

        if (resposta.StatusCode == HttpStatusCode.Unauthorized)
        {
            return (false, null, "A sua sessão expirou. Entre outra vez.");
        }

        return (false, null, await LerErroAsync(resposta));
    }

    // GET api/marcacoes (histórico do cliente autenticado)
    public async Task<(bool Sucesso, List<MarcacaoDto>? Marcacoes, string? Erro)> ObterHistoricoAsync(string token)
    {
        var pedidoHttp = new HttpRequestMessage(HttpMethod.Get, "api/Marcacoes");
        pedidoHttp.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var resposta = await httpClient.SendAsync(pedidoHttp);

        if (resposta.IsSuccessStatusCode)
        {
            return (true, await resposta.Content.ReadFromJsonAsync<List<MarcacaoDto>>(), null);
        }

        if (resposta.StatusCode == HttpStatusCode.Unauthorized)
        {
            return (false, null, "A sua sessão expirou. Entre outra vez.");
        }

        return (false, null, await LerErroAsync(resposta));
    }

    // POST api/auth/login
    public async Task<(bool Sucesso, LoginRespostaDto? Resposta, string? Erro)> LoginAsync(LoginRequestDto pedido)
    {
        var resposta = await httpClient.PostAsJsonAsync("api/Auth/login", pedido);

        if (resposta.IsSuccessStatusCode)
        {
            return (true, await resposta.Content.ReadFromJsonAsync<LoginRespostaDto>(), null);
        }

        return (false, null, await LerErroAsync(resposta));
    }

    // POST api/auth/registo
    public async Task<(bool Sucesso, string Mensagem)> RegistoAsync(RegistoRequestDto pedido)
    {
        var resposta = await httpClient.PostAsJsonAsync("api/Auth/registo", pedido);

        if (resposta.IsSuccessStatusCode)
        {
            return (true, await resposta.Content.ReadAsStringAsync());
        }

        return (false, await LerErroAsync(resposta));
    }

    // A API responde a erros de formas diferentes: texto simples (401, 409),
    // lista de textos (erros do Identity) ou o objeto de validação do ASP.NET.
    // Este método transforma qualquer uma delas numa só mensagem.
    private static async Task<string> LerErroAsync(HttpResponseMessage resposta)
    {
        var corpo = await resposta.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(corpo))
        {
            return "O pedido foi recusado (" + (int)resposta.StatusCode + ").";
        }

        try
        {
            using var documento = JsonDocument.Parse(corpo);
            var raiz = documento.RootElement;

            if (raiz.ValueKind == JsonValueKind.Array)
            {
                return string.Join(" ", raiz.EnumerateArray().Select(e => e.GetString()));
            }

            if (raiz.ValueKind == JsonValueKind.Object && raiz.TryGetProperty("errors", out var erros))
            {
                return string.Join(" ", erros.EnumerateObject()
                    .SelectMany(p => p.Value.EnumerateArray().Select(e => e.GetString())));
            }
        }
        catch (JsonException)
        {
            // não é JSON: é texto simples e devolve-se tal como veio
        }

        return corpo.Trim('"');
    }
}
