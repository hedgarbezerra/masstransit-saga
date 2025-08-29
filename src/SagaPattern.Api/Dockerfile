FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copiar arquivos de projeto primeiro para otimizar o cache do Docker
COPY ["src/OrderSagaExample.Api/OrderSagaExample.Api.csproj", "src/OrderSagaExample.Api/"]
COPY ["src/OrderSagaExample.Core/OrderSagaExample.Core.csproj", "src/OrderSagaExample.Core/"]
COPY ["src/OrderSagaExample.Common/OrderSagaExample.Common.csproj", "src/OrderSagaExample.Common/"]
COPY ["src/OrderSagaExample.Infrastructure/OrderSagaExample.Infrastructure.csproj", "src/OrderSagaExample.Infrastructure/"]

# Restaurar dependências
RUN dotnet restore "src/OrderSagaExample.Api/OrderSagaExample.Api.csproj"

# Copiar todo o código fonte
COPY . .

# Build do projeto
WORKDIR "/src/src/OrderSagaExample.Api"
RUN dotnet build "OrderSagaExample.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "OrderSagaExample.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OrderSagaExample.Api.dll"]
