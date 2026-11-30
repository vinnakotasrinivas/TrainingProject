$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

if (-not (Get-Command python -ErrorAction SilentlyContinue)) {
    Write-Error "Python is not on PATH."
}

Write-Host "Creating .venv and installing boto3 plus the Moto emulator..."
python -m venv .venv
.\.venv\Scripts\python.exe -m pip install --upgrade pip
.\.venv\Scripts\python.exe -m pip install -r python\requirements.txt

$emulatorUp = $false
try {
    $probe = New-Object System.Net.Sockets.TcpClient
    $probe.Connect("127.0.0.1", 9324)
    $emulatorUp = $probe.Connected
    $probe.Close()
} catch {
    $emulatorUp = $false
}

if (-not $emulatorUp) {
    Write-Host "Starting the Moto SQS emulator on http://127.0.0.1:9324 ..."
    Start-Process -FilePath ".\.venv\Scripts\python.exe" `
        -ArgumentList "-m","moto.server","-H","127.0.0.1","-p","9324" `
        -WorkingDirectory $PSScriptRoot `
        -WindowStyle Minimized
    Start-Sleep -Seconds 2
}

Write-Host ""
Write-Host "SQS API: http://127.0.0.1:9324"
Write-Host ""
Write-Host "Next, from this folder:"
Write-Host "  dotnet run --project csharp\SqsLessons -- 00"
Write-Host "  dotnet run --project csharp\SqsLessons -- 01"
