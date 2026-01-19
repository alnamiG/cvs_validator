# Test script for CSV Validator
$csvPath = Join-Path $PSScriptRoot "Datalog - Station 1.csv"
$exePath = Join-Path $PSScriptRoot "bin\Debug\net10.0\CsvValidator.exe"

Write-Host "Testing CSV Validator..."
Write-Host "CSV File: $csvPath"
Write-Host "Executable: $exePath"
Write-Host ""

# Create input string
$input = @"
$csvPath
UTC+0
n
n
"@

# Run the application with input
$input | & $exePath
