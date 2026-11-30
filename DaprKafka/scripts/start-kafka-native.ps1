# Starts Apache Kafka as a normal Windows process. No Docker and no virtualization.
# First run downloads the Kafka binary into .tools\ (about 120 MB).
# Leave this window open. The broker listens on localhost:9092, which is
# the address already set in components/kafka-pubsub.yaml.

$ErrorActionPreference = "Stop"

$version = "4.4.0"
$kafkaName = "kafka_2.13-$version"
$root = Resolve-Path (Join-Path $PSScriptRoot "..")
$tools = Join-Path $root ".tools"
$kafkaHome = Join-Path $tools $kafkaName
$logDir = Join-Path $tools "kafka-logs"
$configPath = Join-Path $tools "server.properties"
$serverBat = Join-Path $kafkaHome "bin\windows\kafka-server-start.bat"

if (-not (Get-Command java -ErrorAction SilentlyContinue)) {
    Write-Host "Java is not on PATH."
    Write-Host "Kafka runs on the JVM. That is a normal Windows program and does not need Hyper-V."
    Write-Host "Install a JDK, open a new terminal, and run this script again:"
    Write-Host "  winget install Microsoft.OpenJDK.17"
    exit 1
}

$java = (Get-Command java).Source
$classpath = Join-Path $kafkaHome "libs\*"
$log4j = Join-Path $kafkaHome "config\log4j2.yaml"

$previousErrorAction = $ErrorActionPreference
$ErrorActionPreference = "Continue"
$javaVersion = (& java -version 2>&1 | Out-String)
$ErrorActionPreference = $previousErrorAction
if ($javaVersion -notmatch 'version "(1[7-9]|[2-9][0-9])') {
    Write-Host "Kafka $version needs Java 17 or newer. java -version reported:"
    Write-Host $javaVersion
    Write-Host "Install a current JDK, open a new terminal, and run this script again:"
    Write-Host "  winget install Microsoft.OpenJDK.17"
    exit 1
}

if (-not (Test-Path $serverBat)) {
    New-Item -ItemType Directory -Force -Path $tools | Out-Null
    $archive = Join-Path $tools "$kafkaName.tgz"
    $url = "https://downloads.apache.org/kafka/$version/$kafkaName.tgz"
    Write-Host "Downloading $url"
    Invoke-WebRequest -Uri $url -OutFile $archive -UseBasicParsing
    tar -xzf $archive -C $tools
}

if (-not (Test-Path $serverBat)) {
    Write-Host "Kafka did not extract to $kafkaHome"
    exit 1
}

$logDirForKafka = $logDir.Replace("\", "/")
$bundled = Get-Content (Join-Path $kafkaHome "config\server.properties") -Raw
$local = $bundled `
    -replace "log\.dirs=.*", "log.dirs=$logDirForKafka" `
    -replace "num\.partitions=.*", "num.partitions=3"
if ($local -notmatch "group\.initial\.rebalance\.delay\.ms") {
    $local += "`r`ngroup.initial.rebalance.delay.ms=0`r`n"
}
Set-Content -Path $configPath -Value $local -Encoding ascii
New-Item -ItemType Directory -Force -Path $logDir | Out-Null

if (-not (Test-Path (Join-Path $logDir "meta.properties"))) {
    Write-Host "Formatting a new Kafka data directory."
    # Java expands libs\* itself. The Windows .bat files list every jar on one
    # command line, which exceeds the 8191-character limit under a long repo path.
    $clusterId = (& $java -Xmx256M -cp $classpath kafka.tools.StorageTool random-uuid | Out-String).Trim()
    if ([string]::IsNullOrWhiteSpace($clusterId)) {
        Write-Host "Kafka did not return a cluster id."
        exit 1
    }
    & $java -Xmx512M "-Dlog4j2.configurationFile=$log4j" -cp $classpath kafka.tools.StorageTool format --standalone -t $clusterId -c $configPath
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
}

Write-Host "Kafka is starting on localhost:9092. Leave this window open."
& $java -Xmx1G -Xms1G "-Dlog4j2.configurationFile=$log4j" -cp $classpath kafka.Kafka $configPath
