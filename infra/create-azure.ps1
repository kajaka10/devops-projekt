<#
.SYNOPSIS
    Tworzy infrastrukturę Azure dla ProductApi: grupę zasobów, plan App Service (Linux, F1) i Web App (.NET 10).

.DESCRIPTION
    Skrypt jest idempotentny (PUT w Azure Resource Manager tworzy albo aktualizuje zasób).
    Wymaga tylko modułu Az.Accounts i zalogowania: Connect-AzAccount.
    Na końcu zapisuje publish profile do pliku poza repozytorium. Jego zawartość trafia do
    GitHub Secrets (AZURE_WEBAPP_PUBLISH_PROFILE), a plik należy usunąć. Nigdy go nie commitujemy.

.EXAMPLE
    ./infra/create-azure.ps1 -Location swedencentral
#>
param(
    [string]$ResourceGroup = "rg-devops-projekt-64274",
    [string]$Location = "swedencentral",  # dozwolony region subskrypcji studenckiej z limitem F1
    [string]$PlanName = "asp-devops-projekt-64274",
    [string]$AppName = "productapi-szlosek-64274",
    [string]$ProfileOutFile = (Join-Path ([IO.Path]::GetTempPath()) "productapi.publishsettings")
)

$ErrorActionPreference = "Stop"
$api = "api-version=2023-12-01"
$sub = (Get-AzContext).Subscription.Id
$rgPath = "/subscriptions/$sub/resourceGroups/$ResourceGroup"
$tags = @{ projekt = "devops-zaliczenie"; autorzy = "Wojciech Szlosek 64274, Karol Wojtas 64410" }

function Invoke-Arm([string]$Method, [string]$Path, $Body) {
    $payload = if ($Body) { $Body | ConvertTo-Json -Depth 10 } else { $null }
    $resp = Invoke-AzRestMethod -Method $Method -Path $Path -Payload $payload
    if ($resp.StatusCode -ge 300) { throw "$Method $Path -> $($resp.StatusCode): $($resp.Content)" }
    return $resp.Content
}

Write-Host "1/4 Grupa zasobów $ResourceGroup ($Location)"
Invoke-Arm PUT "${rgPath}?api-version=2021-04-01" @{ location = $Location; tags = $tags } | Out-Null

Write-Host "2/4 Plan App Service $PlanName (Linux, F1 - darmowy)"
Invoke-Arm PUT "$rgPath/providers/Microsoft.Web/serverfarms/${PlanName}?$api" @{
    location   = $Location
    kind       = "linux"
    tags       = $tags
    sku        = @{ name = "F1"; tier = "Free" }
    properties = @{ reserved = $true }
} | Out-Null

Write-Host "3/4 Web App $AppName (.NET 10, tylko HTTPS)"
Invoke-Arm PUT "$rgPath/providers/Microsoft.Web/sites/${AppName}?$api" @{
    location   = $Location
    kind       = "app,linux"
    tags       = $tags
    properties = @{
        serverFarmId = "$rgPath/providers/Microsoft.Web/serverfarms/$PlanName"
        httpsOnly    = $true
        siteConfig   = @{
            linuxFxVersion  = "DOTNETCORE|10.0"
            ftpsState       = "Disabled"
            minTlsVersion   = "1.2"
            healthCheckPath = "/health"
        }
    }
} | Out-Null

Write-Host "4/4 Publish profile dla GitHub Actions"
# Wdrożenie przez publish profile wymaga włączonego uwierzytelniania SCM (basic auth).
Invoke-Arm PUT "$rgPath/providers/Microsoft.Web/sites/$AppName/basicPublishingCredentialsPolicies/scm?$api" @{
    properties = @{ allow = $true }
} | Out-Null
$xml = Invoke-Arm POST "$rgPath/providers/Microsoft.Web/sites/$AppName/publishxml?$api" @{ format = "WebDeploy" }
Set-Content -Path $ProfileOutFile -Value $xml -Encoding UTF8

Write-Host "Gotowe: https://$AppName.azurewebsites.net"
Write-Host "Publish profile zapisany w: $ProfileOutFile (dodaj do GitHub Secrets, potem usuń plik)"
