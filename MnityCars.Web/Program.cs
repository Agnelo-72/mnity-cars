using MnityCars.Web.Components;
using RCLAPI;
using RCLComum.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Sessão do utilizador (token JWT): uma por ligação, ou seja, por utilizador
builder.Services.AddScoped<SessaoService>();

// Viaturas escolhidas para a marcação em curso (também uma por utilizador)
builder.Services.AddScoped<MarcacaoEmCursoService>();

// ApiService (RCLAPI) com o HttpClient já apontado para a API
builder.Services.AddHttpClient<ApiService>(client =>
    client.BaseAddress = new Uri(AppConfig.BaseUrl));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

// As páginas das RCL têm de ser registadas aqui para o servidor as encontrar
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(
        typeof(RCLViaturas.Pages.Catalogo).Assembly,
        typeof(RCLMarcacoes.Pages.Login).Assembly);

app.Run();
