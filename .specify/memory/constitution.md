<!--
Sync Impact Report
- Version change: 1.0.0 -> 1.1.0
- Modified principles:
	- Template Principle 1 -> I. API-First Contract Design
	- Template Principle 2 -> II. Secure and Explicit Configuration
	- Template Principle 3 -> III. Test-Backed Delivery (NON-NEGOTIABLE)
	- Template Principle 4 -> IV. Observability by Default
	- Template Principle 5 -> V. Keep It Minimal and Evolvable
- Added sections:
	- Technology and Delivery Constraints
	- Development and Review Workflow
- Removed sections:
	- None
- Updated technical directives:
	- ASP.NET Core Web API
	- Swagger/OpenAPI default configuration
	- Entity Framework Core with SQLite
	- Layered architecture / Clean Architecture
	- xUnit for automated tests
- Templates requiring updates:
	- ✅ updated: .specify/templates/plan-template.md
	- ✅ updated: .specify/templates/spec-template.md
	- ✅ updated: .specify/templates/tasks-template.md
	- ⚠ pending: .specify/templates/commands/*.md (directory not found)
- Follow-up TODOs:
	- None
-->

# Spec Project Constitution

## Core Principles

### I. API-First Contract Design
Every externally reachable behavior MUST be defined as an HTTP contract before
implementation starts. Contract changes MUST be reflected in OpenAPI output and
documented in the active feature spec. This prevents accidental interface drift
and keeps consumers aligned with delivered behavior.

### II. Secure and Explicit Configuration
Runtime behavior MUST be controlled through explicit configuration in
environment-specific settings, never through hidden defaults in code. Secrets
MUST NOT be committed to source control. HTTPS redirection, input validation,
and safe error handling MUST remain enabled unless a documented exception is
approved in the implementation plan.

### III. Test-Backed Delivery (NON-NEGOTIABLE)
Every behavior change MUST include automated tests that fail before the change
and pass after implementation. At minimum, modified endpoints require
integration tests, and modified business rules require unit tests. A feature is
not complete while required tests are missing or failing.

### IV. Observability by Default
New or changed request flows MUST emit actionable logs at key decision points
without exposing secrets or personally identifiable data. Production-impacting
failures MUST produce enough context to reproduce and triage issues quickly.
This is required for maintainability and reliable incident response.

### V. Keep It Minimal and Evolvable
Solutions MUST start with the simplest design that satisfies current
requirements and preserves clear extension points. Introducing new layers,
frameworks, or services requires a documented justification in the plan's
Complexity Tracking section, including why a simpler approach was rejected.

## Technology and Delivery Constraints

- The project MUST be implemented as an ASP.NET Core Web API.
- Swagger/OpenAPI MUST be configured by default to document and test endpoints.
- Data access MUST use Entity Framework Core with SQLite.
- The codebase MUST follow a layered architecture (N-Layer / Clean Architecture)
	with strict separation of concerns: domain models and business rules MUST be
	isolated from infrastructure and data access concerns.
- Automated tests MUST use xUnit.
- Primary stack MUST remain ASP.NET Core on .NET (current target: net10.0)
	unless an approved amendment updates this constitution.
- Public endpoints MUST be represented in OpenAPI metadata for discoverability.
- Nullable reference types MUST stay enabled.
- CI or local validation before merge MUST include build and all required tests.

## Development and Review Workflow

- Each feature MUST start from a specification containing user scenarios,
	functional requirements, and measurable success criteria.
- Implementation plans MUST pass the Constitution Check gates before design and
	again before execution.
- Pull requests MUST include a short compliance note covering contract updates,
	security/configuration impact, test evidence, and observability impact.
- Reviewers MUST block merges that violate non-negotiable principles.

## Governance

This constitution supersedes local conventions when conflicts occur.

Amendment procedure:
- Propose changes in a pull request that includes rationale, migration impact,
	and template synchronization updates.
- Obtain approval from at least one code owner or project maintainer.
- Record version bump type using semantic versioning rules below.

Versioning policy:
- MAJOR: Removes or redefines a principle in a backward-incompatible way.
- MINOR: Adds a new principle/section or materially expands governance.
- PATCH: Clarifies wording without changing governance intent.

Compliance review expectations:
- Every plan, task list, and pull request MUST explicitly confirm compliance.
- Non-compliance requires a documented exception with expiration or remediation
	steps.
- Runtime contributor guidance remains in .github/copilot-instructions.md and
	MUST stay consistent with this constitution.

**Version**: 1.1.0 | **Ratified**: 2026-06-03 | **Last Amended**: 2026-06-03
