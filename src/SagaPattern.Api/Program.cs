using SagaPattern.Api.Configuration;
using SagaPattern.Orders.Core;
using SagaPattern.Shared.Infrastructure.Data;
using SagaPattern.Users.Core;
using SagaPattern.Users.Infrastructure.Extensions;
using Serilog;
using Serilog.Enrichers.Sensitive;
using Serilog.Sinks.MSSqlServer;

var builder = WebApplication.CreateBuilder(args);

// Configurar Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .WriteTo.MSSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MSSqlServerSinkOptions
        {
            TableName = "Logs",
            AutoCreateSqlTable = true
        })
    .Enrich.FromLogContext()
    .Enrich.FromMassTransit()
    .Enrich.WithMachineName()
    .Enrich.WithProcessId()
    .Enrich.WithEnvironmentUserName()
    .Enrich.WithMemoryUsage()
    .Enrich.WithSensitiveDataMasking(new SensitiveDataEnricherOptions
    {
        MaskProperties =
        [
            new MaskProperty { Name = "Email", Options = { ShowFirst = 0, ShowLast = 0, PreserveLength = false } },
            new MaskProperty { Name = "Password", Options = { ShowFirst = 0, ShowLast = 1, PreserveLength = false } },
            new MaskProperty { Name = "UserName", Options = { ShowFirst = 0, ShowLast = 0, PreserveLength = false } },
            new MaskProperty
                { Name = "TransactionId", Options = { ShowFirst = 0, ShowLast = 0, PreserveLength = false } },
            new MaskProperty { Name = "CardNumber", Options = { ShowFirst = 0, ShowLast = 4, PreserveLength = true } },
            new MaskProperty { Name = "CVV", Options = { ShowFirst = 0, ShowLast = 0, PreserveLength = false } },
            new MaskProperty
                { Name = "CardHolderName", Options = { ShowFirst = 0, ShowLast = 0, PreserveLength = false } },
            new MaskProperty
                { Name = "ExpirationDate", Options = { ShowFirst = 0, ShowLast = 0, PreserveLength = false } },
            new MaskProperty { Name = "Token", Options = { ShowFirst = 0, ShowLast = 0, PreserveLength = false } },
            new MaskProperty { Name = "ApiKey", Options = { ShowFirst = 0, ShowLast = 0, PreserveLength = false } },
            new MaskProperty
                { Name = "AccessToken", Options = { ShowFirst = 0, ShowLast = 0, PreserveLength = false } },
            new MaskProperty
                { Name = "RefreshToken", Options = { ShowFirst = 0, ShowLast = 0, PreserveLength = false } },
            new MaskProperty { Name = "Secret", Options = { ShowFirst = 0, ShowLast = 0, PreserveLength = false } },
            new MaskProperty { Name = "PrivateKey", Options = { ShowFirst = 0, ShowLast = 0, PreserveLength = false } },
            new MaskProperty
                { Name = "ConnectionString", Options = { ShowFirst = 0, ShowLast = 3, PreserveLength = false } },
            new MaskProperty { Name = "PhoneNumber", Options = { ShowFirst = 0, ShowLast = 4, PreserveLength = true } },
            new MaskProperty { Name = "SSN", Options = { ShowFirst = 0, ShowLast = 4, PreserveLength = true } },
            new MaskProperty { Name = "CreditCard", Options = { ShowFirst = 0, ShowLast = 4, PreserveLength = true } },
            new MaskProperty
                { Name = "AccountNumber", Options = { ShowFirst = 0, ShowLast = 4, PreserveLength = true } },
            new MaskProperty
                { Name = "RoutingNumber", Options = { ShowFirst = 0, ShowLast = 4, PreserveLength = true } }
        ],
        Mode = MaskingMode.Globally,
        MaskValue = "****"
    })
    .CreateLogger();

builder.Host.UseSerilog();

// Adicionar serviços compartilhados
builder.Services.AddSharedServices(builder.Configuration);

// Adicionar serviços dos novos projetos
builder.Services.AddOrdersServices();
builder.Services.AddUsersServices();

// Adicionar serviços de infraestrutura do Users
builder.Services.AddUsersInfrastructureServices(builder.Configuration);

// Adicionar controladores
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Adicionar Health Checks
builder.Services.AddHealthChecksConfiguration(builder.Configuration);

// Adicionar MassTransit, Sagas e Filas (deve ser o último para evitar problemas de registro)
builder.Services.AddMassTransitConfiguration(builder.Configuration);

var app = builder.Build();

// Aplicar migrations para ambos os contextos
await DatabaseConfiguration.EnsureDatabaseCreatedAsync(builder.Services.BuildServiceProvider());

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SagaPattern API V1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.MapHealthChecks("/health");
app.UseAuthorization();
app.MapControllers();

Log.Information("Iniciando aplicação SagaPattern");
await app.RunAsync();