# dapr init --slim installs these programs and does not start them.
# dapr run still calls the scheduler on localhost:6060 and placement on localhost:6050.
# Without them, every sidecar logs "Failed to connect" about once a second.
# These samples do not use jobs or actors. The connections only keep the logs quiet.

$ErrorActionPreference = "Stop"

$bin = Join-Path $env:USERPROFILE ".dapr\bin"
$scheduler = Join-Path $bin "scheduler.exe"
$placement = Join-Path $bin "placement.exe"

if (-not (Test-Path $scheduler) -or -not (Test-Path $placement)) {
    Write-Host "Dapr runtime binaries are missing from $bin"
    Write-Host "Install the CLI, then initialize without Docker:"
    Write-Host "  winget install Dapr.CLI"
    Write-Host "  dapr init --slim"
    exit 1
}

function Test-Listening([int]$Port) {
    $client = New-Object System.Net.Sockets.TcpClient
    try {
        $client.Connect("127.0.0.1", $Port)
        return $true
    }
    catch {
        return $false
    }
    finally {
        $client.Dispose()
    }
}

$data = Join-Path $env:USERPROFILE ".dapr\scheduler-data"
New-Item -ItemType Directory -Force -Path $data | Out-Null

if (Test-Listening 6060) {
    Write-Host "Scheduler is already listening on localhost:6060"
}
else {
    Start-Process -FilePath $scheduler -ArgumentList @(
        "--port", "6060",
        "--etcd-data-dir", $data,
        "--healthz-port", "58080",
        "--metrics-port", "59090"
    ) -WindowStyle Hidden
    Write-Host "Started scheduler on localhost:6060"
}

if (Test-Listening 6050) {
    Write-Host "Placement is already listening on localhost:6050"
}
else {
    Start-Process -FilePath $placement -ArgumentList @(
        "--port", "6050",
        "--healthz-port", "58081",
        "--metrics-port", "59091"
    ) -WindowStyle Hidden
    Write-Host "Started placement on localhost:6050"
}
