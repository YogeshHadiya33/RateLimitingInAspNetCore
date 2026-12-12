# Rate Limiting in ASP.NET Core

A practical ASP.NET Core Web API sample demonstrating built-in rate limiting algorithms, per-endpoint policies, IP and authenticated-user partitioning, concurrency queueing, and custom HTTP `429 Too Many Requests` responses with `Retry-After` headers.

---

## Policies & Endpoints Overview

| Endpoint | Policy | Algorithm | Limit |
| :--- | :--- | :--- | :--- |
| `GET /api/products` | `product-list` | Fixed Window | 10 requests / 30s |
| `GET /api/products/search?q=...` | `product-search` | Sliding Window | 6 requests / 30s (3 segments) |
| `POST /api/auth/login` | `auth-login` | Token Bucket | 3 burst tokens, +1 token / 20s |
| `GET /api/reports/inventory` | `report-generation` | Concurrency | 2 active + 2 queued |
| `GET /api/products/public-feed` | `per-ip` | Fixed Window (per IP) | 5 requests / 20s per client IP |
| `GET /api/products/personalized` | `per-user-or-ip` | Fixed Window (User / IP) | 10 / 20s (authenticated user) or 3 / 20s (anonymous IP) |
| `GET /api/products/health` | Disabled (`[DisableRateLimiting]`) | None | Unlimited |

---

## Key Features Demonstrated

- **All 4 Built-In Algorithms:** Fixed Window, Sliding Window, Token Bucket, and Concurrency limiters configured in [RateLimitingExtensions.cs](RateLimiting.Api/Extensions/RateLimitingExtensions.cs).
- **Client Partitioning:** Separate quotas per client IP (`RemoteIpAddress`) and per authenticated user (`ClaimTypes.NameIdentifier`) with anonymous IP fallback.
- **Middleware Ordering:** Runs `UseForwardedHeaders()` → `UseAuthentication()` → `UseRateLimiter()` → `UseAuthorization()` in [Program.cs](RateLimiting.Api/Program.cs) so user claims are available before partition keys are evaluated.
- **Custom HTTP `429` Responses:** Overrides the default `503` rejection code with `429`, sets `Retry-After` when `MetadataName.RetryAfter` is available, and returns a structured JSON body.

---

## Project Structure

```text
RateLimitingInAspNetCore/
├── RateLimitingInAspNetCore.slnx
├── README.md
└── RateLimiting.Api/
    ├── Controllers/
    │   ├── AuthController.cs
    │   ├── ProductsController.cs
    │   └── ReportsController.cs
    ├── Extensions/
    │   └── RateLimitingExtensions.cs
    ├── Models/
    │   ├── AuthModels.cs
    │   ├── InventoryReport.cs
    │   └── Product.cs
    ├── Options/
    │   └── JwtOptions.cs
    ├── RateLimiting/
    │   └── RateLimitPolicies.cs
    ├── Services/
    │   ├── JwtTokenService.cs
    │   ├── ProductCatalogService.cs
    │   └── ReportService.cs
    ├── Program.cs
    ├── RateLimiting.Api.http
    └── appsettings.json
```

---

## How to Run

From the repository root:

```bash
dotnet restore
dotnet run --project RateLimiting.Api --launch-profile http
```

Once running on `http://localhost:5135`:
- **Scalar API Reference (Development):** `http://localhost:5135/scalar/v1`
- **OpenAPI JSON:** `http://localhost:5135/openapi/v1.json`
- **HTTP Test File:** Open `RateLimiting.Api/RateLimiting.Api.http` in Visual Studio or VS Code (REST Client) to execute all 8 requests.

---

## Demo Credentials for Authenticated Partition Testing

Send a `POST /api/auth/login` request with either demo user to get a JWT token:

```json
{
  "email": "alice@example.com",
  "password": "Password123!"
}
```

Other demo account: `bob@example.com` / `Password123!`.

Pass the returned token in the `Authorization: Bearer <token>` header when calling `GET /api/products/personalized` to observe the higher user-partitioned limit (`10` requests / 20s) compared to anonymous requests (`3` requests / 20s).
