# =====================================================================
# OficinaSystem - imagem do servidor (site + API REST)
# Build em duas etapas: o SDK compila e publica; a imagem final só tem o runtime.
# =====================================================================

# ---------- Etapa 1: compilação ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restaura dependências primeiro (aproveita o cache do Docker quando só o código muda)
COPY src/OficinaSystem.Domain/OficinaSystem.Domain.csproj src/OficinaSystem.Domain/
COPY src/OficinaSystem.Contracts/OficinaSystem.Contracts.csproj src/OficinaSystem.Contracts/
COPY src/OficinaSystem.Application/OficinaSystem.Application.csproj src/OficinaSystem.Application/
COPY src/OficinaSystem.Infrastructure/OficinaSystem.Infrastructure.csproj src/OficinaSystem.Infrastructure/
COPY src/OficinaSystem.Web/OficinaSystem.Web.csproj src/OficinaSystem.Web/
RUN dotnet restore src/OficinaSystem.Web/OficinaSystem.Web.csproj

COPY src/ src/
RUN dotnet publish src/OficinaSystem.Web/OficinaSystem.Web.csproj -c Release -o /app --no-restore

# ---------- Etapa 2: execução ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

# Roda com usuário sem privilégios de administrador
USER $APP_UID

ENTRYPOINT ["dotnet", "OficinaSystem.Web.dll"]
