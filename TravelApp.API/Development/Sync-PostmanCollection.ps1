param(
    [Parameter(Mandatory = $true)]
    [string]$BaseUrl,
    [string]$OpenApiPath = "/openapi/v1.json",
    [string]$CollectionName = "Local API"
)

$ErrorActionPreference = "Stop"

# Project paths
$projectDirectory = Split-Path -Parent $PSScriptRoot

$specificationDirectory = Join-Path $projectDirectory "postman/specs"
$specificationPath = Join-Path $specificationDirectory "openapi.json"

$collectionsDirectory = Join-Path $projectDirectory "postman/collections"
$workflowPath = Join-Path $projectDirectory ".postman/workflows.yaml"

$openApiUrl = "$($BaseUrl.TrimEnd('/'))$OpenApiPath"

Push-Location $projectDirectory

try {
    Write-Host "[Postman] Starting synchronization..."

    # Verify Postman CLI installation
    if (-not (Get-Command postman -ErrorAction SilentlyContinue)) {
        throw "Postman CLI is not installed or available in PATH."
    }

    # Create required directories
    New-Item -ItemType Directory `
        -Path $specificationDirectory `
        -Force | Out-Null

    New-Item -ItemType Directory `
        -Path $collectionsDirectory `
        -Force | Out-Null

    # Retrieve the latest OpenAPI specification
    Write-Host "[Postman] Retrieving $openApiUrl"

    $openApiSpecification = Invoke-RestMethod `
        -Uri $openApiUrl `
        -Method Get `
        -TimeoutSec 30

    # Validate the retrieved specification
    if (-not $openApiSpecification.openapi) {
        throw "The response is not a valid OpenAPI 3 document."
    }

    if ($null -eq $openApiSpecification.paths) {
        throw "The OpenAPI document does not contain a paths object."
    }

    # Configure the active local server
    $openApiSpecification | Add-Member `
        -MemberType NoteProperty `
        -Name "servers" `
        -Value @(@{ url = $BaseUrl }) `
        -Force

    $latestSpecificationJson = $openApiSpecification |
        ConvertTo-Json -Depth 100

    # Check whether the specification has changed
    $hasSpecificationChanged = $true

    if (Test-Path -LiteralPath $specificationPath) {
        $existingSpecificationJson = Get-Content `
            -LiteralPath $specificationPath `
            -Raw

        $hasSpecificationChanged =
            $existingSpecificationJson.Trim() -cne
            $latestSpecificationJson.Trim()
    }

    if ($hasSpecificationChanged) {
        Write-Host "[Postman] OpenAPI specification changed."

        Set-Content `
            -LiteralPath $specificationPath `
            -Value $latestSpecificationJson `
            -Encoding utf8
    }
    else {
        Write-Host "[Postman] OpenAPI specification unchanged."
    }

    # Find the specific collection directory
    $matchingCollections = @(
        Get-ChildItem `
            -LiteralPath $collectionsDirectory `
            -Directory |
        Where-Object {
            $_.Name -eq $CollectionName
        }
    )

    $doesCollectionExist = $matchingCollections.Count -gt 0

    $doesWorkflowExist = Test-Path `
        -LiteralPath $workflowPath `
        -PathType Leaf

    # Generate a missing collection
    if (-not $doesCollectionExist) {
        Write-Host "[Postman] Collection does not exist."
        Write-Host "[Postman] Generating '$CollectionName'..."

        postman spec generate collection $specificationPath `
            --name $CollectionName `
            --folder-strategy Tags

        if ($LASTEXITCODE -ne 0) {
            throw "Collection generation failed. Exit code: $LASTEXITCODE."
        }

        Write-Host "[Postman] Collection generated successfully." `
            -ForegroundColor Green

        return
    }

    # Protect existing collections with missing workflow metadata
    if (-not $doesWorkflowExist) {
        throw "Collection '$CollectionName' exists, but its workflow metadata is missing. Restore the workflow file before synchronizing."
    }

    # Synchronize the existing linked collection
    Write-Host "[Postman] Synchronizing '$CollectionName'..."

    postman spec sync collection $specificationPath

    $synchronizationExitCode = $LASTEXITCODE

    # Protect manually maintained collection content
    if ($synchronizationExitCode -eq 8) {
        throw "Synchronization cancelled because existing collection content would be removed. Review the reported changes before proceeding."
    }

    if ($synchronizationExitCode -ne 0) {
        throw "Collection synchronization failed. Exit code: $synchronizationExitCode."
    }

    Write-Host "[Postman] Synchronization completed successfully." `
        -ForegroundColor Green
}
catch {
    Write-Host "[Postman] $($_.Exception.Message)" `
        -ForegroundColor Red

    exit 1
}
finally {
    Pop-Location
}