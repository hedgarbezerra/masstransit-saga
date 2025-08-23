# Gerenciamento de Migrations - OrderSagaExample

Este documento descreve como gerenciar as migrations para os dois DbContexts do projeto: `SagaDbContext` e `ApplicationDbContext`.

## 📁 Estrutura das Migrations

```
src/OrderSagaExample.Infrastructure/Migrations/
├── Saga/                    # Migrations para SagaDbContext (schema "saga")
│   ├── [timestamp]_InitialSagaSchema.cs
│   └── SagaDbContextModelSnapshot.cs
└── Identity/               # Migrations para ApplicationDbContext (schema "identity")
    ├── [timestamp]_InitialIdentitySchema.cs
    └── ApplicationDbContextModelSnapshot.cs
```

## 🗄️ Configuração dos DbContexts

### SagaDbContext
- **Schema**: `saga`
- **Tabela de Histórico**: `__EFMigrationsHistory` no schema `saga`
- **Propósito**: Armazenar estados das Sagas (OrderState, OfferState, UserRegistrationState)

### ApplicationDbContext
- **Schema**: `identity`
- **Tabela de Histórico**: `__EFMigrationsHistory` no schema `identity`
- **Propósito**: Gerenciar usuários e autenticação (Identity)

## 🚀 Comandos para Gerar Migrations

### Para o SagaDbContext

```bash
# Navegar para o projeto Infrastructure
cd src/OrderSagaExample.Infrastructure

# Gerar nova migration para SagaDbContext
dotnet ef migrations add DefinicaoInicialSchema --context ApplicationSagaDbContext --output-dir Migrations/Saga --project .\src\OrderSagaExample.Core\ --startup-project .\src\OrderSagaExample.Api\
```

**Exemplos:**
```bash
dotnet ef migrations add UpdatePrePRSaga --context SagaDbContext --output-dir Migrations/Saga --project .\src\OrderSagaExample.Infrastructure\ --startup-project .\src\OrderSagaExample.Api\
dotnet ef migrations add AddOrderStateFields --context SagaDbContext --output-dir Migrations/Saga
dotnet ef migrations add UpdateOfferState --context SagaDbContext --output-dir Migrations/Saga
```

### Para o ApplicationDbContext

```bash
# Navegar para o projeto Infrastructure
cd src/OrderSagaExample.Infrastructure

# Gerar nova migration para ApplicationDbContext
dotnet ef migrations add NomeDaMigration --context ApplicationDbContext --output-dir Migrations/Identity
```

**Exemplos:**
```bash
dotnet ef migrations add InitialIdentitySchema --context ApplicationDbContext --output-dir Migrations/Identity
dotnet ef migrations add AddUserProfileFields --context ApplicationDbContext --output-dir Migrations/Identity
dotnet ef migrations add UpdateUserClaims --context ApplicationDbContext --output-dir Migrations/Identity
```

## 📋 Comandos para Aplicar Migrations

### Aplicar todas as migrations do SagaDbContext

```bash
cd src/OrderSagaExample.Infrastructure
dotnet ef database update --context SagaDbContext
```

### Aplicar todas as migrations do ApplicationDbContext

```bash
cd src/OrderSagaExample.Infrastructure
dotnet ef database update --context ApplicationDbContext
```

### Aplicar migrations para um contexto específico até uma migration específica

```bash
# SagaDbContext
dotnet ef database update NomeDaMigration --context SagaDbContext

# ApplicationDbContext
dotnet ef database update NomeDaMigration --context ApplicationDbContext
```

## 🔄 Comandos para Remover Migrations

### Remover última migration do SagaDbContext

```bash
cd src/OrderSagaExample.Infrastructure
dotnet ef migrations remove --context SagaDbContext
```

### Remover última migration do ApplicationDbContext

```bash
cd src/OrderSagaExample.Infrastructure
dotnet ef migrations remove --context ApplicationDbContext
```

## 📊 Comandos para Listar Migrations

### Listar migrations do SagaDbContext

```bash
cd src/OrderSagaExample.Infrastructure
dotnet ef migrations list --context SagaDbContext
```

### Listar migrations do ApplicationDbContext

```bash
cd src/OrderSagaExample.Infrastructure
dotnet ef migrations list --context ApplicationDbContext
```

## 🗑️ Comandos para Remover Banco de Dados

### Remover banco de dados do SagaDbContext

```bash
cd src/OrderSagaExample.Infrastructure
dotnet ef database drop --context SagaDbContext
```

### Remover banco de dados do ApplicationDbContext

```bash
cd src/OrderSagaExample.Infrastructure
dotnet ef database drop --context ApplicationDbContext
```

## 🔧 Scripts de Migrations

### Gerar script SQL para SagaDbContext

```bash
cd src/OrderSagaExample.Infrastructure
dotnet ef migrations script --context SagaDbContext --output Scripts/SagaMigration.sql
```

### Gerar script SQL para ApplicationDbContext

```bash
cd src/OrderSagaExample.Infrastructure
dotnet ef migrations script --context ApplicationDbContext --output Scripts/IdentityMigration.sql
```

### Gerar script SQL de uma migration específica

```bash
# SagaDbContext
dotnet ef migrations script NomeDaMigration --context SagaDbContext --output Scripts/SagaMigration.sql

# ApplicationDbContext
dotnet ef migrations script NomeDaMigration --context ApplicationDbContext --output Scripts/IdentityMigration.sql
```

## ⚠️ Importante

### Connection String
As factories de design-time usam a seguinte connection string para desenvolvimento:
```
Server=(localdb)\mssqllocaldb;Database=OrderSagaExample;Trusted_Connection=true;MultipleActiveResultSets=true
```

### Schemas Separados
- **SagaDbContext**: Todas as tabelas são criadas no schema `saga`
- **ApplicationDbContext**: Todas as tabelas são criadas no schema `identity`

### Tabelas de Histórico
Cada contexto mantém sua própria tabela de histórico de migrations:
- `saga.__EFMigrationsHistory` para SagaDbContext
- `identity.__EFMigrationsHistory` para ApplicationDbContext

## 🎯 Fluxo de Trabalho Recomendado

1. **Desenvolver mudanças** nos modelos/entidades
2. **Gerar migration** para o contexto apropriado
3. **Revisar a migration** gerada
4. **Aplicar a migration** no ambiente de desenvolvimento
5. **Testar** a aplicação
6. **Commit** das mudanças no controle de versão

## 📝 Exemplos Práticos

### Cenário 1: Adicionar novo campo ao OrderState

```bash
# 1. Modificar a classe OrderState no Core
# 2. Gerar migration
dotnet ef migrations add AddOrderPriority --context SagaDbContext --output-dir Migrations/Saga

# 3. Aplicar migration
dotnet ef database update --context SagaDbContext
```

### Cenário 2: Adicionar novo campo ao ApplicationUser

```bash
# 1. Modificar a classe ApplicationUser no Common
# 2. Gerar migration
dotnet ef migrations add AddUserPhoneNumber --context ApplicationDbContext --output-dir Migrations/Identity

# 3. Aplicar migration
dotnet ef database update --context ApplicationDbContext
```

### Cenário 3: Aplicar todas as migrations pendentes

```bash
# Aplicar migrations do Saga
dotnet ef database update --context SagaDbContext

# Aplicar migrations do Identity
dotnet ef database update --context ApplicationDbContext
```
