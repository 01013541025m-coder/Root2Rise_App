FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Root2Rise.Api/Root2Rise.Api.csproj src/Root2Rise.Api/
RUN dotnet restore src/Root2Rise.Api/Root2Rise.Api.csproj

COPY src/Root2Rise.Api/ src/Root2Rise.Api/
WORKDIR /src/src/Root2Rise.Api
RUN dotnet publish Root2Rise.Api.csproj -c Release -o /app/publish --no-restore -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080 \
    ROOT2RISE_DB_PATH=/data/root2rise.db

EXPOSE 8080

RUN mkdir -p /data && chown app:app /data
COPY --from=build --chown=app:app /app/publish/ ./
USER app

ENTRYPOINT ["dotnet", "Root2Rise.Api.dll"]
