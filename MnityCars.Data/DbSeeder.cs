using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MnityCars.Data.Entities;
using MnityCars.Data.Enums;
using MnityCars.Data.Identity;

namespace MnityCars.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await db.Database.MigrateAsync();   // aplica as migrações em falta

        await SeedRolesAsync(roleManager);
        await SeedUtilizadoresAsync(userManager, db);

        await SeedCatalogoAsync(db);
        await SeedViaturasEMarcacoesAsync(db);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in new[] { Roles.Administrador, Roles.Funcionario, Roles.Cliente })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    private static async Task SeedUtilizadoresAsync(UserManager<ApplicationUser> userManager, ApplicationDbContext db)
    {
        // Gestao
        await CriarUtilizadorAsync(userManager, "admin@mnitycars.pt", "Maria Administradora", "Admin@2026", Roles.Administrador);
        await CriarUtilizadorAsync(userManager, "funcionario@mnitycars.pt", "João Funcionário", "Func@2026", Roles.Funcionario);


        // Clientes: um em cada estado, para demonstrar a ativação (Pendente → Ativo)
        var clientes = new[]
        {
            (Email: "ana.ferreira@exemplo.pt",  Nome: "Ana Ferreira",  Nif: "234567813", Tel: "912345678",
             Morada: "Rua da Sofia 15, 3000-389 Coimbra",           Estado: ClienteEstado.Ativo),
            (Email: "bruno.costa@exemplo.pt",   Nome: "Bruno Costa",   Nif: "246813571", Tel: "936274518",
             Morada: "Avenida Sá da Bandeira 40, 3000-351 Coimbra", Estado: ClienteEstado.Ativo),
            (Email: "carla.mendes@exemplo.pt",  Nome: "Carla Mendes",  Nif: "271357908", Tel: "961827364",
             Morada: "Rua Ferreira Borges 82, 3000-180 Coimbra",    Estado: ClienteEstado.Pendente),
            (Email: "diogo.santos@exemplo.pt",  Nome: "Diogo Santos",  Nif: "219876541", Tel: "927381645",
             Morada: "Rua do Brasil 120, 3030-775 Coimbra",         Estado: ClienteEstado.Inativo),
        };

        foreach (var c in clientes)
        {
            var user = await CriarUtilizadorAsync(userManager, c.Email, c.Nome, "Cliente@2026", Roles.Cliente);

            if (!await db.Clientes.AnyAsync(x => x.UtilizadorId == user.Id))
            {
                db.Clientes.Add(new Cliente
                {
                    UtilizadorId = user.Id,
                    ClienteNIF = c.Nif,
                    ClienteTelefone = c.Tel,
                    ClienteMorada = c.Morada,
                    ClienteEstado = c.Estado
                });
            }
        }
        await db.SaveChangesAsync();
    }


    private static async Task<ApplicationUser> CriarUtilizadorAsync(UserManager<ApplicationUser> userManager,
        string email, string nome, string password, string role)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                Nome = nome,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(user, password);

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException("Erro ao criar " + email + ": " +
                    string.Join("; ", createResult.Errors.Select(e => e.Description)));
            }
        }

        // garantir que o utilizador pertence à role pretendida.
        if (!await userManager.IsInRoleAsync(user, role))
        {
            var roleResult = await userManager.AddToRoleAsync(user, role);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Erro ao atribuir a role " + role + " ao utilizador " + email +
                    ": " + string.Join("; ",
                        roleResult.Errors.Select(e => e.Description)));
            }
        }

        return user;
    }


    private static async Task SeedCatalogoAsync(ApplicationDbContext db)
    {
        if (await db.Modelos.AnyAsync()) return;   // já existe catálogo


        // ---------- Tipos de viatura ----------
        var citadino = new TipoViatura { TipoViaturaNome = "Citadino", TipoViaturaDescricao = "Compacto e ágil, ideal para a cidade." };
        var suv = new TipoViatura { TipoViaturaNome = "SUV", TipoViaturaDescricao = "Posição de condução elevada e muito espaço." };
        var berlina = new TipoViatura { TipoViaturaNome = "Berlina", TipoViaturaDescricao = "Conforto e elegância para viagens longas." };
        var carrinha = new TipoViatura { TipoViaturaNome = "Carrinha", TipoViaturaDescricao = "Máxima capacidade de bagageira para a família." };
        db.TiposViatura.AddRange(citadino, suv, berlina, carrinha);

        // ---------- Tipos de energia ----------
        var gasolina = new TipoEnergia { TipoEnergiaNome = "Gasolina", TipoEnergiaDescricao = "Motor a combustão a gasolina." };
        var diesel = new TipoEnergia { TipoEnergiaNome = "Diesel", TipoEnergiaDescricao = "Motor a combustão a gasóleo." };
        var hibrido = new TipoEnergia { TipoEnergiaNome = "Híbrido", TipoEnergiaDescricao = "Motor a combustão com apoio elétrico." };
        var eletrico = new TipoEnergia { TipoEnergiaNome = "Elétrico", TipoEnergiaDescricao = "100% elétrico, zero emissões locais." };
        db.TiposEnergia.AddRange(gasolina, diesel, hibrido, eletrico);

        // ---------- Modelos ----------
        var city = new Modelo { ModeloNome = "Mnity City", ModeloDescricao = "O citadino que torna a cidade mais simples.", ModeloImagemURL = "images/modelos/mnity-city.jpg" };
        var terra = new Modelo { ModeloNome = "Mnity Terra", ModeloDescricao = "O SUV para todos os caminhos.", ModeloImagemURL = "images/modelos/mnity-terra.jpg" };
        var sedan = new Modelo { ModeloNome = "Mnity Sedan", ModeloDescricao = "A berlina que une conforto e eficiência.", ModeloImagemURL = "images/modelos/mnity-sedan.jpg" };
        var tour = new Modelo { ModeloNome = "Mnity Tour", ModeloDescricao = "A carrinha pensada para a família.", ModeloImagemURL = "images/modelos/mnity-tour.jpg" };
        db.Modelos.AddRange(city, terra, sedan, tour);


        // ---------- Versões
        Versao NovaVersao(string nome, string descricao, decimal preco, string imagem,
                          Modelo modelo, TipoViatura tipo, TipoEnergia energia) => new()
                          {
                              VersaoNome = nome,
                              VersaoDescricao = descricao,
                              VersaoPreco = preco,
                              VersaoImagemURL = imagem,
                              Modelo = modelo,
                              TipoViatura = tipo,
                              TipoEnergia = energia
                          };

        var cityEssence = NovaVersao("1.0 Essence", "Motor 1.0 a gasolina, económico e fácil de conduzir.", 17900m, "images/versoes/city-essence.jpg", city, citadino, gasolina);
        var cityElectric = NovaVersao("Electric", "A versão 100% elétrica do citadino.", 26500m, "images/versoes/city-electric.jpg", city, citadino, eletrico);
        var terraHybrid = NovaVersao("1.5 Hybrid", "SUV híbrido com consumos reduzidos.", 34900m, "images/versoes/terra-hybrid.jpg", terra, suv, hibrido);
        var terraDiesel = NovaVersao("2.0 Diesel Comfort", "SUV a gasóleo, ideal para quem faz muitos quilómetros.", 36200m, "images/versoes/terra-diesel.jpg", terra, suv, diesel);
        var terraElectric = NovaVersao("Electric Long Range", "SUV elétrico com grande autonomia.", 47900m, "images/versoes/terra-electric.jpg", terra, suv, eletrico);
        var sedanTurbo = NovaVersao("1.5 Turbo Essence", "Berlina a gasolina com motor turbo.", 31500m, "images/versoes/sedan-turbo.jpg", sedan, berlina, gasolina);
        var sedanHybrid = NovaVersao("2.0 Hybrid Executive", "Berlina híbrida com equipamento completo.", 38900m, "images/versoes/sedan-hybrid.jpg", sedan, berlina, hibrido);
        var tourDiesel = NovaVersao("1.6 Diesel Family", "Carrinha a gasóleo com bagageira enorme.", 33800m, "images/versoes/tour-diesel.jpg", tour, carrinha, diesel);
        var tourHybrid = NovaVersao("1.5 Hybrid Family", "Carrinha híbrida para a família.", 37400m, "images/versoes/tour-hybrid.jpg", tour, carrinha, hibrido);

        db.Versoes.AddRange(cityEssence, cityElectric, terraHybrid, terraDiesel, terraElectric,
                            sedanTurbo, sedanHybrid, tourDiesel, tourHybrid);

        // ---------- Características e valores por versão 
        var cPotencia = new Caracteristica { CaracteristicaNome = "Potência", CaracteristicaDescricao = "Potência máxima do motor." };
        var cLugares = new Caracteristica { CaracteristicaNome = "Lugares", CaracteristicaDescricao = "Número de lugares sentados." };
        var cBagag = new Caracteristica { CaracteristicaNome = "Bagageira", CaracteristicaDescricao = "Capacidade da bagageira." };
        var cTransm = new Caracteristica { CaracteristicaNome = "Transmissão", CaracteristicaDescricao = "Tipo de caixa de velocidades." };
        var cConsumo = new Caracteristica { CaracteristicaNome = "Consumo", CaracteristicaDescricao = "Consumo médio combinado." };
        var cCo2 = new Caracteristica { CaracteristicaNome = "Emissões CO2", CaracteristicaDescricao = "Emissões de CO2 combinadas." };
        var cAutonomia = new Caracteristica { CaracteristicaNome = "Autonomia", CaracteristicaDescricao = "Autonomia elétrica." };
        db.Caracteristicas.AddRange(cPotencia, cLugares, cBagag, cTransm, cConsumo, cCo2, cAutonomia);

        void Ficha(Versao v, string pot, string lugares, string mala, string trans,
                   string consumo, string co2, string? autonomia = null)
        {
            void Add(Caracteristica c, string valor) =>
                db.VersoesCaracteristicas.Add(new VersaoCaracteristica
                { Versao = v, Caracteristica = c, VersaoCaracteristicaValor = valor });

            Add(cPotencia, pot); Add(cLugares, lugares); Add(cBagag, mala);
            Add(cTransm, trans); Add(cConsumo, consumo); Add(cCo2, co2);
            if (autonomia != null) Add(cAutonomia, autonomia);
        }

        Ficha(cityEssence, "90 cv", "5", "290 l", "Manual 5 velocidades", "5,1 l/100 km", "116 g/km");
        Ficha(cityElectric, "135 cv", "5", "260 l", "Automática", "15,8 kWh/100 km", "0 g/km", "320 km");
        Ficha(terraHybrid, "140 cv", "5", "480 l", "Automática", "4,9 l/100 km", "112 g/km");
        Ficha(terraDiesel, "150 cv", "5", "520 l", "Automática 8 velocidades", "5,8 l/100 km", "152 g/km");
        Ficha(terraElectric, "204 cv", "5", "500 l", "Automática", "17,2 kWh/100 km", "0 g/km", "480 km");
        Ficha(sedanTurbo, "150 cv", "5", "480 l", "Automática 7 velocidades", "6,2 l/100 km", "141 g/km");
        Ficha(sedanHybrid, "184 cv", "5", "450 l", "Automática", "4,6 l/100 km", "105 g/km");
        Ficha(tourDiesel, "130 cv", "5", "620 l", "Manual 6 velocidades", "5,2 l/100 km", "137 g/km");
        Ficha(tourHybrid, "140 cv", "5", "600 l", "Automática", "5,0 l/100 km", "114 g/km");

        // ---------- Categorias e subcategorias 
        var ecologicas = new Categoria { CategoriaNome = "Ecológicas", CategoriaDescricao = "Menos emissões, mais futuro.", CategoriaImagemURL = "images/categorias/ecologicas.jpg" };
        var eletricas = new Categoria { CategoriaNome = "100% Elétricas", CategoriaDescricao = "Zero emissões locais.", CategoriaImagemURL = "images/categorias/eletricas.jpg", CategoriaPai = ecologicas };
        var hibridas = new Categoria { CategoriaNome = "Híbridas", CategoriaDescricao = "O melhor de dois mundos.", CategoriaImagemURL = "images/categorias/hibridas.jpg", CategoriaPai = ecologicas };
        var familiares = new Categoria { CategoriaNome = "Familiares", CategoriaDescricao = "Espaço para todos.", CategoriaImagemURL = "images/categorias/familiares.jpg" };
        var cidade = new Categoria { CategoriaNome = "Cidade", CategoriaDescricao = "Feitos para a vida urbana.", CategoriaImagemURL = "images/categorias/cidade.jpg" };
        var executivas = new Categoria { CategoriaNome = "Executivas", CategoriaDescricao = "Elegância e conforto.", CategoriaImagemURL = "images/categorias/executivas.jpg" };
        db.Categorias.AddRange(ecologicas, eletricas, hibridas, familiares, cidade, executivas);

        void Classificar(Categoria categoria, params Versao[] versoes)
        {
            foreach (var v in versoes)
                db.CategoriasVersoes.Add(new CategoriaVersao { Categoria = categoria, Versao = v });
        }

        Classificar(eletricas, cityElectric, terraElectric);
        Classificar(hibridas, terraHybrid, sedanHybrid, tourHybrid);
        Classificar(familiares, terraHybrid, terraDiesel, terraElectric, tourDiesel, tourHybrid);
        Classificar(cidade, cityEssence, cityElectric);
        Classificar(executivas, sedanTurbo, sedanHybrid);

        // ---------- Concessionários 
        db.Concessionarios.AddRange(
            new Concessionario
            {
                ConcessionarioNome = "Mnity Cars Coimbra",
                ConcessionarioMorada = "Avenida Fernão de Magalhães 600",
                ConcessionarioCodigoPostal = "3000-177",
                ConcessionarioLocalidade = "Coimbra",
                ConcessionarioTelefone = "239123456",
                ConcessionarioEmail = "coimbra@mnitycars.pt"
            },
            new Concessionario
            {
                ConcessionarioNome = "Mnity Cars Lisboa",
                ConcessionarioMorada = "Avenida da Liberdade 200",
                ConcessionarioCodigoPostal = "1250-147",
                ConcessionarioLocalidade = "Lisboa",
                ConcessionarioTelefone = "213456789",
                ConcessionarioEmail = "lisboa@mnitycars.pt"
            },
            new Concessionario
            {
                ConcessionarioNome = "Mnity Cars Porto",
                ConcessionarioMorada = "Avenida da Boavista 1500",
                ConcessionarioCodigoPostal = "4100-114",
                ConcessionarioLocalidade = "Porto",
                ConcessionarioTelefone = "225678901",
                ConcessionarioEmail = "porto@mnitycars.pt"
            },
            new Concessionario
            {
                ConcessionarioNome = "Mnity Cars Braga",
                ConcessionarioMorada = "Avenida da Liberdade 450",
                ConcessionarioCodigoPostal = "4710-251",
                ConcessionarioLocalidade = "Braga",
                ConcessionarioTelefone = "253234567",
                ConcessionarioEmail = "braga@mnitycars.pt"
            },
            new Concessionario
            {
                ConcessionarioNome = "Mnity Cars Faro",
                ConcessionarioMorada = "Avenida da República 85",
                ConcessionarioCodigoPostal = "8000-078",
                ConcessionarioLocalidade = "Faro",
                ConcessionarioTelefone = "289345678",
                ConcessionarioEmail = "faro@mnitycars.pt"
            }
        );

        await db.SaveChangesAsync();
    }


    private static async Task SeedViaturasEMarcacoesAsync(ApplicationDbContext db)
    {
        if (await db.Viaturas.AnyAsync()) return;   // já existem viaturas


        var versoes = await db.Versoes.ToDictionaryAsync(v => v.VersaoNome);
        var concessionarios = await db.Concessionarios.ToDictionaryAsync(c => c.ConcessionarioLocalidade);
        var clientes = await db.Clientes.Include(c => c.Utilizador)
            .ToDictionaryAsync(c => c.Utilizador.Email!);

        Viatura Nova(string codigo, string? matricula, string chassis, int ano, int km, string versao, string localidade,
                     bool ativa = true, bool visivel = true, bool testDrive = true) => new()
                     {
                         ViaturaCodigoInterno = codigo,
                         ViaturaMatricula = matricula,
                         ViaturaNumeroChassis = chassis,
                         ViaturaAno = ano,
                         ViaturaQuilometragem = km,
                         ViaturaAtiva = ativa,
                         ViaturaVisivelClientes = visivel,
                         ViaturaDisponivelTestDrive = testDrive,
                         Versao = versoes[versao],
                         Concessionario = concessionarios[localidade]
                     };

        // ---------- Viaturas ----------
        var coi1 = Nova("COI-001", "AB-12-CD", "MNYHX99G0SC100137", 2025, 8200, "1.0 Essence", "Coimbra");
        var coi2 = Nova("COI-002", "AC-45-DE", "MNYR385S4SC100274", 2025, 12500, "1.0 Essence", "Coimbra", testDrive: false); // só listagem
        var coi3 = Nova("COI-003", "BD-23-EF", "MNYAFHVGXSC100411", 2025, 6400, "1.5 Hybrid", "Coimbra");
        var coi4 = Nova("COI-004", null, "MNY5A8XP6TC100548", 2026, 3100, "Electric Long Range", "Coimbra");                   // ainda sem matrícula
        var coi5 = Nova("COI-005", "CE-67-FG", "MNY2TZZ12SC100685", 2025, 9800, "2.0 Hybrid Executive", "Coimbra");
        var coi6 = Nova("COI-006", "DF-89-GH", "MNY9EYFV2RC100822", 2024, 18400, "1.6 Diesel Family", "Coimbra");

        var lis1 = Nova("LIS-001", "EG-34-HL", "MNYV6KWBXTL100959", 2026, 2500, "Electric", "Lisboa");
        var lis2 = Nova("LIS-002", "FH-56-LM", "MNY0064F8SL101096", 2025, 7700, "1.5 Hybrid", "Lisboa");
        var lis3 = Nova("LIS-003", "GL-78-MN", "MNY28H494SL101233", 2025, 11200, "2.0 Diesel Comfort", "Lisboa", visivel: false);    // escondida aos clientes
        var lis4 = Nova("LIS-004", "HM-90-NP", "MNY82T375SL101370", 2025, 9100, "1.5 Turbo Essence", "Lisboa");
        var lis5 = Nova("LIS-005", "LN-21-PR", "MNY9BRJD4TL101507", 2026, 4300, "1.5 Hybrid Family", "Lisboa");

        var por1 = Nova("POR-001", "MP-43-RS", "MNYG47K76SP101644", 2025, 14900, "Electric", "Porto");
        var por2 = Nova("POR-002", "NR-65-ST", "MNYRH67T7TP101781", 2026, 5200, "Electric Long Range", "Porto");
        var por3 = Nova("POR-003", "PS-87-TA", "MNY2W972XSP101918", 2025, 10300, "2.0 Hybrid Executive", "Porto");
        var por4 = Nova("POR-004", "RT-09-AB", "MNY4NVUA4RP102055", 2024, 21000, "1.6 Diesel Family", "Porto", ativa: false);      // inativa

        var bra1 = Nova("BRA-001", "SA-31-BC", "MNYCK6805SB102192", 2025, 8800, "2.0 Diesel Comfort", "Braga");
        var bra2 = Nova("BRA-002", "TB-53-CD", "MNYNT8690TB102329", 2026, 3900, "1.5 Hybrid Family", "Braga");

        var far1 = Nova("FAR-001", "AD-75-EF", "MNY84CVX4SF102466", 2025, 7300, "1.5 Hybrid", "Faro");
        var far2 = Nova("FAR-002", "BE-97-FG", "MNY6G59T8SF102603", 2025, 11600, "1.0 Essence", "Faro");

        db.Viaturas.AddRange(coi1, coi2, coi3, coi4, coi5, coi6,
                             lis1, lis2, lis3, lis4, lis5,
                             por1, por2, por3, por4,
                             bra1, bra2, far1, far2);


        // ---------- Marcações ----------
        var agora = DateTime.Now;
        var hoje = DateTime.Today;

        Marcacao NovaMarcacao(string emailCliente, string localidade, DateTime data,
                              MarcacaoEstado estado, bool documentosEnviados, string? observacoes, params Viatura[] viaturas)
        {
            var concessionario = concessionarios[localidade];

            // Regra: todas as viaturas da marcação são do concessionário escolhido
            if (viaturas.Length == 0 || viaturas.Any(v => v.Concessionario != concessionario))
                throw new InvalidOperationException(
                    "Uma marcação tem de ter pelo menos uma viatura, todas do mesmo concessionário.");

            var criacao = data < agora ? data.AddDays(-7) : agora.AddDays(-2);

            var m = new Marcacao
            {
                Cliente = clientes[emailCliente],
                Concessionario = concessionario,
                MarcacaoDataCriacao = criacao,
                MarcacaoDataPretendida = data,
                MarcacaoEstado = estado,
                // Documentos (simulado) só para marcações confirmadas
                MarcacaoDataEnvioDocumentos =
                    estado == MarcacaoEstado.Confirmada && documentosEnviados ? criacao.AddDays(1) : null,
                MarcacaoObservacoes = observacoes
            };

            foreach (var v in viaturas)
                m.ItensMarcacao.Add(new ItemMarcacao { Viatura = v });

            return m;
        }

        db.Marcacoes.AddRange(
            // Histórico da Ana: test drive já realizado, confirmado e com documentos
            NovaMarcacao("ana.ferreira@exemplo.pt", "Coimbra", hoje.AddDays(-20).AddHours(10),
                MarcacaoEstado.Confirmada, true, null, coi1),

            // Pendente, duas viaturas do mesmo concessionário (aguarda confirmação)
            NovaMarcacao("ana.ferreira@exemplo.pt", "Lisboa", hoje.AddDays(30).AddHours(15),
                MarcacaoEstado.Pendente, false, "Gostava de comparar o híbrido SUV com a carrinha.", lis2, lis5),

            // Pendente noutro concessionário
            NovaMarcacao("ana.ferreira@exemplo.pt", "Porto", hoje.AddDays(45).AddHours(10).AddMinutes(30),
                MarcacaoEstado.Pendente, false, null, por2),

            // Confirmada, documentos ainda por expedir (demonstra "expedir documentos")
            NovaMarcacao("bruno.costa@exemplo.pt", "Coimbra", hoje.AddDays(35).AddHours(11),
                MarcacaoEstado.Confirmada, false, null, coi4),

            // Rejeitada
            NovaMarcacao("bruno.costa@exemplo.pt", "Porto", hoje.AddDays(-10).AddHours(14).AddMinutes(30),
                MarcacaoEstado.Rejeitada, false, "Viatura indisponível nessa data.", por1),

            // Histórico de um cliente entretanto inativo
            NovaMarcacao("diogo.santos@exemplo.pt", "Coimbra", hoje.AddDays(-45).AddHours(16),
                MarcacaoEstado.Confirmada, true, null, coi5)
        );

        await db.SaveChangesAsync();
    }
}

