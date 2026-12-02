# syntax=docker/dockerfile:1

# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore first so package layers are cached until the project files change.
COPY ElectroScanAI.csproj ./
RUN dotnet restore ElectroScanAI.csproj

# Publish the app (tests are validated separately in CI).
COPY . .
RUN dotnet publish ElectroScanAI.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_NOLOGO=true

# The base image ships a non-root "app" user. Publish output and the SQLite
# data directory must be owned by it so the app can create the database.
COPY --from=build --chown=app:app /app/publish .
RUN mkdir -p /app/data && chown -R app:app /app/data

# Keep the SQLite file on a writable, mount-friendly path.
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/electroscann.db"

USER app
EXPOSE 8080

ENTRYPOINT ["dotnet", "ElectroScanAI.dll"]
