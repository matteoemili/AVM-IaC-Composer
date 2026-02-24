# Feature Specification: AVM Visual Stack Composer

**Feature Branch**: `001-avm-stack-composer`  
**Created**: 24 February 2026  
**Status**: Draft  
**Input**: User description: "I want to build a website allowing visual composition of IaC assets procured from the Azure Verified Modules repository. This UI will allow me to select workloads, specify configuration and adding them together visually before being able to download a full Azure Deployment Stack for said selection. The github repo for AVMs is here: https://github.com/Azure/bicep-registry-modules/tree/main/avm/res."

## User Scenarios & Testing *(mandatory)*

<!--
  IMPORTANT: User stories should be PRIORITIZED as user journeys ordered by importance.
  Each user story/journey must be INDEPENDENTLY TESTABLE - meaning if you implement just ONE of them,
  you should still have a viable MVP (Minimum Viable Product) that delivers value.
  
  Assign priorities (P1, P2, P3, etc.) to each story, where P1 is the most critical.
  Think of each story as a standalone slice of functionality that can be:
  - Developed independently
  - Tested independently
  - Deployed independently
  - Demonstrated to users independently
-->

### User Story 1 - Compose and Export Stack (Priority: P1)

Users assemble a stack by browsing Azure Verified Modules, placing selected workloads into a composition canvas/list, configuring required parameters, and downloading the resulting Azure Deployment Stack bundle.

**Why this priority**: This delivers the core value: turning curated AVM modules into a deployable stack without manual authoring.

**Independent Test**: A user who has never written IaC can select at least two AVM workloads, configure mandatory fields, and download a deploy-ready stack in a single session.

**Acceptance Scenarios**:

1. **Given** the catalog is loaded, **When** the user selects two workloads and provides required parameters, **Then** the download action produces a stack file containing both modules and their configured values.
2. **Given** a workload with optional parameters, **When** the user leaves optional fields untouched, **Then** the export still succeeds using defaults while clearly indicating which values were defaulted.

---

### User Story 2 - Validate Dependencies and Conflicts (Priority: P2)

Users see immediate validation for missing required fields, incompatible regions, and name collisions across selected modules before export.

**Why this priority**: Prevents broken stacks and reduces rework by catching issues early.

**Independent Test**: Validation runs without needing export; a user can resolve all flagged issues within the UI until no errors remain.

**Acceptance Scenarios**:

1. **Given** two workloads targeting different enforced regions, **When** the user tries to export, **Then** the UI blocks export and highlights the conflicting region fields with guidance.
2. **Given** modules that require a shared dependency (e.g., virtual network), **When** the user omits that dependency, **Then** the validation reports the missing module and suggested fix.

---

### User Story 3 - Review and Share Composition (Priority: P3)

Users review a readable summary of the composed stack (modules, parameters, dependencies) and save or share it for later reuse.

**Why this priority**: Enables collaboration and iteration without rebuilding the stack from scratch.

**Independent Test**: A user can save the current composition to a file and reload it to the same state with no manual re-entry.

**Acceptance Scenarios**:

1. **Given** a composed stack with configured modules, **When** the user selects save, **Then** a composition file is produced and can be reopened to restore all selections and values.
2. **Given** a saved composition, **When** another user imports it, **Then** the canvas/list displays the same modules, dependencies, and parameter values ready for export.

---

[Add more user stories as needed, each with an assigned priority]

### Edge Cases

- Conflicting location or naming constraints between selected modules (e.g., region-locked module alongside global resource).
- Missing required parameter values on any module at export time.
- Duplicate resource names generated across modules causing collisions in the stack.
- Selecting a module version that is deprecated or no longer available in the catalog.
- User attempts to compose with only dependencies (no primary workload) or only workloads (no required dependencies).

## Requirements *(mandatory)*

<!--
  ACTION REQUIRED: The content in this section represents placeholders.
  Fill them out with the right functional requirements.
-->

### Functional Requirements

- **FR-001**: System MUST provide a searchable, filterable catalog of Azure Verified Modules with names, categories, brief descriptions, and latest available versions.
- **FR-002**: Users MUST be able to add selected workloads from the catalog into a composition workspace and arrange them for clarity.
- **FR-003**: System MUST allow users to configure required parameters for each module (e.g., location, resource names, sizing) with inline validation and sensible defaults for optional values.
- **FR-004**: System MUST enable defining dependencies or relationships between modules (e.g., connecting a workload to a network module) so dependent parameters are satisfied.
- **FR-005**: System MUST generate and allow download of a complete Azure Deployment Stack representing all selected modules, their configurations, and declared dependencies.
- **FR-006**: System MUST block export when critical validation issues exist and present actionable messages for missing parameters, incompatible regions, or naming conflicts.
- **FR-007**: Users MUST be able to review and save a human-readable composition summary and reload it later to continue editing or exporting.

### Key Entities *(include if feature involves data)*

- **Workload Module**: An AVM catalog entry with metadata (name, category, version, description, required/optional parameters, compatibility notes).
- **Module Instance**: A selected workload in a composition with user-provided parameter values and placement context.
- **Parameter**: A configurable input for a module instance with type, default, validation rules, and whether it is required.
- **Dependency Link**: A relationship between module instances indicating ordering or value sourcing (e.g., module A consumes outputs from module B).
- **Composition (Stack)**: The collection of module instances, their parameters, and dependency links, exported as a deployment stack package.

## Success Criteria *(mandatory)*

<!--
  ACTION REQUIRED: Define measurable success criteria.
  These must be technology-agnostic and measurable.
-->

### Measurable Outcomes

- **SC-001**: 90% of first-time users can compose and download a stack with at least two modules in under 5 minutes without guidance.
- **SC-002**: 95% of attempted exports succeed on the first try with no missing required parameters or unresolved conflicts.
- **SC-003**: 90% of users report that validation messages clearly explain how to resolve issues (measured via quick in-app feedback after export attempt).
- **SC-004**: At least 80% of downloaded stacks pass deployment pre-validation without manual edits to module configurations.

## Assumptions

- Azure Verified Modules catalog is reachable and readable without user-provided credentials during composition.
- Exported deployment stack is delivered as a single package that references the selected AVM modules and includes user-supplied parameter values.
- Optional cost estimation and authentication are out of scope for the first release unless needed to access the catalog.
