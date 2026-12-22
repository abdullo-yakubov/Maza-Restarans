# syntax=docker/dockerfile:1.7

# ---- restore & build ---------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copy only project files first so `dotnet restore` is cached unless a
# .csproj actually changes (keeps rebuilds fast when only source changes).
COPY Maza.slnx ./
COPY src/Maza.Api/Maza.Api.csproj src/Maza.Api/
COPY src/Maza.Application/Maza.Application.csproj src/Maza.Application/
COPY src/Maza.Domain/Maza.Domain.csproj src/Maza.Domain/
COPY src/Maza.Infrastructure/Maza.Infrastructure.csproj src/Maza.Infrastructure/
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet restore src/Maza.Api/Maza.Api.csproj

COPY src/ src/
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish src/Maza.Api/Maza.Api.csproj \
        -c Release \
        -o /app \
        --no-restore \
        /p:UseAppHost=false

# ---- runtime -------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app

RUN apk add --no-cache curl \
    && addgroup -S maza && adduser -S maza -G maza

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_EnableDiagnostics=0

COPY --from=build /app .
RUN mkdir -p /app/uploads && chown -R maza:maza /app

USER maza
EXPOSE 8080

HEALTHCHECK --interval=15s --timeout=3s --start-period=20s --retries=5 \
    CMD curl -fsS http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Maza.Api.dll"]
