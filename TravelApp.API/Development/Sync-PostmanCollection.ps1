param(
    [Parameter(Mandatory = $true)]
    [string]$BaseUrl,
    [string]$OpenApiPath = "/openapi/v1.json",
    [string]$CollectionName = "Local API"
)

$ErrorActionPreference = "Stop"

$projectDirectory = Split-Path -Parent $PSScriptRoot
$specificationDirectory = Join-Path $projectDirectory "postman/specs"
$specificationPath = Join-Path $specificationDirectory "openapi.json"
$workflowPath = Join-Path $projectDirectory ".postman/workflows.yaml"
$openApiUrl = "$($BaseUrl.TrimEnd('/'))$OpenApiPath"

Push-Location $projectDirectory

try {
    Write-Host "[Postman] Starting synchronization..."

    # Verify that Postman CLI is installed.
    if (-not (Get-Command postman -ErrorAction SilentlyContinue)) {
        throw "Postman CLI is not installed or available in PATH."
    }

    # Create the specification directory.
    New-Item -ItemType Directory -Path $specificationDirectory -Force | Out-Null

    # Retrieve the latest OpenAPI specification.
    Write-Host "[Postman] Retrieving $openApiUrl"

    $openApiSpecification = Invoke-RestMethod -Uri $openApiUrl -Method Get -TimeoutSec 30

    # Configure the collection to target the running local API.
    $openApiSpecification.servers = @(
        @{
            url = $BaseUrl
        }
    )

    $openApiSpecification | ConvertTo-Json -Depth 100 | Set-Content -Path $specificationPath -Encoding utf8

    # Generate or synchronize the collection.
    if (Test-Path $workflowPath) {
        Write-Host "[Postman] Synchronizing existing collection..."

        postman spec sync collection $specificationPath
    }
    else {
        Write-Host "[Postman] Generating collection..."

        postman spec generate collection $specificationPath --name $CollectionName --folder-strategy Tags
    }

    if ($LASTEXITCODE -ne 0) {
        throw "Postman CLI failed with exit code $LASTEXITCODE."
    }

    Write-Host "[Postman] Synchronization completed." -ForegroundColor Green
}
catch {
    Write-Host "[Postman] $($_.Exception.Message)" -ForegroundColor Red

    exit 1
}
finally {
    Pop-Location
}