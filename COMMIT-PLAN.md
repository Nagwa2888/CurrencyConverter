# Commit Plan

Use this sequence to keep history clean and reviewable.

1. feat(backend): scaffold clean architecture solution and project references
2. feat(backend): implement rates endpoints, provider abstraction, factory, and DTO contracts
3. feat(backend): add resilience with Polly retry and circuit breaker
4. feat(backend): add provider-level caching and cache configuration
5. feat(security): add JWT auth, role policies, and rate limiting
6. feat(observability): add Serilog, correlation-id middleware, request metrics, outbound provider logging
7. test: add unit tests for application services and integration tests with mocked Frankfurter calls
8. feat(frontend): add Angular dashboard with converter, latest rates, and historical rates features
9. feat(architecture): add API versioning, environment configs, scaling readiness, and health endpoints
10. docs: add README, architecture notes, deployment, CI workflow, and commit plan

## Optional Squash Strategy

If you prefer fewer commits, squash into these groups:

1. backend-core (items 1-4)
2. security-observability (items 5-6)
3. testing (item 7)
4. frontend (item 8)
5. architecture-docs-devops (items 9-10)
