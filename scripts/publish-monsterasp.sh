#!/bin/bash
# Builds the website and API as one package: publish/savings-portal.zip (see docs/DEPLOYMENT.md).
# Extra options go to "dotnet publish", for example: -r win-x64 --self-contained
set -euo pipefail
cd "$(dirname "$0")/.."

rm -rf publish
(cd frontend && { [ -d node_modules ] || npm ci; } && npm run build)

# Workstation garbage collection uses less memory; the free plan has only 256 MB.
dotnet publish backend/SavingsPortal.Api -c Release -o publish/site -p:ServerGarbageCollection=false "$@"

mkdir -p publish/site/wwwroot
cp -R frontend/dist/. publish/site/wwwroot/
rm -f publish/site/appsettings.Development.json

# Zip the contents, not the folder, so the files land directly in the host's /wwwroot.
(cd publish/site && zip -qr ../savings-portal.zip .)
echo "Ready: publish/savings-portal.zip ($(du -h publish/savings-portal.zip | cut -f1))"
