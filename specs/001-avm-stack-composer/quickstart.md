# Quickstart: AVM Visual Stack Composer

## Prerequisites
- .NET 8 SDK
- Node.js 20+
- Git CLI available (for AVM sparse checkout)
- Azure Storage connection string (for Table Storage)

## Backend (ASP.NET Minimal API)
```bash
cd backend
export AZURE_STORAGE_CONNECTION_STRING="..."
export AVM_REPO_PATH="../data/avm-res" # path for sparse checkout
export ASPNETCORE_ENVIRONMENT=Development

# initial AVM fetch (sparse checkout of avm/res)
mkdir -p "${AVM_REPO_PATH%/*}"
git clone --filter=blob:none --sparse https://github.com/Azure/bicep-registry-modules.git "$AVM_REPO_PATH"
cd "$AVM_REPO_PATH"
git sparse-checkout set avm/res
cd -

dotnet restore
dotnet run
```
Backend listens on `http://localhost:5000` by default.

## Frontend (React + Vite)
```bash
cd frontend
npm install
npm run dev
```
Frontend listens on `http://localhost:5173` by default and proxies API calls to the backend.

## End-to-end
- Open the frontend URL, browse catalog, add workloads, configure parameters.
- Export to download a zip containing `main.bicep` and `parameters.json`.
- Save/load compositions via Table Storage-backed endpoints.
