# .\build.ps1        - build + test
# .\build.ps1 -Docker - also build docker images

param(
    [switch]$Docker
)

$ErrorActionPreference = "Stop"

Write-Host "Build..." -ForegroundColor Cyan

# 1. Restore & Build Backend
Write-Host "`n[1/4] Building backend..." -ForegroundColor Yellow
Push-Location $PSScriptRoot
dotnet restore
if ($LASTEXITCODE -ne 0) { Pop-Location; exit 1 }
dotnet build --no-restore -c Release
if ($LASTEXITCODE -ne 0) { Pop-Location; exit 1 }
Pop-Location

# 2. Run Tests
Write-Host "`n[2/4] Running tests..." -ForegroundColor Yellow
dotnet test --no-build -c Release --verbosity minimal
if ($LASTEXITCODE -ne 0) { exit 1 }

# 3. Build Frontend
Write-Host "`n[3/4] Building frontend..." -ForegroundColor Yellow
Push-Location frontend
npm ci
if ($LASTEXITCODE -ne 0) { Pop-Location; exit 1 }
npm run build
if ($LASTEXITCODE -ne 0) { Pop-Location; exit 1 }
Pop-Location

# 4. Optional: Docker
if ($Docker) {
    Write-Host "`n[4/4] Building Docker images..." -ForegroundColor Yellow
    docker compose build 2>$null; if ($LASTEXITCODE -ne 0) { docker-compose build }
    if ($LASTEXITCODE -ne 0) { exit 1 }
} else {
    Write-Host "`n[4/4] Skipping Docker (use -Docker to build images)" -ForegroundColor Gray
}

Write-Host "`nDone." -ForegroundColor Green
