# Domain Layer Migration Script for ImportCost Pro
param([switch]$SkipPrompt = $false)
$ErrorActionPreference = "Stop"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Domain Layer Migration Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$rootPath = Get-Location
$persistenceEntitiesPath = Join-Path $rootPath "Persistence\Entities"
$domainPath = Join-Path $rootPath "Domain"
$domainEntitiesPath = Join-Path $domainPath "Entities"

# Step 1: Create Domain folder structure
Write-Host "[1] Creating Domain folder structure..." -ForegroundColor Cyan
if (-not (Test-Path $domainPath)) {
    New-Item -ItemType Directory -Path $domainPath | Out-Null
    Write-Host "[OK] Created Domain folder" -ForegroundColor Green
}
if (-not (Test-Path $domainEntitiesPath)) {
    New-Item -ItemType Directory -Path $domainEntitiesPath | Out-Null
    Write-Host "[OK] Created Domain/Entities folder" -ForegroundColor Green
}

# Step 2: Move entity files
Write-Host "[2] Moving entity files..." -ForegroundColor Cyan
$entityFiles = "Pais.cs","Moneda.cs","Importador.cs","Proveedor.cs","Producto.cs","CategoriaArancelaria.cs","TasaCambio.cs","OrdenImportacion.cs","DetalleProducto.cs","GastoImportacion.cs","ConfiguracionImpuestos.cs","LandedCostResultado.cs"
$movedCount = 0
foreach ($file in $entityFiles) {
    $sourcePath = Join-Path $persistenceEntitiesPath $file
    $destPath = Join-Path $domainEntitiesPath $file
    if (Test-Path $sourcePath) {
        Move-Item -Path $sourcePath -Destination $destPath -Force
        Write-Host "[OK] Moved $file" -ForegroundColor Green
        $movedCount++
    }
}
Write-Host "Moved $movedCount files" -ForegroundColor Cyan

# Step 3: Update namespaces
Write-Host "[3] Updating namespaces in entity files..." -ForegroundColor Cyan
$entityFilesInDomain = Get-ChildItem -Path $domainEntitiesPath -Filter "*.cs" -ErrorAction SilentlyContinue
$updateCount = 0
foreach ($file in $entityFilesInDomain) {
    $content = Get-Content -Path $file.FullName -Raw -Encoding UTF8
    $originalContent = $content
    $content = $content -replace "namespace Persistence\.Entities;", "namespace Domain.Entities;"
    $content = $content -replace "namespace Persistence\.Entities\s*\{", "namespace Domain.Entities
{"
    if ($originalContent -ne $content) {
        Set-Content -Path $file.FullName -Value $content -Encoding UTF8 -NoNewline
        Write-Host "[OK] Updated $($file.Name)" -ForegroundColor Green
        $updateCount++
    }
}

# Step 4: Create Domain.csproj
Write-Host "[4] Creating Domain.csproj..." -ForegroundColor Cyan
$csprojContent = @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <LangVersion>latest</LangVersion>
  </PropertyGroup>
</Project>
'@
$csprojPath = Join-Path $domainPath "Domain.csproj"
Set-Content -Path $csprojPath -Value $csprojContent -Encoding UTF8 -NoNewline
Write-Host "[OK] Created Domain.csproj" -ForegroundColor Green

# Step 5: Create _GlobalUsings.cs
Write-Host "[5] Creating _GlobalUsings.cs..." -ForegroundColor Cyan
$globalUsingsContent = @'
global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.Text;
global using System.Threading.Tasks;
'@
$globalUsingsPath = Join-Path $domainPath "_GlobalUsings.cs"
Set-Content -Path $globalUsingsPath -Value $globalUsingsContent -Encoding UTF8 -NoNewline
Write-Host "[OK] Created _GlobalUsings.cs" -ForegroundColor Green

# Step 6: Cleanup
Write-Host "[6] Cleanup..." -ForegroundColor Cyan
$remainingFiles = @(Get-ChildItem -Path $persistenceEntitiesPath -Filter "*.cs" -ErrorAction SilentlyContinue).Count
if ($remainingFiles -eq 0) {
    Remove-Item -Path $persistenceEntitiesPath -Force -ErrorAction SilentlyContinue
    Write-Host "[OK] Removed empty Persistence/Entities folder" -ForegroundColor Green
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "MIGRATION COMPLETE" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "NEXT MANUAL STEPS:" -ForegroundColor Yellow
Write-Host ""
Write-Host "A) Update Persistence/Context/AppDbContext.cs:" -ForegroundColor Cyan
Write-Host "   Change: using Persistence.Entities;" -ForegroundColor Red
Write-Host "   To:     using Domain.Entities;" -ForegroundColor Green
Write-Host ""
Write-Host "B) Update Persistence.csproj:" -ForegroundColor Cyan
Write-Host "   Add before </Project>:" -ForegroundColor Yellow
Write-Host "   <ItemGroup><ProjectReference Include=\"..\Domain\Domain.csproj\" /></ItemGroup>" -ForegroundColor Green
Write-Host ""
Write-Host "C) Add Domain project to solution in Visual Studio:" -ForegroundColor Cyan
Write-Host "   1. Right-click Solution -> Add -> Existing Project" -ForegroundColor Yellow
Write-Host "   2. Browse to Domain/Domain.csproj" -ForegroundColor Yellow
Write-Host "   3. Click Open" -ForegroundColor Yellow
Write-Host ""
Write-Host "D) Rebuild solution:" -ForegroundColor Cyan
Write-Host "   Build -> Rebuild Solution" -ForegroundColor Yellow
Write-Host ""
Write-Host "E) After rebuild succeeds, run:" -ForegroundColor Green
Write-Host "   git add ." -ForegroundColor Green
Write-Host "   git commit -m \"chore: migrate entities to Domain layer\"" -ForegroundColor Green
Write-Host ""
