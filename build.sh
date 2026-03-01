#!/bin/bash
# ./build.sh        - build + test
# ./build.sh --docker - also build docker images

set -e

cd "$(dirname "${BASH_SOURCE[0]}")"

echo "Build..."

# 1. Restore & Build Backend
echo ""
echo "[1/4] Building backend..."
dotnet restore
dotnet build --no-restore -c Release

# 2. Run Tests
echo ""
echo "[2/4] Running tests..."
dotnet test --no-build -c Release --verbosity minimal

# 3. Build Frontend
echo ""
echo "[3/4] Building frontend..."
cd frontend
npm ci
npm run build
cd ..

# 4. Optional: Docker
if [ "$1" = "--docker" ]; then
    echo ""
    echo "[4/4] Building Docker images..."
    docker compose build 2>/dev/null || docker-compose build
else
    echo ""
    echo "[4/4] Skipping Docker (use --docker to build images)"
fi

echo ""
echo "Done."
