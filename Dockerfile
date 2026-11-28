FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore separately so Docker can reuse this layer when only source files change.
COPY ["src/Root2Rise.Api/Root2Rise.Api.csproj", "src/Root2Rise.Api/"]
RUN dotnet restore "src/Root2Rise.Api/Root2Rise.Api.csproj"

COPY src/Root2Rise.Api/ src/Root2Rise.Api/
WORKDIR /src/src/Root2Rise.Api
RUN dotnet publish "Root2Rise.Api.csproj" --configuration Release --output /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080 \
    ROOT2RISE_DB_PATH=/data/root2rise.db

EXPOSE 8080

# The app user needs a writable location for SQLite and ASP.NET data-protection keys.
RUN mkdir -p /data && chown app:app /data
VOLUME ["/data"]
COPY --from=build --chown=app:app /app/publish/ ./
USER app

ENTRYPOINT ["dotnet", "Root2Rise.Api.dll"]
