using GeoMasterAPI.Services;              // Importa o namespace onde está o CalculadoraService
using Swashbuckle.AspNetCore.Filters;     // Importa o suporte a exemplos customizados
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

//
// ----------------------
// Registro de Serviços (DI - Dependency Injection)
// ----------------------
// O AddScoped garante que cada requisição HTTP receba uma instância nova
builder.Services.AddScoped<ICalculadoraService, CalculadoraService>();

// Adiciona suporte a Controllers (necessário para APIs RESTful)
builder.Services.AddControllers();

//
// ----------------------
// Swagger / OpenAPI
// ----------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Documento principal do Swagger (sem isso dá erro de versão inválida)
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "GeoMaster API",
        Version = "v1",
        Description = "API para cálculos geométricos 2D e 3D (EduMath)",
        Contact = new OpenApiContact
        {
            Name = "EduMath",
            Email = "contato@edumath.com",
            Url = new Uri("https://edumath.com")
        }
    });

    // Habilita suporte a exemplos customizados (via Swashbuckle.Filters)
    c.ExampleFilters();

    // (Opcional) Define como os enums e dicionários aparecem no Swagger
    c.DescribeAllParametersInCamelCase();
});

// Registra automaticamente TODAS as classes de exemplo que criamos em Examples/
builder.Services.AddSwaggerExamplesFromAssemblyOf<Program>();

var app = builder.Build();

//
// ----------------------
// Configuração do Pipeline de Middleware
// ----------------------
if (app.Environment.IsDevelopment())
{
    // Ativa Swagger somente no ambiente de desenvolvimento
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        // Define a versão do endpoint da documentação
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "GeoMaster API v1");

        // Faz o Swagger abrir diretamente em https://localhost:xxxx/
        c.RoutePrefix = string.Empty;
    });
}

// Força o redirecionamento para HTTPS
app.UseHttpsRedirection();

// Middleware de autorização (mesmo que não esteja usando autenticação agora,
// é boa prática deixar configurado para o futuro)
app.UseAuthorization();

// Mapeia automaticamente todos os controllers da API
app.MapControllers();

// Executa a aplicação
app.Run();
