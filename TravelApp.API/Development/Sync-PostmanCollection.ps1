# We get parameters from the command line of whoever runs the script.
param(
    [Parameter(Mandatory = $true)]
    [string]$BaseUrl,

    [Parameter(Mandatory = $true)]
    [string]$OpenApiPath,

    [Parameter(Mandatory = $true)]
    [string]$CollectionName
)

$ErrorActionPreference = "Stop"                                             # Stop the script at the first error instead of continuing.

# Project paths
$apiProjectDirectory = Split-Path -Parent $PSScriptRoot                     # This is the API project directory.
$solutionDirectory = Split-Path -Parent $apiProjectDirectory                # This is the solution directory.

$postmanDirectory = Join-Path $solutionDirectory "postman"                  # This is the Postman directory.

$specificationDirectory = Join-Path $postmanDirectory "specs"               # This is the specification directory.
$specificationPath = Join-Path $specificationDirectory "openapi.json"       # This is the specification path.

$collectionsDirectory = Join-Path $postmanDirectory "collections"           # This is the collections directory.

$workflowPath = Join-Path $solutionDirectory ".postman/workflows.yaml"      # This is the workflow path.
$resourcesPath = Join-Path $solutionDirectory ".postman/resources.yaml"     # This is the resources path.

$openApiUrl = "$($BaseUrl.TrimEnd('/'))$OpenApiPath"                        # This is the OpenAPI URL.

# This pushes the script to the solution directory, so that the Postman CLI can be used.
Push-Location $solutionDirectory

try {
    Write-Host "[PostmanSync] Starting synchronization..."

    # 1. Check if Node.js and npm are installed. If not, install Node.js with winget.
    # 2. Check if Postman CLI is installed. If not, install it with npm.
    if (-not (Get-Command postman -ErrorAction SilentlyContinue)) {
        # 1.1. Check if npm is installed,if not, install Node.js with winget.
        if (-not (Get-Command npm -ErrorAction SilentlyContinue)) {
            # 1.2. Check if winget is installed, if not, throw an error.
            if (-not (Get-Command winget -ErrorAction SilentlyContinue)) {
                throw "Postman CLI, npm, and winget are not installed, and winget was not found on PATH."
            }

            # 1.3. Install Node.js with winget
            Write-Host "[PostmanSync] npm is missing. Installing Node.js with winget..." -ForegroundColor Yellow
            winget install --id OpenJS.NodeJS.LTS --exact --silent --disable-interactivity --accept-package-agreements --accept-source-agreements
            $env:Path = [System.Environment]::GetEnvironmentVariable('Path', 'Machine') + ';' + [System.Environment]::GetEnvironmentVariable('Path', 'User')
            
            # 1.4. Check again if npm is installed, if not, throw an error.
            if (-not (Get-Command npm -ErrorAction SilentlyContinue)) {
                throw "npm was not found after the Node.js installation. Exit code: $LASTEXITCODE."
            }
        }

        # 2. Check if Postman CLI is installed. If not, install it with npm.
        Write-Host "[PostmanSync] Postman CLI is missing. Installing with npm..." -ForegroundColor Yellow
        npm install -g postman-cli
        if ($LASTEXITCODE -ne 0) {
            throw "Postman CLI installation failed. Exit code: $LASTEXITCODE."
        }

        # 2.1. Check again if Postman CLI is installed, if not, throw an error.
        if (-not (Get-Command postman -ErrorAction SilentlyContinue)) {
            throw "Postman CLI is not installed after installation attempt."
        }
    }

    # 3. Stop if the Postman workspace file is missing. Without it, collections would be created in the wrong place.
    if (-not (Test-Path -LiteralPath $resourcesPath -PathType Leaf)) {
        throw "Postman workspace configuration was not found."
    }

    # 4. Create the folders for the OpenAPI file and the collections. An existing folder is left as it is.
    New-Item -ItemType Directory -Path $specificationDirectory -Force | Out-Null
    New-Item -ItemType Directory -Path $collectionsDirectory -Force | Out-Null

    # 5. Download the current OpenAPI document from the running API. Give up if it takes longer than 30 seconds.
    Write-Host "[PostmanSync] Retrieving $openApiUrl"
    $openApiSpecification = Invoke-RestMethod -Uri $openApiUrl -Method Get -TimeoutSec 30

    # 5.1. The retrieved OpenAPI document must say that it is an OpenAPI document, and it must list the API paths.
    if (-not $openApiSpecification.openapi) {
        throw "The response is not a valid OpenAPI 3 document."
    }

    if ($null -eq $openApiSpecification.paths) {
        throw "The OpenAPI document does not contain a paths object."
    }

    # 6. Point the document at this running API, so Postman calls this machine instead of an old server address.
    $openApiSpecification | Add-Member -MemberType NoteProperty -Name "servers" -Value @(@{ url = $BaseUrl }) -Force

    # Turn the document into text, so it can be compared with the saved file and written to disk.
    $latestSpecificationJson = $openApiSpecification | ConvertTo-Json -Depth 100

    # 7. Compare the downloaded document with the saved file. A missing saved file counts as a change.
    $hasSpecificationChanged = $true                                                         # Assume it changed until a saved file proves otherwise.

    if (Test-Path -LiteralPath $specificationPath) {
        $existingSpecificationJson = Get-Content -LiteralPath $specificationPath -Raw       # Read the whole saved file as one piece of text.

        # Keep going only when the two texts are not exactly the same, including capital letters.
        $hasSpecificationChanged = $existingSpecificationJson.Trim() -cne $latestSpecificationJson.Trim()
    }

    # 7.1. Save the document only when the text changed.
    if ($hasSpecificationChanged) {
        Write-Host "[PostmanSync] OpenAPI specification changed."

        Set-Content -LiteralPath $specificationPath -Value $latestSpecificationJson -Encoding utf8
    }
    else {
        Write-Host "[PostmanSync] OpenAPI specification unchanged."
    }

    # 8. Look for a collection folder with the configured name, and check that its workflow file is still there.
    $matchingCollections = @(Get-ChildItem -LiteralPath $collectionsDirectory -Directory | Where-Object { $_.Name -eq $CollectionName })

    $doesCollectionExist = $matchingCollections.Count -gt 0                                  # True when one matching folder was found.
    $doesWorkflowExist = Test-Path -LiteralPath $workflowPath -PathType Leaf                 # True when the workflow file exists.

    # 9. A missing collection is created once from the OpenAPI file, grouped by its tags. This run stops after that.
    if (-not $doesCollectionExist) {
        Write-Host "[PostmanSync] Collection does not exist."
        Write-Host "[PostmanSync] Generating '$CollectionName'..."

        postman spec generate collection $specificationPath --name $CollectionName --folder-strategy Tags

        # The number below is the result of the postman command. Zero means it succeeded.
        if ($LASTEXITCODE -ne 0) {
            throw "Collection generation failed. Exit code: $LASTEXITCODE."
        }

        Write-Host "[PostmanSync] Collection generated successfully." -ForegroundColor Green

        return                                                                                # Leave here. The cleanup at the bottom still runs.
    }

    # 10. Refuse to update an existing collection when its workflow file is gone. That file is what links the folder to Postman.
    if (-not $doesWorkflowExist) {
        throw "Collection '$CollectionName' exists, but its workflow metadata is missing. Restore the workflow file before synchronizing."
    }

    # 11. Update the existing collection from the OpenAPI file.
    Write-Host "[PostmanSync] Synchronizing '$CollectionName'..."

    postman spec sync collection $specificationPath

    $synchronizationExitCode = $LASTEXITCODE                                                  # Save the result before another command replaces it.

    # 11.1. Code 8 means Postman would have to delete something you wrote yourself, such as a test script or a header.
    # The update is skipped so those scripts stay. The old request also stays when you delete the endpoint in code.
    # Remove that one request in the collection yourself. Do not force the update, or your scripts go with it.
    if ($synchronizationExitCode -eq 8) {
        throw "Synchronization cancelled because existing collection content would be removed. Review the reported changes before proceeding."
    }

    # 11.2. Any other result than zero is a failed update.
    if ($synchronizationExitCode -ne 0) {
        throw "Collection synchronization failed. Exit code: $synchronizationExitCode."
    }

    Write-Host "[PostmanSync] Synchronization completed successfully." -ForegroundColor Green
}
catch {
    # Any stopped error above lands here. Show it in red, and tell the caller that the script failed.
    Write-Host "[PostmanSync] $($_.Exception.Message)" -ForegroundColor Red

    exit 1
}
finally {
    # This always runs, after success, an error, or the early return above. Go back to the folder the shell started in.
    Pop-Location
}
