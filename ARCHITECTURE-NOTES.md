# Architecture Notes

## Multi-Environment Support

- API uses layered app settings files: appsettings.json + appsettings.Development.json + appsettings.Testing.json + appsettings.Production.json.
- Frontend uses Angular environment files with production file replacement.
- CORS allowed origins are environment-driven through Frontend.AllowedOrigins.
- Production JWT signing key is intentionally externalized for secret injection.

## API Versioning

- ASP.NET API versioning is enabled with default v1.0.
- API version readers support query string and header:
  - api-version query parameter
  - x-api-version header
- Controllers are explicitly annotated with ApiVersion(1.0).
- Existing v1 route structure remains stable for backward compatibility.

## Horizontal Scaling Readiness

- API authentication is stateless JWT, suitable for scaled-out instances.
- External provider caching remains behind abstraction (swap memory implementation for distributed cache/Redis without service-layer refactor).
- Forwarded headers are enabled for reverse-proxy and load-balancer deployments.
- Response compression is enabled to reduce cross-node and client bandwidth.
- Health probes are exposed:
  - /health/live
  - /health/ready

## Next Scaling Step (Recommended)

- Replace in-memory cache implementation with distributed cache provider.
- Introduce distributed rate limiting storage if strict global throttling is required across instances.
