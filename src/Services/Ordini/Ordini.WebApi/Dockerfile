# syntax=docker/dockerfile:1

# ---------- STAGE 1: build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG GITHUB_TOKEN
ENV GITHUB_TOKEN=${GITHUB_TOKEN}

WORKDIR /src

COPY nuget.config ./
COPY src/BuildingBlocks/ src/BuildingBlocks/
COPY src/Services/Ordini/ src/Services/Ordini/
COPY src/Services/Magazzino/Magazzino.ClientHttp/ src/Services/Magazzino/Magazzino.ClientHttp/
COPY src/Services/Magazzino/Magazzino.Shared/ src/Services/Magazzino/Magazzino.Shared/

RUN dotnet restore src/Services/Ordini/Ordini.WebApi/Ordini.WebApi.csproj
RUN dotnet publish src/Services/Ordini/Ordini.WebApi/Ordini.WebApi.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ---------- STAGE 2: runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "Ordini.WebApi.dll"]
