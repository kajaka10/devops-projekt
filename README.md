# ProductApi — projekt zaliczeniowy DevOps

[![CI](https://github.com/kajaka10/devops-projekt/actions/workflows/ci.yml/badge.svg)](https://github.com/kajaka10/devops-projekt/actions/workflows/ci.yml)
[![CD](https://github.com/kajaka10/devops-projekt/actions/workflows/cd.yml/badge.svg)](https://github.com/kajaka10/devops-projekt/actions/workflows/cd.yml)
[![Release](https://img.shields.io/github/v/release/kajaka10/devops-projekt?label=wersja)](https://github.com/kajaka10/devops-projekt/releases/latest)

Projekt zaliczeniowy z przedmiotu **Cykl życia oprogramowania i narzędzia DevOps** (WSEI / Uniwersytet DSW).
Prosta aplikacja webowa (katalog produktów) z pełnym procesem DevOps: backlog → Git i Pull Requesty → CI → CD do Azure.

**Autorzy:**
- Wojciech Szlosek (64274)
- Karol Wojtas (64410)

## Linki

| Co | Gdzie |
|---|---|
| Aplikacja (Azure App Service) | https://productapi-szlosek-64274.azurewebsites.net |
| Backlog (GitHub Projects) | https://github.com/users/kajaka10/projects/2 |
| Pipeline'y (GitHub Actions) | https://github.com/kajaka10/devops-projekt/actions |
| Wydania (GitHub Releases) | https://github.com/kajaka10/devops-projekt/releases |
| Obraz Docker (GHCR) | `ghcr.io/kajaka10/productapi` |

## Aplikacja

Minimal API w **.NET 10** (`src/ProductApi`).

| Endpoint | Opis |
|---|---|
| `GET /` | strona startowa: wersja, commit, autorzy, lista endpointów |
| `GET /products` | lista produktów, opcjonalny filtr `?category=Peryferia` |
| `GET /products/{id}` | jeden produkt; `404`, gdy nie istnieje |
| `GET /version` | nazwa, wersja (SemVer), commit, autorzy (JSON) |
| `GET /health` | health check (`Healthy`), używany też przez Azure |

Testy (`tests/ProductApi.Tests`, xUnit): **17 testów** — testy jednostkowe klasy `ProductCatalog`
oraz testy integracyjne endpointów przez `WebApplicationFactory`. Pokrycie linii: 100%.

## Uruchomienie lokalnie

Wymagany [.NET SDK 10](https://dotnet.microsoft.com/download) (lub nowszy).

```bash
dotnet run --project src/ProductApi          # aplikacja: adres wypisany w konsoli
dotnet test                                  # testy
```

Albo w kontenerze (wymagany Docker):

```bash
docker compose up --build                    # http://localhost:8080
# lub gotowy obraz z rejestru:
docker run -p 8080:8080 ghcr.io/kajaka10/productapi:latest
```

## Proces DevOps

```mermaid
flowchart LR
    A[Zadanie w backlogu<br/>GitHub Projects] --> B[Gałąź feature/*<br/>commity z #numerem]
    B --> C[Pull Request do main]
    C --> D{CI<br/>lint · build · testy<br/>pokrycie ≥ 80% · Docker}
    D -- czerwone --> B
    D -- zielone --> E[Merge do main]
    E --> F[CD: CI ponownie]
    F --> G[Wersja SemVer]
    G --> H[Obraz → GHCR]
    G --> I[Wdrożenie →<br/>Azure App Service]
    I --> J[Test dymny]
    H --> K[Tag + GitHub Release]
    J --> K
```

### 1. Backlog i zadania
Projekt rozpisany na 12 zadań w [GitHub Projects](https://github.com/users/kajaka10/projects/2) (statusy Todo / In Progress / Done, etykiety).
Każdy commit odwołuje się do zadania (`#numer`), a Pull Request zamyka je słowem `Closes #numer`.

### 2. Repozytorium i Git
Praca na gałęziach `feature/*`, `fix/*`, `docs/*` i scalanie przez Pull Request.
Gałąź `main` jest chroniona: bezpośredni push jest zablokowany, a scalenie wymaga zielonego CI (dotyczy także administratora).
Commity w konwencji [Conventional Commits](https://www.conventionalcommits.org/pl/) (`feat:`, `fix:`, `ci:`, `docs:`…), z której wynika numer wersji.

### 3. CI — [`.github/workflows/ci.yml`](.github/workflows/ci.yml)
Uruchamiany na każdym Pull Requeście do `main` (i z pipeline'u CD przez `workflow_call`). Trzy równoległe zadania:

| Zadanie | Co robi |
|---|---|
| **Quality Gate: lint workflowów + testy skryptów** | `actionlint` (składnia workflowów + shellcheck), testy skryptu wersjonowania |
| **Build, testy i Quality Gate** | restore → kontrola formatowania → build Release (ostrzeżenia = błędy) → testy z pokryciem → raport testów (zakładka *Checks*) → raport pokrycia (podsumowanie + komentarz w PR) → **próg pokrycia 80%** → artefakt `test-results` |
| **Obraz Docker + test kontenera** | build obrazu, uruchomienie kontenera, sprawdzenie `/health`, `/products`, `/version` i tego, że kontener nie działa jako root |

### 4. CD — [`.github/workflows/cd.yml`](.github/workflows/cd.yml)
Uruchamiany po scaleniu do `main` (zmiany samej dokumentacji go nie uruchamiają):
1. **CI**: te same kontrole co w PR
2. **Wersja**: wyliczenie wersji SemVer z historii commitów
3. **Publikacja obrazu** `ghcr.io/kajaka10/productapi:<wersja>` i `:latest`
4. **Wdrożenie do Azure App Service** (środowisko `production`) i test dymny publicznego adresu: aplikacja musi zwrócić nową wersję
5. **Tag `vX.Y.Z` i GitHub Release** z automatycznymi notatkami (dopiero po udanym wdrożeniu)

### 5. Infrastruktura — [`infra/create-azure.ps1`](infra/create-azure.ps1)
Grupa zasobów `rg-devops-projekt-64274`, plan App Service **F1 (darmowy, Linux)**, Web App z runtime `DOTNETCORE|10.0`,
tylko HTTPS, TLS ≥ 1.2, wyłączone FTP, health check `/health`. Region `swedencentral`: polityka subskrypcji
Azure for Students dopuszcza tylko wybrane regiony, a w `polandcentral` limit planów F1 wynosi 0.

## Elementy do wyboru

| Nr | Element | Realizacja |
|---|---|---|
| 7 | **Konteneryzacja** | wieloetapowy [`Dockerfile`](Dockerfile) (SDK → runtime, użytkownik bez root, cache warstwy restore), [`docker-compose.yml`](docker-compose.yml), test kontenera w CI, publikacja obrazu w GHCR przy każdym wydaniu |
| 9 | **Automatyczne wersjonowanie** | [`scripts/next-version.sh`](scripts/next-version.sh): `feat:` → MINOR, `BREAKING CHANGE`/`!` → MAJOR, reszta → PATCH; wersja w buildzie (`/version`), tag obrazu, tag git i GitHub Release |
| 11 | **Sekrety** | publish profile Azure tylko w **GitHub Secrets** (sekret środowiska `production`: `AZURE_WEBAPP_PUBLISH_PROFILE`), nazwa aplikacji jako zmienna środowiska; logowanie do GHCR automatycznym `GITHUB_TOKEN`; włączone secret scanning i push protection. W repozytorium nie ma żadnych haseł ani kluczy. |
| 13 | **Quality Gate** | ostrzeżenia kompilatora i analizatorów = błędy, `dotnet format --verify-no-changes`, `actionlint`, próg pokrycia 80%, ochrona `main` (wymagane 3 zielone kontrole i PR) |

## Struktura repozytorium

```
.github/workflows/ci.yml       pipeline CI
.github/workflows/cd.yml       pipeline CD
infra/create-azure.ps1         tworzenie zasobów Azure
scripts/next-version.sh        wyliczanie wersji SemVer (+ testy)
src/ProductApi/                aplikacja
tests/ProductApi.Tests/        testy xUnit
Dockerfile, docker-compose.yml konteneryzacja
Directory.Build.props          wspólne ustawienia buildu (Quality Gate)
```
