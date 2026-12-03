# Cafebee: one container with the C# API and the website.
# Build:  docker build -t cafebee .
# Run:    docker run -p 8080:10000 cafebee   ->  http://localhost:8080

# ---- Build the API ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first so this layer is cached when only code changes.
COPY backend/src/Cafebee.Api/Cafebee.Api.csproj backend/src/Cafebee.Api/
RUN dotnet restore backend/src/Cafebee.Api/Cafebee.Api.csproj

COPY backend/src/Cafebee.Api/ backend/src/Cafebee.Api/
RUN dotnet publish backend/src/Cafebee.Api/Cafebee.Api.csproj -c Release -o /app/publish --no-restore

# ---- Runtime image ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Kerberos library that the PostgreSQL driver looks for (avoids a noisy startup error).
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

# Writable folder for the SQLite fallback (used only when no PostgreSQL connection string is set).
# The app runs as a non-root user, who can't write anywhere else in /app.
RUN mkdir -p /app/data && chown "$APP_UID" /app/data

COPY --from=build /app/publish ./
COPY frontend/ ./frontend/

# Render sends traffic to port 10000 by default.
# On Render, ConnectionStrings__Cafebee is replaced by the Neon PostgreSQL URL.
ENV ASPNETCORE_HTTP_PORTS=10000 \
    ASPNETCORE_ENVIRONMENT=Production \
    Frontend__Path=/app/frontend \
    ConnectionStrings__Cafebee="Data Source=/app/data/cafebee.db"
EXPOSE 10000

# Run as the non-root user that the .NET images provide.
USER $APP_UID
ENTRYPOINT ["dotnet", "Cafebee.Api.dll"]
