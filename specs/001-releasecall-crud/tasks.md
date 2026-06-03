# Tasks: CRUD de ReleaseCall (CI)

**Input**: Design documents from `/specs/001-releasecall-crud/`

**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md, data-model.md, contracts/

**Tests**: Test tasks are REQUIRED for every behavior change. Include unit tests for business logic changes and integration/contract tests for endpoint or integration changes.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and basic structure

- [ ] T001 Add EF Core and SQLite packages in SpecProject/SpecProject.csproj
- [ ] T002 [P] Add xUnit test project scaffold in SpecProject.Tests/SpecProject.Tests.csproj
- [ ] T003 [P] Add test references and solution wiring for SpecProject.Tests/SpecProject.Tests.csproj
- [ ] T004 Configure SQLite connection string defaults in SpecProject/appsettings.json
- [ ] T005 [P] Configure development SQLite connection in SpecProject/appsettings.Development.json
- [ ] T006 Register OpenAPI and layered service composition bootstrap in SpecProject/Program.cs

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [ ] T007 Create domain entity and invariants in SpecProject/Domain/ReleaseCall.cs
- [ ] T008 [P] Create application DTOs for create/update/read in SpecProject/Application/DTOs/ReleaseCallDtos.cs
- [ ] T009 [P] Define repository contract in SpecProject/Application/Interfaces/IReleaseCallRepository.cs
- [ ] T010 Implement EF Core DbContext and mapping in SpecProject/Infrastructure/Data/AppDbContext.cs
- [ ] T011 Implement repository with SQLite persistence in SpecProject/Infrastructure/Repositories/ReleaseCallRepository.cs
- [ ] T012 Implement migration-ready design-time context factory in SpecProject/Infrastructure/Data/AppDbContextFactory.cs
- [ ] T013 Wire DI for DbContext/repository/services in SpecProject/Program.cs
- [ ] T014 Implement shared API error contract and not-found handling in SpecProject/Presentation/Errors/ApiError.cs
- [ ] T015 [P] Add request logging middleware configuration in SpecProject/Program.cs

**Checkpoint**: Foundation ready - user story implementation can now begin in parallel

---

## Phase 3: User Story 1 - Cadastrar e listar CIs (Priority: P1) 🎯 MVP

**Goal**: Permitir criar uma CI com `Id`/`CreateDate` automáticos e listar todas as CIs

**Independent Test**: Criar uma CI via POST e confirmar em GET coleção que o registro existe com `Id` e `CreateDate` automáticos

### Tests for User Story 1 (REQUIRED) ⚠️

- [ ] T016 [P] [US1] Add contract test for POST/GET endpoints in SpecProject.Tests/Integration/Contracts/ReleaseCallContractTests.cs
- [ ] T017 [P] [US1] Add integration test for create and list journey in SpecProject.Tests/Integration/ReleaseCallCreateListTests.cs
- [ ] T018 [P] [US1] Add unit test for create rules (`Id`/`CreateDate` auto) in SpecProject.Tests/Unit/ReleaseCallCreateRulesTests.cs

### Implementation for User Story 1

- [ ] T019 [US1] Implement application service for create/list in SpecProject/Application/Services/ReleaseCallService.cs
- [ ] T020 [US1] Implement create/list endpoints in SpecProject/Presentation/Controllers/ReleaseCallsController.cs
- [ ] T021 [US1] Add input validation for `ProviderName`/`LifeQty` in SpecProject/Presentation/Validators/ReleaseCallCreateValidator.cs
- [ ] T022 [US1] Add create/list operational logs in SpecProject/Application/Services/ReleaseCallService.cs

**Checkpoint**: At this point, User Story 1 should be fully functional and testable independently

---

## Phase 4: User Story 2 - Consultar e atualizar CI por ID (Priority: P2)

**Goal**: Permitir consulta por Guid e atualização parcial de `ProviderName`/`LifeQty` com `ModifiedDate` automático

**Independent Test**: Consultar uma CI existente por Guid, atualizar os campos e verificar `ModifiedDate` atualizado

### Tests for User Story 2 (REQUIRED) ⚠️

- [ ] T023 [P] [US2] Add contract test for GET/PUT by id in SpecProject.Tests/Integration/Contracts/ReleaseCallByIdContractTests.cs
- [ ] T024 [P] [US2] Add integration test for get-by-id and update flow in SpecProject.Tests/Integration/ReleaseCallGetUpdateTests.cs
- [ ] T025 [P] [US2] Add unit test for update rules (`ModifiedDate` auto) in SpecProject.Tests/Unit/ReleaseCallUpdateRulesTests.cs

### Implementation for User Story 2

- [ ] T026 [US2] Extend application service with get-by-id/update logic in SpecProject/Application/Services/ReleaseCallService.cs
- [ ] T027 [US2] Implement get-by-id and update endpoints in SpecProject/Presentation/Controllers/ReleaseCallsController.cs
- [ ] T028 [US2] Add update validation (at least one field + value rules) in SpecProject/Presentation/Validators/ReleaseCallUpdateValidator.cs
- [ ] T029 [US2] Add not-found/update logs in SpecProject/Application/Services/ReleaseCallService.cs

**Checkpoint**: At this point, User Stories 1 AND 2 should both work independently

---

## Phase 5: User Story 3 - Excluir CI por ID (Priority: P3)

**Goal**: Permitir exclusão por Guid com retorno consistente para não encontrado

**Independent Test**: Excluir uma CI existente por Guid e confirmar que consulta posterior não encontra o recurso

### Tests for User Story 3 (REQUIRED) ⚠️

- [ ] T030 [P] [US3] Add contract test for DELETE by id in SpecProject.Tests/Integration/Contracts/ReleaseCallDeleteContractTests.cs
- [ ] T031 [P] [US3] Add integration test for delete and post-delete lookup in SpecProject.Tests/Integration/ReleaseCallDeleteTests.cs
- [ ] T032 [P] [US3] Add unit test for delete not-found behavior in SpecProject.Tests/Unit/ReleaseCallDeleteRulesTests.cs

### Implementation for User Story 3

- [ ] T033 [US3] Extend application service with delete-by-id behavior in SpecProject/Application/Services/ReleaseCallService.cs
- [ ] T034 [US3] Implement delete endpoint in SpecProject/Presentation/Controllers/ReleaseCallsController.cs
- [ ] T035 [US3] Add delete/not-found operational logs in SpecProject/Application/Services/ReleaseCallService.cs

**Checkpoint**: All user stories should now be independently functional

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories

- [ ] T036 [P] Align runtime OpenAPI metadata with contract in SpecProject/Program.cs
- [ ] T037 Validate OpenAPI contract examples and error schemas in specs/001-releasecall-crud/contracts/releasecall.openapi.yaml
- [ ] T038 [P] Add quickstart validation notes after test run in specs/001-releasecall-crud/quickstart.md
- [ ] T039 Run full test suite and fix residual failures in SpecProject.Tests/Integration/ReleaseCallCreateListTests.cs
- [ ] T040 Perform final refactor and dead-code cleanup in SpecProject/Program.cs

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories
- **User Stories (Phase 3+)**: All depend on Foundational phase completion
  - User stories can then proceed in parallel (if staffed)
  - Or sequentially in priority order (P1 → P2 → P3)
- **Polish (Final Phase)**: Depends on all desired user stories being complete

### User Story Dependencies

- **User Story 1 (P1)**: Can start after Foundational (Phase 2) - No dependencies on other stories
- **User Story 2 (P2)**: Can start after Foundational (Phase 2) - Depends functionally on US1 data shape but remains independently testable
- **User Story 3 (P3)**: Can start after Foundational (Phase 2) - Depends on existing IDs but remains independently testable

### Within Each User Story

- Tests MUST be written and fail before implementation
- DTOs/validation before endpoint wiring where applicable
- Service logic before endpoint integration
- Story complete before moving to next priority

### Parallel Opportunities

- Setup tasks marked [P] can run in parallel
- Foundational tasks T008/T009 and T015 can run in parallel after T007
- For each user story, contract/integration/unit tests marked [P] can run in parallel
- Different user stories can be implemented in parallel after Phase 2, team capacity permitting

---

## Parallel Example: User Story 1

```bash
# Run US1 tests in parallel workstreams:
Task: "Add contract test for POST/GET endpoints in SpecProject.Tests/Integration/Contracts/ReleaseCallContractTests.cs"
Task: "Add integration test for create and list journey in SpecProject.Tests/Integration/ReleaseCallCreateListTests.cs"
Task: "Add unit test for create rules (Id/CreateDate auto) in SpecProject.Tests/Unit/ReleaseCallCreateRulesTests.cs"

# Build implementation in parallel workstreams:
Task: "Add input validation for ProviderName/LifeQty in SpecProject/Presentation/Validators/ReleaseCallCreateValidator.cs"
Task: "Implement application service for create/list in SpecProject/Application/Services/ReleaseCallService.cs"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational (CRITICAL - blocks all stories)
3. Complete Phase 3: User Story 1
4. **STOP and VALIDATE**: Test User Story 1 independently
5. Deploy/demo if ready

### Incremental Delivery

1. Complete Setup + Foundational → Foundation ready
2. Add User Story 1 → Test independently → Deploy/Demo (MVP)
3. Add User Story 2 → Test independently → Deploy/Demo
4. Add User Story 3 → Test independently → Deploy/Demo
5. Run polish tasks and release candidate validation

### Parallel Team Strategy

With multiple developers:

1. Team completes Setup + Foundational together
2. Once Foundational is done:
   - Developer A: User Story 1
   - Developer B: User Story 2
   - Developer C: User Story 3
3. Integrate, then execute polish tasks

---

## Notes

- [P] tasks = different files, no dependencies on incomplete tasks
- [USx] labels map each story task to its user story for traceability
- Every story includes mandatory unit + integration/contract tests per constitution
- Stop at each checkpoint to validate independent story behavior
