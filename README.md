# Order Saga Example - .NET 8

Este projeto demonstra a implementação do padrão Saga usando MassTransit e .NET 8 para gerenciar transações distribuídas
em um sistema de processamento de pedidos.

## 🏗️ Arquitetura

O sistema é composto por:

- **OrderSagaExample.Api**: API REST para submeter pedidos
- **OrderSagaExample.Core**: Lógica da saga, estados e eventos, implementações e consumers
- **OrderSagaExample.Common**: Interfaces, comandos, eventos, entidades e DTOs
- **OrderSagaExample.Infrastructure**: Configurações de infraestrutura, DbContexts e Identity

## 📋 Pré-requisitos

- .NET 8 SDK
- SQL Server (LocalDB ou instância completa)
- RabbitMQ
- Docker (opcional, para executar dependências)

## 🚀 Como executar

1. **Iniciar dependências com Docker:**
   ```bash
   docker-compose up -d
   ```

2. **Restaurar pacotes:**
   ```bash
   dotnet restore
   ```

3. **Executar a aplicação:**
   ```bash
   dotnet run --project src/OrderSagaExample.Api
   ```

4. **Testar via Swagger:**
   Acesse: https://localhost:7000/swagger

## 🔄 Fluxo da Saga

1. **OrderSubmitted** → Reservar inventário
2. **InventoryReserved** → Processar pagamento
3. **PaymentProcessed** → Criar pedido
4. **OrderCreated** → Pedido completo

### ⚠️ Em caso de falha:

- Compensação automática em ordem reversa
- Estado persistido no banco de dados
- Logs detalhados para auditoria

## 📡 Endpoints

- `POST /api/order/submit` - Submeter novo pedido
- `GET /api/order/status/{correlationId}` - Consultar status

## ⚙️ Configuração

Ajuste as connection strings no `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "sua-connection-string-sql-server",
    "RabbitMQ": "amqp://guest:guest@localhost:5672"
  }
}
```

## 📊 Monitoramento

- **RabbitMQ Management**: http://localhost:15672 (guest/guest)
- **Logs**: Console + SQL Server (tabela Logs)
- **Swagger**: https://localhost:7000/swagger

## 🧪 Testes

Execute os testes unitários:

```bash
dotnet test
```

## 📝 Cenários de Teste

### Sucesso:

```json
{
  "orderId": 1,
  "customerId": 100,
  "amount": 500.00,
  "productIds": [1, 2, 3]
}
```

### Falha de Inventário:

```json
{
  "orderId": 2,
  "customerId": 100,
  "amount": 500.00,
  "productIds": [999]
}
```

### Falha de Pagamento:

```json
{
  "orderId": 3,
  "customerId": 666,
  "amount": 500.00,
  "productIds": [1, 2]
}
```

### Falha na Criação do Pedido:

```json
{
  "orderId": 13,
  "customerId": 100,
  "amount": 500.00,
  "productIds": [1, 2]
}
```

## 🏷️ Características

- ✅ **Saga Pattern** com compensação automática
- ✅ **Persistência** de estado no SQL Server
- ✅ **Retry policies** configuráveis
- ✅ **Circuit breaker** para resiliência
- ✅ **Logging estruturado** com Serilog
- ✅ **Testes unitários** com MassTransit.Testing
- ✅ **Docker** para desenvolvimento local

## 📚 Tecnologias

- .NET 8
- MassTransit 8.1.1
- Entity Framework Core 8.0
- SQL Server
- RabbitMQ
- Serilog
- xUnit
- Docker

## 📋 Documentação Adicional

- **[MIGRATIONS.md](MIGRATIONS.md)** - Guia completo para gerenciar migrations dos DbContexts