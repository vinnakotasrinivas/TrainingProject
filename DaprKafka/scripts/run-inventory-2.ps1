# Same app id as run-inventory.ps1, so both processes join one Kafka consumer group
# and split the three partitions. Use different customer ids to see the split.
& "$PSScriptRoot\run-app.ps1" -AppId inventory -AppPort 5012 -DaprHttpPort 3512 -DaprGrpcPort 50012 -Project "src\Inventory\Inventory.csproj" -InstanceName "inventory-b"
