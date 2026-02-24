# Implementation Plan: [FEATURE]

**Branch**: `[###-feature-name]` | **Date**: [DATE] | **Spec**: [link]
**Input**: Feature specification from `/specs/[###-feature-name]/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

[Extract from feature spec: primary requirement + technical approach from research]

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: [e.g., Python 3.11, Swift 5.9, Rust 1.75 or NEEDS CLARIFICATION]  
**Primary Dependencies**: [e.g., FastAPI, UIKit, LLVM or NEEDS CLARIFICATION]  
**Storage**: [if applicable, e.g., PostgreSQL, CoreData, files or N/A]  
**Testing**: [e.g., pytest, XCTest, cargo test or NEEDS CLARIFICATION]  
**Target Platform**: [e.g., Linux server, iOS 15+, WASM or NEEDS CLARIFICATION]
**Project Type**: [e.g., library/cli/web-service/mobile-app/compiler/desktop-app or NEEDS CLARIFICATION]  
**Performance Goals**: [domain-specific, e.g., 1000 req/s, 10k lines/sec, 60 fps or NEEDS CLARIFICATION]  
**Constraints**: [domain-specific, e.g., <200ms p95, <100MB memory, offline-capable or NEEDS CLARIFICATION]  
**Scale/Scope**: [domain-specific, e.g., 10k users, 1M LOC, 50 screens or NEEDS CLARIFICATION]

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

[Gates determined based on constitution file]

## Project Structure

### Documentation (this feature)

```text
specs/[###-feature]/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

# Implementation Plan: AVM Visual Stack Composer

**Branch**: `001-avm-stack-composer` | **Date**: 24 February 2026 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/001-avm-stack-composer/spec.md`

**Note**: Generated via `/speckit.plan` workflow.

## Summary

Web experience to visually compose Azure Verified Modules (AVM) into a deployable Azure Deployment Stack. Backend: ASP.NET Core 8 Minimal API that uses a local git checkout (sparse) of the AVM repo to build the catalog, validate compositions, and produce stack artifacts. Frontend: React + Vite + TypeScript with a visual canvas/list builder, validation surfacing, and export/download flow. Persistence: Azure Table Storage for saved compositions. Tests: xUnit backend, Vitest frontend.

## Technical Context

**Language/Version**: C# (.NET 8) for backend; TypeScript for frontend  
**Primary Dependencies**: ASP.NET Core Minimal APIs, Azure.Data.Tables SDK, git CLI (sparse checkout) or LibGit2Sharp for local AVM fetch, React 18 + Vite, TanStack Query, Zustand (state), Zod (validation), Playwright (e2e)  
**Storage**: Azure Table Storage (compositions, cached catalog snapshots)  
**Testing**: xUnit (API/integration), FluentAssertions; Vitest + React Testing Library; Playwright for end-to-end happy path  
**Target Platform**: Azure App Service / containerized Web App for backend; static hosting (Azure Static Web Apps) for frontend  
**Project Type**: Web application (frontend + backend)  
**Performance Goals**: Catalog list fetch p95 < 400ms (served from cache after first pull); composition validate/export p95 < 800ms for stacks <= 10 modules  
**Constraints**: Export must block on validation failures; offline use not required; rely on local git checkout to avoid GitHub API limits; keep checkout limited via sparse paths  
**Scale/Scope**: Early adopter single-team usage; <100 saved compositions; <200 catalog entries loaded at once

## Constitution Check

*GATE (pre-Phase 0)*: Constitution explicitly waived by user; proceed under default simplicity-first assumptions. Gate status: **PASS (WAIVED)**.

Re-check after Phase 1 not required unless a constitution is later introduced.

## Project Structure

### Documentation (this feature)

```text
specs/001-avm-stack-composer/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
└── tasks.md (later via /speckit.tasks)
```

### Source Code (repository root)

```text
backend/
├── src/
│   ├── Api/        # Minimal API endpoints, DTOs, validation
│   ├── Services/   # Catalog fetch/cache, composition validation, export
│   ├── Models/     # Domain models, table entities
│   └── Infrastructure/ # GitHub client, Table Storage client
└── tests/
    ├── Unit/
    └── Integration/

frontend/
├── src/
│   ├── components/
│   ├── pages/
│   ├── state/
│   ├── services/   # API client, mappers
│   └── validation/
└── tests/
    ├── unit/
    └── e2e/
```

**Structure Decision**: Web app split into backend (ASP.NET Minimal API) and frontend (React + Vite). Documentation lives under specs/001-avm-stack-composer.

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| None | n/a | n/a |
