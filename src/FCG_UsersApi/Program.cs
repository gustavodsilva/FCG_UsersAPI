
using Serilog;
using FCG_UsersApi.Configuration;
using FCG_UsersDomain.Interfaces;
using FCG_UsersInfrastructure.Authentication;
using FCG_UsersInfrastructure.Messaging;
using FCG_UsersApi.Middleware;
using FCG_UsersApi.Extensions;
using Prometheus;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilogLogging();

    // Mantém configuração do JWT disponível via IOptions<JwtSettings>
    builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SecaoConfiguracao));

    // Registrar serviços e documentação usando métodos centralizados
    builder.Services.AddJwtAuthentication(builder.Configuration);
    builder.Services.AddInfrastructure(builder.Configuration);

    // RabbitMQ via MassTransit: publica o UserCreatedEvent no cadastro de usuário.
    builder.Services.AddMessaging(builder.Configuration);

    // /health (readiness) e /health/live (liveness) — usados pelas probes do Kubernetes.
    builder.Services.AddHealthChecks();
    builder.Services.AddSwaggerDocumentation();

    // Serviços da aplicação
    builder.Services.AddScoped<ITokenService, TokenService>();
    builder.Services.AddControllers();

    var app = builder.Build();

    // Migração e seed do banco de dados
    await app.MigrateAndSeedAsync();

    // Pipeline de middlewares e roteamento
    app.UseInfrastructurePipeline();

    app.UseHttpMetrics();
    app.MapMetrics();
    
    app.Run();
}

catch (Exception exception) when (exception is not HostAbortedException)
{
    Log.Fatal(exception, "A aplicação não pôde ser iniciada");
    return 1;
}
finally
{
    Log.CloseAndFlush();
}

return 0;