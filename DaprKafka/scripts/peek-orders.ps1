# Prints CloudEvents stored on the Kafka topic. Run this after publishing at least one order.
# The C# handlers never see this envelope. UseCloudEvents unwraps it first.

$ErrorActionPreference = "Stop"
$root = Resolve-Path (Join-Path $PSScriptRoot "..")
$nativeConsumer = Get-ChildItem -Path (Join-Path $root ".tools") -Filter "kafka-console-consumer.bat" -Recurse -ErrorAction SilentlyContinue |
    Select-Object -First 1

if ($nativeConsumer) {
    & $nativeConsumer.FullName `
        --bootstrap-server localhost:9092 `
        --topic orders `
        --from-beginning `
        --max-messages 5 `
        --timeout-ms 8000
    exit $LASTEXITCODE
}

docker exec daprkafka-broker /opt/kafka/bin/kafka-console-consumer.sh `
    --bootstrap-server localhost:19092 `
    --topic orders `
    --from-beginning `
    --max-messages 5 `
    --timeout-ms 8000
