# Research: AVM Visual Stack Composer

## Catalog ingestion and metadata
- **Decision**: Keep a local sparse git checkout of `Azure/bicep-registry-modules/avm/res` on the backend host; refresh via `git fetch` as needed and read `README`, `main.json`, and `main.bicep` directly from disk for metadata.
- **Rationale**: Avoids reliance on GitHub REST and rate limits; local filesystem access is fast and deterministic. Sparse checkout keeps footprint small while enabling on-demand updates.
- **Alternatives considered**: (a) GitHub REST API with ETags — unnecessary given local checkout availability; (b) Full repo clone — larger footprint without benefit over sparse paths.

## Parameter extraction for validation
- **Decision**: When caching catalog entries, parse local `main.json` (if present) to extract parameter names, types, defaults, allowed values, and required flags; fall back to lightweight regex parse of `main.bicep` if `main.json` absent. Store extracted schema alongside catalog cache.
- **Rationale**: `main.json` is ARM template JSON and easy to parse for parameter metadata; fallback keeps robustness if compiled output is missing in repo snapshot.
- **Alternatives considered**: (a) Execute `bicep build` server-side — adds toolchain dependency and runtime cost; (b) Ask users to supply parameter schemas manually — breaks “catalog-driven” promise.

## Stack export format
- **Decision**: Generate a single `main.bicep` deployment stack that references selected AVM modules via `module` declarations pointing to `br/public:avm/res/<moduleName>:<version>`, plus a `parameters.json` with user-supplied values; bundle both in a zip for download.
- **Rationale**: Keeps output native to AVM usage patterns and ready for `az deployment group|sub create`. Bundling parameters separately eases reuse and sharing.
- **Alternatives considered**: (a) Emit ARM JSON only — less readable; (b) Emit per-module files — increases complexity for users to orchestrate.

## Validation approach
- **Decision**: Server-side validation combines (1) schema checks from cached parameter metadata, (2) naming collision checks across module instances, (3) simple region compatibility rule: if a module is marked region-locked (from metadata or hardcoded list), enforce uniform location across the stack unless module is global.
- **Rationale**: Keeps validation deterministic and fast; protects export quality without needing live Azure calls.
- **Alternatives considered**: (a) Live preflight against Azure subscriptions — needs auth and increases latency; (b) Client-only validation — harder to trust for export blocking.

## Persistence model
- **Decision**: Store compositions in Azure Table Storage with `PartitionKey = userOrTenant` (placeholder until auth added) and `RowKey = compositionId`; store catalog cache in a separate table keyed by module path and ETag.
- **Rationale**: Matches requirement to use Table Storage; keeps retrieval fast and cheap; isolates catalog cache from user compositions.
- **Alternatives considered**: (a) Blob storage — overkill for small JSON payloads; (b) SQL — violates current constraint to use Table Storage.
