# Tasks: AVM Visual Stack Composer

**Input**: Design documents from `/specs/001-avm-stack-composer/`
**Prerequisites**: plan.md (required), spec.md (required), research.md, data-model.md, contracts/

**Tests**: Not explicitly requested; omit dedicated test tasks for now. Add story-specific tests later if needed.

## Format: `[ID] [P?] [Story] Description`
- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: User story label (US1, US2, US3)
- Include exact file paths in descriptions

---

## Phase 1: Setup (Shared Infrastructure)
**Purpose**: Project initialization and basic structure

- [ ] T001 Scaffold ASP.NET Core 8 Minimal API project in backend/src/Program.cs and backend/backend.csproj
- [ ] T002 Scaffold React + Vite + TypeScript app in frontend/ with entry at frontend/src/main.tsx
- [ ] T003 [P] Add lint/format configs (.editorconfig in backend/, eslint+prettier in frontend/.eslintrc.cjs/.prettierrc)

---

## Phase 2: Foundational (Blocking Prerequisites)
**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

- [ ] T004 Create configuration for AVM repo path and Table Storage in backend/src/appsettings.Development.json
- [ ] T005 Create AVM sparse checkout helper script backend/scripts/avm-sync.sh for pulling `avm/res`
- [ ] T006 Define domain models from data-model in backend/src/Models/{CatalogModels.cs,CompositionModels.cs}
- [ ] T007 Implement Table Storage client and table setup in backend/src/Infrastructure/TableStorageClient.cs
- [ ] T008 Wire DI, logging, and global error handling in backend/src/Program.cs
- [ ] T009 [P] Establish frontend base layout/theme shell and router in frontend/src/App.tsx
- [ ] T010 [P] Add frontend API client and state store bootstrap in frontend/src/services/api.ts and frontend/src/state/compositionStore.ts

**Checkpoint**: Foundation ready - user story implementation can now begin in parallel

---

## Phase 3: User Story 1 - Compose and Export Stack (Priority: P1) 🎯 MVP
**Goal**: Users browse AVM catalog, assemble a composition, configure required parameters, and download a deployable stack bundle.
**Independent Test**: A first-time user selects at least two workloads, sets required parameters, and downloads a stack zip containing `main.bicep` and `parameters.json` in one session.

### Implementation for User Story 1
- [ ] T011 [P] [US1] Implement AVM catalog reader over local checkout in backend/src/Services/CatalogService.cs
- [ ] T012 [P] [US1] Expose GET /catalog and GET /catalog/{id} endpoints in backend/src/Api/CatalogEndpoints.cs
- [ ] T013 [US1] Implement stack export builder (main.bicep + parameters.json zip) in backend/src/Services/ExportService.cs
- [ ] T014 [US1] Expose POST /export endpoint returning attachment in backend/src/Api/ExportEndpoints.cs
- [ ] T015 [P] [US1] Build catalog browsing UI with search/filter and add-to-composition in frontend/src/pages/CatalogPage.tsx and frontend/src/components/catalog/
- [ ] T016 [P] [US1] Build composition workspace (list/canvas) with parameter form editing in frontend/src/pages/ComposerPage.tsx and frontend/src/components/composer/
- [ ] T017 [US1] Implement export/download flow calling POST /export and saving zip in frontend/src/pages/ComposerPage.tsx

**Checkpoint**: User Story 1 independently functional and exportable

---

## Phase 4: User Story 2 - Validate Dependencies and Conflicts (Priority: P2)
**Goal**: Users see immediate validation for missing required fields, incompatible regions, and name collisions before export.
**Independent Test**: Validation runs without export; a user can clear all blocking issues in-UI until status is valid.

### Implementation for User Story 2
- [ ] T018 [P] [US2] Extend validation logic (required params, name collisions, region conflicts) in backend/src/Services/ValidationService.cs
- [ ] T019 [US2] Expose POST /validate to return issues with codes/severity in backend/src/Api/ValidationEndpoints.cs
- [ ] T020 [P] [US2] Render validation panel and inline field errors in frontend/src/components/ValidationPanel.tsx and frontend/src/pages/ComposerPage.tsx
- [ ] T021 [US2] Block export on status=Blocked and guide fixes in frontend/src/pages/ComposerPage.tsx

**Checkpoint**: User Stories 1–2 independently functional with validation surfaced

---

## Phase 5: User Story 3 - Review and Share Composition (Priority: P3)
**Goal**: Users can review a readable summary, save a composition, reload/share it, and continue editing/exporting.
**Independent Test**: A saved composition can be reloaded to the same state (modules, dependencies, parameter values) without manual re-entry.

### Implementation for User Story 3
- [ ] T022 [P] [US3] Implement composition persistence with Table Storage in backend/src/Services/CompositionService.cs
- [ ] T023 [US3] Expose POST /compositions, GET /compositions/{id}, DELETE /compositions/{id} in backend/src/Api/CompositionEndpoints.cs
- [ ] T024 [P] [US3] Add save/load/delete flows with shareable ID in frontend/src/pages/ComposerPage.tsx and frontend/src/services/compositions.ts
- [ ] T025 [US3] Add composition summary view for review/share in frontend/src/components/CompositionSummary.tsx

**Checkpoint**: All three user stories independently functional and reloadable

---

## Phase 6: Polish & Cross-Cutting Concerns
**Purpose**: Improvements that affect multiple user stories

- [ ] T026 [P] Add env check script for AVM path and storage prerequisites in backend/scripts/check-env.sh
- [ ] T027 Add logging/metrics helpers for API endpoints in backend/src/Infrastructure/Observability.cs
- [ ] T028 [P] Harden error responses and validation message mapping in backend/src/Api/ProblemDetailsExtensions.cs
- [ ] T029 [P] Update quickstart and README with local AVM fetch steps and config in specs/001-avm-stack-composer/quickstart.md and README.md

---

## Dependencies & Execution Order
- Phase 1 → Phase 2 → US1 (P1) → US2 (P2) → US3 (P3) → Polish
- US1, US2, US3 can proceed in parallel only after Phase 2 completes; priority order recommended (P1 → P2 → P3)
- Within a story: services before endpoints; backend before frontend wiring; export blocked until validation ready (US2) but US1 export can ship with basic checks

## Parallel Execution Examples
- Phase 2: T009 (frontend shell) can run in parallel with T004–T008 backend infra; T010 can run alongside T009.
- US1: T011/T012 (catalog backend) parallel with T015/T016 (frontend UI); T013 blocks T014; T017 depends on T014.
- US2: T018 parallel with T020; T019 blocks T021.
- US3: T022 parallel with T024; T023 blocks save/load wiring; T025 after T024.

## Implementation Strategy
- **MVP first**: Deliver US1 once Phase 2 completes; validate export end-to-end before moving on.
- **Incremental**: Layer US2 validation, then US3 persistence/sharing; stop after any completed story for demo.
- **Agent maintenance**: Keep tasks granular with file paths; prefer non-breaking increments and frequent checkpoints.
