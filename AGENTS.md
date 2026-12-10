> **Sync Notice:** This file is mirrored in `CLAUDE.md`. When updating this file, also update `CLAUDE.md` to keep instructions consistent across AI assistants.

DO create demo code in `src`
DO keep `AGENTS.md`, `CLAUDE.md`, and `README.md` up to date with the latest implementations.
DO NOT include the content of `AGENTS.md` in the presentation outline.

## Demo project — CookieJar ("Keksdose")

A small distributed app that tracks the fill level of an office cookie jar in real time. UI and labels are in German. Three languages/runtimes to demonstrate Aspire's tech-stack independence.

`src/` contains the Aspire demo app (Aspire 17.0.1, net10.0; the AppHost uses `Microsoft.NET.Sdk` with `Aspire.Hosting.AppHost` + `Aspire.Hosting.Dotnet`, not the obsolete `Aspire.AppHost.Sdk`). `aspire.config.json` in `src/` points the Aspire CLI at the AppHost.

### Talk versions

| Event | Slides | Demo state |
|---|---|---|
| DWX 2026 (30.06.2026) | `docs/aspire-in-der-praxis-dwx-2026-06-30.html` (+ `.pdf`) | git tag `dwx-2026` (Aspire 13.4.6, custom Kamal pipeline step) — DO NOT modify the DWX slides |
| IT-Tage 2026 (Do 10.12.2026, 09:00–09:45, Frankfurt) | `docs/aspire-in-practice-it-tage-2026-12-10.yaml` → `.pdf` (English, ASD-STE100), speaker notes in `docs/aspire-in-practice-it-tage-2026-12-10-notes.md` | current `src/` (Aspire 17.0.1, `Vensas.Aspire.Hosting.Kamal` 0.2.0, `CookieJar.Tests`) |

All decks live in `docs/`, named `<title>-<event>-<date>` like in `../playwright-2026-talk`. `docs/avatar.png` and `docs/dwx-feedback-qr-code.png` belong to the DWX HTML deck (relative links) — keep them beside it.

### IT-Tage deck (`docs/`)

- The conference title slide comes first. Its source is `docs/it-tage-2026-cover.pptx` (the IT-Tage template, with the official German session title ".NET Aspire in der Praxis: Von lokaler Entwicklung bis zum Deployment"). Export it to `docs/it-tage-2026-cover.pdf` (PowerPoint → PDF, then scale to 960×540 pt with Ghostscript); `generate-docs.sh` puts it in front of the generated PDF with `pdfunite`. The slide numbers in the footers and in the speaker notes do not count it.

Made with the vensas-doc-generator (`../vensas-doc-generator`), like `../playwright-2026-talk`, which is the reference for the look. Run `./generate-docs.sh` after each change to the YAML and look at the generated PDF pages.

- Write the slides in ASD-STE100 (Simplified Technical English). One idea per sentence.
- The YAML is the only source; the PDF is generated. The generator rewrites the YAML on each run (it removes comments) — edit it with a YAML parser, not with a text search.
- Put an image in a `columns` block beside the content, with an `alt`. `widths: [6, 4]` for a narrow image, `[4, 6]` for a wide one. Crop screenshots to the part that matters.
- The screenshots in `docs/img/` are real (dashboard and frontend from `aspire run`, test output from the test runs). Make them again after a visual change.
- The two customer-project slides carry the kicker `label: Testing · From a real project` on their first `heading` block, come after the four testing slides of the demo, and end with a `Recommendation` callout. Keep them anonymized.
- No `caption` under code listings. Put the hints in a second `columns` row with the same `widths` below the listings, so the boxes line up. Exception: when the listing has a screenshot beside it (slide 12), stack the screenshot and the hints in the neighbor column — the template stretches the last box of each column, so both columns end at the same height. Use `warning` (orange) for a caveat and `trust` (teal) beside it — both are cards with the same padding; `info` (teal, smaller) for a fact or a `Recommendation` on its own. Give the boxes in one row the same number of text lines.
- When you write the YAML from Ruby, do not reuse an object in two places (e.g. one `widths` array) — `to_yaml` then writes `&1`/`*1` aliases.
- No `Demo` callouts on the slides. Each slide with a demo carries a small "▶ Demo" badge in the top right corner instead: a `text` block with `<div class="slide-badge" …>`, absolutely positioned at `top:52px;right:88px` (on the act label line, flush with the right content edge and the page number), the last block of the slide (the generator gives a `.slide-badge` block no gap). The commands are in `docs/demo-script.md`; it lists the same slides as the badges (6, 7, 12, 13, 16, 17, 18, 20).
- The IT-Tage audience does not know the DWX talk. Do not tell a migration story (no "custom step → package", no "bug fixed since", no line counts of removed code). Aspire.Hosting.Testing and `Vensas.Aspire.Hosting.Kamal` are simply how the demo works.
- Code is 17px (a `<style>` text block on the about-me slide raises the generator default of 15px, so the back row can read it). Code lines must fit: about 48 characters in a half column (`widths: [5, 5]`), 59 in a `6` column, 103 at full width — the code card cuts longer lines. Keep a listing to about 10 lines.
- Each content slide in an act carries the act as `label` on its first `heading` block: `Local development`, `Testing`, `Deployment`, `AI`. The intro slides (demo app, problem, AppHost) carry no label — the `Local development` act starts with the dashboard. The real-project slides use `Testing · From a real project`.
- Theme: `contrast` (vensas-doc-generator ≥ 1.19.0) for weak projectors — white background, vensas navy `#2c3341` text (body text too, fully opaque), vensas orange `#f39125` and teal `#6abea7` for areas, lines and number circles, darker shades (`#b35c00`, `#1f7a64`) for text in those hues, Menlo for code. Do not override the theme colors in the deck; change the generator theme instead.
- Colors carry meaning: orange (`warning`, `accent`) is a caution or a problem, teal (`info`, `trust`, `quality`) is good news, a fact or a recommendation. In a `flow` row, highlight only the step that matters (orange) and keep the others one color.

### Services

| Component | Path | Technology | Role |
|---|---|---|---|
| `CookieJar.AppHost` | `src/CookieJar.AppHost` | Aspire AppHost | Wires all resources; publish targets |
| `CookieJar.Server` | `src/CookieJar.Server` | ASP.NET Core + EF Core | REST + SSE API, PostgreSQL, RabbitMQ consumer |
| `CookieJar.Tests` | `src/CookieJar.Tests` | xUnit v3 + Aspire.Hosting.Testing | App-model tests and E2E tests against the real AppHost |
| `frontend` | `src/frontend` | React + Vite | Live fill-level display; refill button |
| `cookie-sensor` | `src/cookie-sensor` | Python + pika | Simulates cookies being taken |
| `postgres` | — | PostgreSQL + PgAdmin | Persistent state |
| `messaging` | — | RabbitMQ + management plugin | Queue: `cookie-taken` |

### Data model

Single table `CookieJarStates`, always exactly one row (Id=1), seeded at Level=100:

```csharp
record CookieJarState { int Id; int Level; DateTime LastUpdated; }
```

### Server API (`/api/cookiejar/`)

| Method | Path | Description |
|---|---|---|
| `GET` | `/level` | Returns `{ level: int }` |
| `POST` | `/refill` | Resets level to `CookieJarOptions.Capacity`; returns `{ level: int }` |
| `GET` | `/level/stream` | SSE stream — emits current level on connect, then on every state change |
| `GET` | `/health` | Readiness check (all health checks) |
| `GET` | `/alive` | Liveness check (`live`-tagged checks only) |
| `GET` | `/scalar` | Scalar API reference UI |

SSE is powered by in-memory `Channel<int>` subscriptions in `CookieJarService` — no SignalR or external broker involved. Known limitation (kept on purpose for the talk): with 2 replicas, only the replica that consumed a RabbitMQ event notifies its own SSE clients. `LevelStream_OnEveryReplica_ReceivesEveryChange` is an `Explicit` test that demonstrates it. The fix is behind `CookieJar:LevelChanges` (`Local` default, `Postgres`): the level change sends `pg_notify('cookie_level', level)` in its transaction (with a `FOR UPDATE` row lock), and `LevelChangeListener` on each replica `LISTEN`s and passes the level to its own SSE clients. The AppHost forwards `CookieJar__LevelChanges` to the server only if it is set, so `aspire run`, the MCP demo and the deployments keep the bug. `CookieJar__LevelChanges=postgres dotnet run --project src/CookieJar.Tests -- -explicit only` passes.

### Capacity parameter

`CookieJar__Capacity` env var → bound to `CookieJarOptions.Capacity` (default 100). Injected by the AppHost:

```csharp
var capacity = builder.AddParameter("cookie-jar-capacity",
    builder.Configuration["Parameters:cookie-jar-capacity"] ?? "100", publishValueAsDefault: true);
server.WithEnvironment("CookieJar__Capacity", capacity);
```

Do NOT use `AddParameter(name, "100")` — that overload sets a constant value and ignores configuration (the DWX version had this bug; `CapacityParameter_ReadsConfiguration` guards it).

### Cookie sensor

Publishes to queue `cookie-taken` (durable) every 2–10 s, taking 3–10 cookies per event:

```json
{ "Amount": 7 }
```

Reads `ConnectionStrings__messaging` from the environment (Aspire injects this).

### Frontend

- Connects to SSE on load (`/api/cookiejar/level/stream`); refill button POSTs to `/api/cookiejar/refill`
- Run mode: Vite dev server (proxies `/api/` to the server via Aspire service reference)
- Publish mode: Nginx Docker container; `SERVER_URL` env var points nginx proxy to the server

### Service defaults (`Extensions.cs`)

`AddServiceDefaults()` wires: OpenTelemetry (traces + metrics + logs via OTLP if `OTEL_EXPORTER_OTLP_ENDPOINT` is set), default health checks, service discovery, and standard HTTP resilience.

### AppHost highlights

- Server: `AddDotnetProject("server", "../CookieJar.Server")` (path-based, not `AddProject<Projects.…>`, which is obsolete in Aspire 17), `WithReplicas(2)`, `WithHttpHealthCheck("/health")`, `WithExternalHttpEndpoints()`
- PgAdmin and RabbitMQ management plugin included in run mode
- `cookie-sensor` is declared after `server` on purpose: the Kamal publisher makes the first app the primary one that owns the accessories
- Orchestration (DCP, dashboard) comes from the Aspire CLI bundle — Aspire 17 requires it (`ASPIRE013`, cannot be suppressed). Tests and `aspire run` need an installed Aspire CLI that matches the package version

## Tests

```sh
dotnet test src/CookieJar.Tests                                # model + E2E tests (needs Docker/Podman)
dotnet run --project src/CookieJar.Tests -- -explicit only     # known SSE-per-replica bug (fails on purpose)
CookieJar__LevelChanges=postgres dotnet run --project src/CookieJar.Tests -- -explicit only   # with the fix: passes
```

- `AppModelTests` — builds the app model only (no containers): replicas, `WaitFor`, health check, capacity parameter
- `CookieJarAppFixture` — collection fixture that starts the AppHost once: removes PgAdmin, `frontend*` and `cookie-sensor*` resources (incl. the npm/pip installer resources Aspire adds), removes the Postgres data volume, passes parameters as args (`Parameters:rabbitmq-password=e2e-test`, `Parameters:cookie-jar-capacity=42`), discovers per-replica URLs from `ASPNETCORE_URLS`
- `CookieJarTests` — refill uses the capacity parameter; a `cookie-taken` message published to RabbitMQ is visible on both replicas; both replicas log the migration lock (read through `ResourceLoggerService`); resets the level via SQL before each test
- Stopping/starting RabbitMQ via `ResourceCommandService` inside a test hung the run (`WaitForResourceHealthyAsync` fails right after a restart) — avoid restart-based chaos tests here

## Running locally

```sh
dotnet run --project src/CookieJar.AppHost
```

Aspire starts all resources, runs DB migrations automatically, and opens the dashboard.

## Required setup before running

```sh
# Required
dotnet user-secrets set "Parameters:rabbitmq-password" "<password>" --project src/CookieJar.AppHost

# Optional — override capacity (default 100)
dotnet user-secrets set "Parameters:cookie-jar-capacity" "80" --project src/CookieJar.AppHost
```

Python sensor venv at `src/cookie-sensor/.venv` is pre-populated. To recreate:

```sh
cd src/cookie-sensor && python3 -m venv .venv && .venv/bin/pip install -r requirements.txt
```

## EF Core migrations

Migrations live in `CookieJar.Server/Migrations/`. After changing `CookieJarDbContext` or `CookieJarState`:

```sh
dotnet ef migrations add <Name> --project src/CookieJar.Server
```

Do NOT use dynamic values (e.g. `DateTime.UtcNow`) in `HasData` seed calls — use static hardcoded values.

The server migrates at startup with `app.MigrateWithLockAsync()` (`Data/DatabaseMigrationExtensions.cs`): a PostgreSQL session advisory lock (`pg_advisory_lock`) around `MigrateAsync`, so the two replicas never migrate at the same time. Before the lock it creates the database if it does not exist — `aspire run` creates it, a deployment (Compose, Kubernetes, Kamal) does not; a `DuplicateDatabase` error from the other replica is ignored. It logs `Acquired the migration lock` / `Released the migration lock`; `BothReplicas_MigrateUnderTheLock` checks this. Keep the connection open between lock and unlock — the lock belongs to the session.

## Build

```sh
dotnet build src/CookieJar.sln
```

## Publishing / Deployment

Three publish targets wired in `AppHost.cs` via `PUBLISH_TARGET` env var:

| `PUBLISH_TARGET` | Mechanism | Notes |
|---|---|---|
| `docker-compose` | `AddDockerComposeEnvironment` | Stable; health checks patched by `2-fix.sh` |
| `kubernetes` | `AddKubernetesEnvironment` | Stable since Aspire 17, needs Helm 4; volume name dots + probes still patched by `2-fix.sh` |
| `kamal` | `AddKamalEnvironment` ([Vensas.Aspire.Hosting.Kamal](https://github.com/vensas/aspire-hosting-kamal)) | Open-source NuGet package, not an official Aspire provider |

**Kamal** (`Vensas.Aspire.Hosting.Kamal` 0.2.0, requires Aspire ≥ 17.0.0): `AddKamalEnvironment("kamal")` with `WithServers`, `WithRegistry`, `WithProxyHostSuffix` (`<vm-ip>.nip.io`), `SshUser=ubuntu`, `BuilderArch=arm64`, `ImageNamespace=cookiejar`, proxy SSL disabled. Server IP and registry come from the `KAMAL_SERVER` / `KAMAL_REGISTRY` env vars set by `deploy/kamal/2-publish.sh`. `PublishAsKamalService` sets the proxy health check (`/health` for server, `/` for frontend). Output: `config/deploy.yml` (server + postgres/messaging accessories), `config/deploy.frontend.yml`, `config/deploy.cookie-sensor.yml`, `.kamal/secrets` (env references only), `Dockerfile.server`. `src/.dockerignore` keeps `node_modules`, `.venv`, `bin`, `obj` out of the `src` build context. The DWX custom `KamalPipelineStep` lives only at tag `dwx-2026`.

Pre-generated artifacts and numbered shell scripts live in `deploy/` — see `deploy/README.md`.
