# MyO Order Dispatcher

A run-once .NET console service (SCRUM-5) that scans a SQL Server `Orders` table for
pending rows, maps each to the **MyO order** payload, and POSTs it to
`POST {BaseUrl}/api/integrations/myo/orders`. It is designed to be packaged as a
container and scheduled by a **Kubernetes CronJob on AKS** — the app itself has no
internal scheduler: it scans once, sends, and exits.

## Behavior

1. Acquire an OAuth2 bearer token via the **client-credentials** grant (one token per run).
2. `SELECT * FROM dbo.Orders WHERE Status = 'Pending'`.
3. For each row: map → `POST .../myo/orders` (defaults to `?mode=test` — validate only).
4. On success → `Status = 'Sent'` (+ `SentAt`, `ResponseId`). On error → `Status = 'Failed'`
   (+ `ErrorMessage`). A single bad row does **not** abort the run.
5. Log a summary to stdout.

### Exit codes
| Code | Meaning |
|------|---------|
| `0`  | Run completed (individual rows may be marked `Failed` in the DB). |
| `1`  | Fatal/infra failure — invalid config, DB unreachable, or token fetch failed. The CronJob treats this as a failed run. |

## Configuration

Bound from `appsettings.json`, overridden by environment variables (double-underscore
nesting, 12-factor style). Required keys:

| Key | Env var | Notes |
|-----|---------|-------|
| `ConnectionStrings:OrdersDb` | `ConnectionStrings__OrdersDb` | SQL Server connection string. **Secret.** |
| `MyO:BaseUrl` | `MyO__BaseUrl` | e.g. `https://api.example.com` |
| `MyO:Mode` | `MyO__Mode` | `test` (default, validate-only) or `live` |
| `Auth:TokenEndpoint` | `Auth__TokenEndpoint` | OAuth2 token URL |
| `Auth:ClientId` | `Auth__ClientId` | **Secret.** |
| `Auth:ClientSecret` | `Auth__ClientSecret` | **Secret.** |
| `Auth:Scope` | `Auth__Scope` | optional |
| `Database:BatchSize` | `Database__BatchSize` | optional cap per run (`0` = no limit) |
| `Database:PendingStatus` / `SentStatus` / `FailedStatus` | ... | status values (defaults `Pending`/`Sent`/`Failed`) |

## Run locally

```bash
dotnet run --project src/MyoOrderDispatcher
# with config via env vars:
ConnectionStrings__OrdersDb="Server=...;Database=...;Trusted_Connection=True;TrustServerCertificate=True" \
MyO__BaseUrl="https://api.example.com" MyO__Mode="test" \
Auth__TokenEndpoint="https://login.example.com/oauth2/token" \
Auth__ClientId="..." Auth__ClientSecret="..." \
dotnet run --project src/MyoOrderDispatcher
```

## Build & deploy

```bash
# Build the image from the repo root (Dockerfile expects that context)
docker build -f deploy/Dockerfile -t myo-order-dispatcher:latest .

# Database schema (assumed flat table; tune to your real data)
sqlcmd -S <server> -d <db> -i db/Orders.sql

# Schedule on AKS
kubectl apply -f deploy/cronjob.yaml
```

## Files

- `Program.cs` — host, DI, config binding/validation, exit-code handling.
- `Models/MyoOrderPayload.cs` — mirrors `myo-order-payload.jsonc`.
- `Data/` — `IOrderRepository` + SQL Server implementation (Dapper).
- `Auth/` — client-credentials token provider.
- `Api/` — typed `HttpClient` that POSTs the order.
- `Mapping/OrderMapper.cs` — DB row → payload (date formatting, SSN dash-strip, JSON arrays).
- `Processing/OrderProcessor.cs` — the single-run orchestrator.
- `../../db/Orders.sql` — assumed table DDL.
- `../../deploy/` — `Dockerfile` and `cronjob.yaml`.

## Notes / assumptions

- The `Orders` table is **assumed**: one column per payload attribute, `ID` PK, `Status`
  column, and the child arrays (`ClaimantAliases`, `ClaimantAddresses`, `IncludeProviders`,
  `ExcludeProviders`, `FileRecords`) stored as JSON `nvarchar(max)`. Adjust
  `db/Orders.sql`, `Data/PendingOrder.cs`, and `Mapping/OrderMapper.cs` together if your
  real schema differs.
- Server-side payload validation (the MyO cross-field rules) is the source of truth; keep
  `Mode=test` until you've confirmed mappings end-to-end, then switch to `live`.
