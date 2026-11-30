# Starts one ASP.NET app with a Dapr sidecar.
# The sidecar loads components/*.yaml, so every app talks to the same Kafka pub/sub component.
# Each app id gets its own sidecar ports. The app id becomes the Kafka consumer group.

param(
    [Parameter(Mandatory = $true)][string]$AppId,
    [Parameter(Mandatory = $true)][int]$AppPort,
    [Parameter(Mandatory = $true)][int]$DaprHttpPort,
    [Parameter(Mandatory = $true)][int]$DaprGrpcPort,
    [Parameter(Mandatory = $true)][string]$Project,
    [string]$InstanceName
)

$ErrorActionPreference = "Stop"

if (-not (Get-Command dapr -ErrorAction SilentlyContinue)) {
    Write-Host "The Dapr CLI is not on PATH."
    Write-Host "winget installs dapr.exe at C:\dapr and adds C:\dapr to the user PATH."
    Write-Host "A terminal opened before that install keeps the old PATH. Close it, open a new one, and run: dapr version"
    Write-Host "Install the CLI only when C:\dapr\dapr.exe is missing:"
    Write-Host "  winget install Dapr.CLI"
    Write-Host "  dapr init --slim"
    exit 1
}

$root = Resolve-Path (Join-Path $PSScriptRoot "..")
if ($InstanceName) {
    $env:INSTANCE_NAME = $InstanceName
}

Write-Host "app-id=$AppId  app=http://localhost:$AppPort  sidecar=http://localhost:$DaprHttpPort"

dapr run `
    --app-id $AppId `
    --app-port $AppPort `
    --dapr-http-port $DaprHttpPort `
    --dapr-grpc-port $DaprGrpcPort `
    --resources-path (Join-Path $root "components") `
    -- dotnet run --project (Join-Path $root $Project) --urls "http://localhost:$AppPort"
