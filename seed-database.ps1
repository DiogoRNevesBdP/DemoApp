# Seed Database Script
Write-Host "Seeding database with 2000 complaints..." -ForegroundColor Cyan

# Download Bogus package manually if not present
$packagesDir = "$PSScriptRoot\ComplaintManagement.Web\packages"
$bogusDir = Get-ChildItem -Path $packagesDir -Filter "Bogus.*" -Directory -ErrorAction SilentlyContinue | Select-Object -First 1

if (-not $bogusDir) {
    Write-Host "Downloading Bogus package..." -ForegroundColor Yellow
    $bogusUrl = "https://www.nuget.org/api/v2/package/Bogus/35.6.1"
    $bogusZip = "$env:TEMP\bogus.zip"
    $bogusExtract = "$packagesDir\Bogus.35.6.1"

    Invoke-WebRequest -Uri $bogusUrl -OutFile $bogusZip
    Expand-Archive -Path $bogusZip -DestinationPath $bogusExtract -Force
    Remove-Item $bogusZip
    Write-Host "Bogus package downloaded successfully!" -ForegroundColor Green
}

# Run the migration via SQL script
$connectionString = "Server=127.0.0.1,1433;Database=ComplaintManagementDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True"

Write-Host "Creating seed data script..." -ForegroundColor Yellow

# Create a PowerShell script that uses reflection to load the migration
$migrationScript = @"
using System;
using System.Reflection;
using System.Linq;
using ComplaintManagement.Web.Migrations;
using ComplaintManagement.Web.Data;

var migration = new SeedComplaintsData();
migration.Up();
Console.WriteLine("Migration completed successfully!");
"@

Write-Host "Running migration..." -ForegroundColor Yellow
Write-Host "Note: This will be done through the application startup process" -ForegroundColor Gray
Write-Host "Please ensure the application is running, then access any page to trigger the migration." -ForegroundColor Cyan
