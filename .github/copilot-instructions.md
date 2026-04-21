# GitHub Copilot Instructions — CurrencyConverter Platform

These conventions apply to **every file created or modified** in this solution.

---

## Project Stack

- **Frontend**: Angular 18+ standalone components with signals
- **Backend**: ASP.NET Core 10 · Clean Architecture (Domain / Application / Infrastructure / API)
- **Testing**: xUnit (backend) · Jasmine/Karma (frontend)
- **Styling**: SCSS with BEM-like class naming

---

## Naming Conventions

### TypeScript / Angular

| Artifact | Convention | Example |
|---|---|---|
| File | kebab-case | `currency-converter.component.ts` |
| Component class | PascalCase + `Component` | `CurrencyConverterComponent` |
| Component selector | `app-` prefix + kebab-case | `app-currency-converter` |
| Service class | PascalCase + `Service` | `CurrencyApiService` |
| Interface | PascalCase, **no** `I` prefix | `CurrencyRate`, `ConvertResult` |
| Signal variable | camelCase, no suffix | `loading`, `response`, `currencies` |
| Private method | camelCase | `updateBaseControlState()` |
| Enum | PascalCase | `RequestStatus` |
| Spec file | same name as source + `.spec.ts` | `currency-api.service.spec.ts` |
| SCSS class | kebab-case | `.rate-chip`, `.results-toolbar` |

### C# / .NET

| Artifact | Convention | Example |
|---|---|---|
| Class / Record | PascalCase | `RatesService`, `ConvertRequest` |
| Interface | `I` + PascalCase | `ICurrencyProvider`, `IRatesService` |
| Method | PascalCase | `GetLatestRatesAsync()` |
| Parameter / local | camelCase | `baseCurrency`, `pageSize` |
| Private field | `_` + camelCase | `_cacheService` |
| DTO suffix | `Request` / `Response` | `ConvertRequest`, `LatestRatesResponse` |
| Controller | PascalCase + `Controller` | `RatesController` |
| Test class | PascalCase + `Tests` — **must match filename** | `RatesServiceTests` in `RatesServiceTests.cs` |
| Test method | `MethodName_Scenario_ExpectedResult` | `ConvertAsync_WithInvalidAmount_ThrowsArgumentException` |
| Test project | `{ProjectName}.Tests` or `{ProjectName}.IntegrationTests` | `CurrencyConverter.Application.Tests` |

---

## Code Conventions

### Angular / TypeScript
- Use **standalone components** — never `NgModule`.
- Use **signals** (`signal()`, `computed()`, `effect()`) for all component state — avoid `BehaviorSubject`.
- Move disabled-state management into TypeScript using `control.enable()` / `control.disable()` — never use `[disabled]` binding with reactive forms.
- Use `*ngFor`, `*ngIf`, `(ngSubmit)` etc. in templates — not the new control-flow syntax unless the entire project migrates.
- Never commit code with `console.log` left in.

### SCSS
- All class names: **kebab-case**.
- Never use inline styles in templates.
- Use CSS custom properties or SCSS variables; avoid hardcoded magic color hexes repeated across files.

### C#
- All public API surface must be async and return `Task<T>`.
- Never `throw new Exception()`; use the most specific built-in exception type (e.g., `ArgumentException`, `InvalidOperationException`).
- Dependency injection only — no `new` for services.
- Keep controllers thin: delegate all business logic to the Application layer.
- Test stubs must implement the **full** interface contract; never leave stub methods throwing `NotImplementedException` in committed code.

---

## File & Folder Structure

```
CurrencyConverter/
├── CurrencyConverter.Domain/          # Entities, value objects, domain exceptions
├── CurrencyConverter.Application/     # Interfaces, services, DTOs
├── CurrencyConverter.Infrastructure/  # External providers, caching
├── CurrencyConverter.Api/             # Controllers, middleware, Program.cs
├── CurrencyConverter.Application.Tests/   # Unit tests
├── CurrencyConverter.Api.IntegrationTests/ # Integration tests
└── CurrencyConverter.Web/             # Angular SPA
    └── src/app/
        ├── core/        # Guards, interceptors, services
        └── features/    # One folder per feature (currency-converter/, latest-rates/, historical-rates/)
```

---

## Testing Rules
- Test **class name** must exactly match the **filename** (e.g., `RatesServiceTests` in `RatesServiceTests.cs`).
- Never name test files `UnitTest1.cs` or `Test1.cs`.
- Every test stub that implements an interface must implement **all** interface members.
- Integration tests must run against `WebApplicationFactory` — not a live server.

---

## Git / PR Conventions
- Branch names: `feature/short-description`, `fix/short-description`.
- Commit messages: imperative mood, max 72 chars (e.g., `Fix dropdown color in latest rates tab`).
