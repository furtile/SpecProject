# Implementation Plan: CRUD de ReleaseCall (CI)

**Branch**: `001-crud-releasecall-ci` | **Date**: 2026-06-03 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-releasecall-crud/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

Implementar um CRUD completo da entidade `ReleaseCall` em ASP.NET Core Web API,
com persistencia em SQLite via Entity Framework Core, documentacao OpenAPI ativa
por padrao e organizacao por camadas (Domain, Application, Infrastructure,
Presentation). A feature cobre criacao com `Id` e `CreateDate` automaticos,
consulta por Guid, listagem geral, atualizacao com `ModifiedDate` automatico e
exclusao por Guid, com validacoes e tratamento consistente para nao encontrado.

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: C# / .NET 10 (`net10.0`)

**Primary Dependencies**: ASP.NET Core Web API, `Microsoft.AspNetCore.OpenApi`,
Entity Framework Core, provider SQLite

**Storage**: SQLite (arquivo local de banco via EF Core)

**Testing**: xUnit (unitarios + integracao de API)

**Target Platform**: API HTTP em servidor ASP.NET Core (ambiente interno)

**Project Type**: web-service

**Performance Goals**: p95 <= 2s para operacoes CRUD no volume esperado

**Constraints**: separacao estrita por camadas; entradas validadas; OpenAPI
publicado no ambiente de desenvolvimento

**Scale/Scope**: 1 entidade (`ReleaseCall`), 5 operacoes CRUD, sem escopo de UI

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- API-First Contract Design: HTTP contract changes are identified and mapped to
  OpenAPI updates.
- Secure and Explicit Configuration: configuration changes, secret handling,
  HTTPS behavior, and error-handling impact are documented.
- Test-Backed Delivery: required unit/integration tests are listed and planned
  to fail before implementation.
- Observability by Default: logging and diagnostics updates are defined for new
  or changed request paths.
- Keep It Minimal and Evolvable: added complexity is justified, with a simpler
  rejected alternative captured in Complexity Tracking.

Status pre-Phase 0: PASS

- API-First Contract Design: endpoints CRUD e esquemas de payload serao
  formalizados no contrato OpenAPI em `contracts/releasecall.openapi.yaml`.
- Secure and Explicit Configuration: strings de conexao e ambiente definidos em
  configuracao; validacao de entrada e respostas de erro padronizadas.
- Test-Backed Delivery: plano inclui testes xUnit de unidade e integracao para
  cadastro, consulta, listagem, atualizacao e exclusao.
- Observability by Default: logs estruturados para create/update/delete e
  falhas de validacao/nao encontrado sem exposicao de dados sensiveis.
- Keep It Minimal and Evolvable: foco em uma unica entidade e endpoints
  diretos; sem introduzir complexidades fora da necessidade atual.

Status post-Phase 1 (design e contratos): PASS

- Contrato OpenAPI definido para todas as operacoes CRUD em
  `contracts/releasecall.openapi.yaml`.
- Modelo de dados e regras automaticas documentados em `data-model.md`.
- Estrategia de testes xUnit e execucao local descritas em `quickstart.md`.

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

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
SpecProject/
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── Domain/
│   └── ReleaseCall.cs
├── Application/
│   ├── DTOs/
│   ├── Interfaces/
│   └── Services/
├── Infrastructure/
│   ├── Data/
│   │   └── AppDbContext.cs
│   └── Repositories/
└── Presentation/
  └── Controllers/
    └── ReleaseCallsController.cs

SpecProject.Tests/
├── Unit/
└── Integration/
```

**Structure Decision**: manter o projeto atual `SpecProject` como API ASP.NET
Core e introduzir organizacao por camadas dentro do mesmo projeto para reduzir
overhead inicial. Criar projeto separado `SpecProject.Tests` para testes xUnit.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| Nenhuma | N/A | N/A |
