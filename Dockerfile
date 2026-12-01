FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props Directory.Packages.props BannedSymbols.txt BannedSymbols.Storage.txt .editorconfig ./
COPY build/ build/
COPY tools/ tools/
COPY src/ src/

RUN dotnet publish src/Newsletter.Host/Newsletter.Host.csproj --configuration Release --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN apt-get update \
    && apt-get install --yes --no-install-recommends tzdata \
    && rm -rf /var/lib/apt/lists/* \
    && mkdir -p /data

ENV ASPNETCORE_ENVIRONMENT=Production \
    ConnectionStrings__Newsletter="Data Source=/data/newsletter.db"

COPY --from=build /app/publish .
COPY docker-entrypoint.sh /usr/local/bin/docker-entrypoint.sh
RUN chmod +x /usr/local/bin/docker-entrypoint.sh

VOLUME /data
EXPOSE 8080
ENTRYPOINT ["/usr/local/bin/docker-entrypoint.sh"]
