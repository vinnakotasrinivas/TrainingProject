param(
    [string]$CustomerId = "cust-42",
    [string]$Sku = "WIDGET",
    [int]$Quantity = 1,
    [decimal]$Amount = 19.99,
    [string]$Url = "http://localhost:5001/orders"
)

$ErrorActionPreference = "Stop"

$body = @{
    customerId = $CustomerId
    sku        = $Sku
    quantity   = $Quantity
    amount     = $Amount
} | ConvertTo-Json

Invoke-RestMethod -Method Post -Uri $Url -ContentType "application/json" -Body $body | ConvertTo-Json
