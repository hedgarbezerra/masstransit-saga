using HealthChecks.UI.Client;
using Microsoft.EntityFrameworkCore;
using OrderSagaExample.Core.Extensions;
using OrderSagaExample.Infrastructure.Data;
using OrderSagaExample.Infrastructure.Extensions;
using OrderSagaExample.Api.Configuration;
using Serilog;
using Serilog.Enrichers.Sensitive;

var builder = WebApplication.CreateBuilder(args);

// Configurar Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .WriteTo.MSSqlServer(
        connectionString: builder.Configuration.GetConnectionString("DefaultConnection"),
        sinkOptions: new Serilog.Sinks.MSSqlServer.MSSqlServerSinkOptions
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
    .Enrich.WithSensitiveDataMasking(new SensitiveDataEnricherOptions()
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

// Adicionar serviços de infraestrutura (Entity Framework, Identity)
builder.Services.AddInfrastructureServices(builder.Configuration);

// Adicionar serviços da aplicação
builder.Services.AddApplicationServices();

// Adicionar MassTransit, Sagas e Filas
builder.Services.AddMassTransitConfiguration(builder.Configuration);
builder.Services.AddHealthCheckConfiguration(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Aplicar migrations para ambos os contextos
await DatabaseConfiguration.EnsureDatabaseCreatedAsync(builder.Services.BuildServiceProvider());

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Order Saga OrderSagaExample.Api V1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.MapHealthChecks("/health", new()
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
app.UseAuthorization();
app.MapControllers();


Log.Information("Iniciando aplicação OrderSagaExample");
await app.RunAsync();