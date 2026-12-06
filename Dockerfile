# syntax=docker/dockerfile:1
# Wieloetapowy obraz ProductApi: etap "build" (SDK) i lekki etap "runtime" (ASP.NET).

# --- Etap 1: build i publikacja ---
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG VERSION=0.0.0-local
ARG COMMIT=local
WORKDIR /src

# Najpierw tylko pliki projektu: warstwa z restore jest cache'owana, dopóki nie zmienią się zależności.
COPY Directory.Build.props .editorconfig ./
COPY src/ProductApi/ProductApi.csproj src/ProductApi/
RUN dotnet restore src/ProductApi/ProductApi.csproj

COPY src/ src/
RUN dotnet publish src/ProductApi/ProductApi.csproj \
    --configuration Release --no-restore --output /app \
    -p:Version=${VERSION} -p:SourceRevisionId=${COMMIT}

# --- Etap 2: obraz uruchomieniowy ---
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
LABEL org.opencontainers.image.title="ProductApi" \
      org.opencontainers.image.authors="Wojciech Szlosek (64274), Karol Wojtas (64410)" \
      org.opencontainers.image.source="https://github.com/kajaka10/devops-projekt"
WORKDIR /app
COPY --from=build /app .

# Aplikacja działa jako użytkownik bez uprawnień root (wbudowany w obrazy .NET).
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "ProductApi.dll"]
