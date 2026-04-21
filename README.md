# Currency Converter Platform

Production-ready currency conversion platform built with:
- Backend: ASP.NET Core Web API (.NET 10)
- Frontend: Angular (standalone components)
- External rates provider: Frankfurter API

## Project Structure

- CurrencyConverter.Api: API host, auth, security, rate limiting, observability
- CurrencyConverter.Application: business use-cases, DTOs, interfaces
- CurrencyConverter.Domain: core domain models
- CurrencyConverter.Infrastructure: provider integration, resilience, caching, factories
- CurrencyConverter.Application.Tests: unit tests
- CurrencyConverter.Api.IntegrationTests: integration tests with mocked external provider
- CurrencyConverter.Web: Angular frontend
- ARCHITECTURE-NOTES.md: environment/versioning/scaling notes

## Features Implemented

### Backend

- Clean architecture with layered separation and dependency inversion
- Currency provider abstraction:
  - ICurrencyProvider
  - FrankfurterCurrencyProvider
  - CurrencyProviderFactory
- Endpoints:
  - GET /api/v1/rates/latest?base=EUR
  - GET /api/v1/rates/convert?from=USD&to=EGP&amount=100
  - GET /api/v1/rates/history?base=EUR&startDate=2026-04-01&endDate=2026-04-10&page=1&pageSize=5
- Business rule enforced: conversions involving TRY, PLN, THB, MXN return 400
- Caching at provider boundary via abstraction (memory implementation, Redis-ready swap)
- Polly resilience:
  - Retry with exponential backoff
  - Circuit breaker
- Security:
  - JWT authentication
  - Role-based authorization (User, Admin)
  - Rate limiting policies for API and auth endpoints
- Observability:
  - Serilog structured logging
  - Correlation ID propagation
  - API request metrics (method, endpoint, status, response time, client id, client ip)
  - Outgoing Frankfurter request logging
- API versioning enabled (default v1.0)
- Health endpoints:
  - /health/live
  - /health/ready

### Frontend

- Angular dashboard with modular feature components:
  - Currency Converter
  - Latest Rates
  - Historical Rates with pagination
- Reactive forms with validation
- Loading and error states
- HTTP API service layer + auth/correlation interceptor
- Environment-based API base URL configuration
- Responsive UI for desktop and mobile

## Setup

## Prerequisites

- .NET SDK 10.0+
- Node.js 20 LTS recommended (project currently builds on Node 25 as well)
- npm 10+

## 1) Run Backend API

From solution root:

1. cd CurrencyConverter.Api
2. dotnet run --urls "http://localhost:5099"

API base URL:
- http://localhost:5099/api/v1

## 2) Run Frontend

From solution root:

1. cd CurrencyConverter.Web
2. npm install
3. npm start

Frontend URL:
- http://localhost:4200

## 3) Test Credentials

- Admin:
  - username: admin
  - password: Admin@123
- User:
  - username: user
  - password: User@123

## 4) Run Tests

From solution root:

1. dotnet test

Optional coverage:

1. dotnet test --collect:"XPlat Code Coverage"

## Docker Deployment

From solution root:

1. docker compose up --build

Exposed URLs:
- Frontend: http://localhost:4200
- API: http://localhost:5099/api/v1

Container assets:
- CurrencyConverter.Api/Dockerfile
- CurrencyConverter.Web/Dockerfile
- CurrencyConverter.Web/nginx.conf
- docker-compose.yml

Notes:
- Compose injects production JWT and CORS environment values for local container runs.
- Frontend container currently builds with Angular development configuration for local API URL compatibility.

## CI/CD

GitHub Actions workflow:
- .github/workflows/ci.yml

Pipeline jobs:
- backend: restore, build, test (.NET)
- frontend: npm ci, build, test (Angular)
- docker-build: validates API and web image builds

## Working with GitHub Copilot — Collaboration Guide

This section documents how the developer guided GitHub Copilot throughout the build of this platform — what was done manually, how business requirements were communicated, and how to repeat the same process for future features.

---

### How the Developer Guides Copilot

The workflow followed in this project is **conversational and incremental**:

1. **State the goal in plain language** — No need to write formal specs. Short, direct sentences work best.
   - Example: *"add a historical rates panel with pagination"*
   - Example: *"the dropdown color in latest rates tab needs fixing"*

2. **Point at problems visually** — Saying *"this"* while a browser screenshot is visible is enough for Copilot to diagnose the issue from the live page, error logs, and component source.

3. **Confirm or redirect** — After Copilot proposes or implements a change, a short response like *"yes"*, *"not like that"*, or *"make the first one expanded"* steers the next step without repeating context.

4. **Ask for broad sweeps** — Requests like *"make sure we follow all best practices and naming conventions across the whole solution"* trigger a full audit: builds, tests, naming, interface contracts, and file renames — all in one pass.

---

### What Was Done Manually by the Developer

The developer was responsible for:

| Area | What was done manually |
|---|---|
| **Business rules** | Defined which currencies are restricted (TRY, PLN, THB, MXN) and what the conversion rules are |
| **Requirements** | Described all three feature panels (Converter, Latest Rates, Historical Rates) and their expected behavior |
| **UX direction** | Chose the dark dashboard aesthetic, three-tab layout, and card/chip display style |
| **Credentials & secrets** | Set JWT signing keys, demo user credentials, and API URL configuration |
| **Infrastructure choices** | Selected Frankfurter as the external rates API, .NET 10, Angular 18 standalone, Docker deployment |
| **Running the apps** | Started/stopped the backend and frontend dev servers locally |
| **Final review** | Visually verified each screen after Copilot built or changed it |

---

### How Business Requirements Were Communicated

Requirements were given **incrementally during conversation**, not upfront in a document. The pattern was:

```
Developer describes feature in 1–2 sentences
  → Copilot reads relevant files and implements
    → Developer reviews live in browser
      → Developer says what to adjust
        → Copilot refines
```

**Examples from this project:**

| Developer said | What Copilot understood and built |
|---|---|
| *"we need latest rates and historical rates panels"* | Two new standalone Angular components with forms, API calls, loading/error states, and responsive layouts |
| *"this"* (pointing at cramped rates output) | Diagnosed missing SCSS classes, added `.rates-grid` / `.rate-chip` styles with responsive grid layout |
| *"yes"* (after a suggestion to remove console warnings) | Refactored all three components to use `control.enable()` / `control.disable()` instead of template `[disabled]` bindings |
| *"can we make the result sections collapse"* | Added `resultsCollapsed` signals and toggle buttons to Latest Rates and Historical Rates |
| *"make first one is shown and the other is collapsed"* | Updated initialization logic so only the first date section loads expanded |
| *"can we sure we do all the best practices and naming convention"* | Full solution audit: renamed `UnitTest1.cs` files, fixed test stub interface contract, corrected wrong exception type in assertion, ran all 19 tests to confirm pass |
| *"fix the dropdown color in latest rates tab"* | Added `color-scheme: dark`, white text, and explicit `option` background styling to all three component dropdowns |
| *"add the naming convention role to the prompt"* | Created `.github/copilot-instructions.md` with full naming tables for TypeScript, C#, SCSS, and test files |

---

### How to Continue This Pattern for New Features

When adding a new feature to this project, follow the same steps:

1. **Describe what you want** in a sentence or two — include the tab/panel it belongs to and the data it shows.
2. **Mention any business rules** (e.g., which currencies to exclude, validations, pagination limits).
3. **Let Copilot scaffold** — it will read existing components as reference, follow the naming conventions from `.github/copilot-instructions.md`, and implement backend + frontend together.
4. **Review in the browser** — click around, trigger errors, check edge cases.
5. **Give short correction feedback** — Copilot remembers the full context of the conversation.
6. **Ask for a test pass** before finishing — *"run all tests and make sure everything passes"*.

---

### Files That Capture Project Knowledge

| File | Purpose |
|---|---|
| `.github/copilot-instructions.md` | Naming conventions and code rules auto-applied by Copilot to every generation |
| `ARCHITECTURE-NOTES.md` | Environment config, API versioning, horizontal scaling notes |
| `COMMIT-PLAN.md` | Suggested phase-based commit messages for the full build history |

---

## Commit Organization

Suggested phase-based commit messages are documented in:
- COMMIT-PLAN.md

## Environment Configuration

API settings files:
- CurrencyConverter.Api/appsettings.json
- CurrencyConverter.Api/appsettings.Development.json
- CurrencyConverter.Api/appsettings.Testing.json
- CurrencyConverter.Api/appsettings.Production.json

Frontend environments:
- CurrencyConverter.Web/src/environments/environment.ts
- CurrencyConverter.Web/src/environments/environment.development.ts
- CurrencyConverter.Web/src/environments/environment.production.ts

## API Versioning

- Current implemented API routes are under v1 pathing (/api/v1/...)
- Versioning middleware is enabled and supports:
  - Query parameter: api-version
  - Header: x-api-version

## Architecture Overview

- Domain layer remains framework-agnostic.
- Application layer defines contracts and orchestrates business rules.
- Infrastructure layer implements external concerns (provider, resilience, cache).
- API layer handles transport, auth, authorization, throttling, and middleware concerns.
- Frontend consumes API through a single typed service and dedicated feature components.

## AI Usage

AI tools were used in a structured and controlled way throughout the implementation.

From the beginning, I defined a clear prompt describing:
- the required architecture
- the expected backend and frontend responsibilities
- the implementation order by phases
- the quality expectations for security, resilience, logging, and testing

Because the assignment scope was clearly defined, I used AI primarily as a productivity assistant to generate and accelerate implementation in a step-by-step manner, rather than to make unchecked design decisions.

My workflow was:
1. Define the expected structure and implementation approach in the prompt
2. Generate one phase at a time
3. Review the output after each phase
4. Refine, correct, or reorganize the generated code when needed before moving forward

I did not blindly accept generated output. I manually validated:
- project structure and separation of concerns
- service boundaries and abstractions
- naming clarity
- endpoint behavior against the requirements
- validation and error-handling logic
- overall maintainability and extensibility

Since the task requirements were explicit and The scope did not require complex domain modeling or persistence design, which allowed focusing more on architecture, resilience, and integration patterns., AI was effective in accelerating delivery. However, I still guided the implementation flow, verified each phase, and ensured the final structure aligned with the intended architecture and quality expectations.

## Trade-offs

- In-memory cache is used for simplicity and local performance; distributed cache was deferred.
- Demo users are stored in configuration for development speed; production should use managed identity/user store.
- Current frontend UX prioritizes feature completeness and clarity over advanced state orchestration.
- API routes remain path-versioned for compatibility while also enabling middleware-based version readers.

## Future Improvements

- Replace memory cache with Redis/distributed cache implementation.
- Introduce centralized identity provider and secure secret management.
- Add distributed/global rate limiting backend for multi-instance strict throttling.
- Extend integration and UI test coverage (especially API middleware and frontend feature specs).
- Add CI pipeline for lint, test, coverage threshold enforcement, and deployment gates.
- Add refresh tokens and short-lived access token strategy.
