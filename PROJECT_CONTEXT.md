# Root2Rise Project Context

## Final local implementation status

Root2Rise is a responsive localhost web application for home gardening. The React/Vite client builds to static files served by the ASP.NET Core API; the Python Soil ML service is a separate localhost process. SQLite is a local file database managed by EF Core migrations. No hosting/deployment work is included.

## Approved technology decisions

- React, Vite, JavaScript, Bootstrap, custom responsive CSS, and Chart.js.
- ASP.NET Core Web API on .NET 10; EF Core 10 with SQLite; ASP.NET Core Identity cookie authentication and role authorization.
- Open-Meteo for weather (internet required), a lightweight local rule/knowledge Agricultural Assistant (no external AI service), and three reminder layers: database-backed in-app center, browser notifications while open, and Web Push.
- xUnit API tests and Playwright browser coverage.
- Soil-Based Crop Recommendation is the only real ML integration. It now uses the provided 2,200-row dataset, a trained Random Forest pipeline, and a local FastAPI endpoint that returns one crop. Plant Disease Diagnosis remains UI-only with labeled demonstrations and no image upload/analysis.

## Implemented areas

- Account registration, local development email-confirmation/reset flow, sign-in/out, onboarding, profile/language preferences, admin role gate, and account deletion.
- Gardens and plant records; seeded plant catalog/discovery, filters, plant guides and suitability guidance.
- Care tasks, schedules and reminders; in-app notifications, browser notification permission flow, Web Push subscription management, and a background due-reminder sender.
- Plant health/growth/recovery check-ins and history; charts use saved health records only and show empty states when there are no records.
- Disease and pest reference knowledge; UI-only diagnosis demonstration and clearly labeled sample history.
- Knowledge reference seeding is additive and idempotent; it ensures at least two published entries in Care, Plant health, Pest, Seasonal, and Safety while preserving existing/personalized entries.
- Weather lookup using Open-Meteo; local rule-based gardening assistant.
- Harvest entry/history and seasonal report from saved records.
- Admin dashboard and plant catalog, knowledge, and agricultural-calendar management.
- Soil input screen for all seven features; ASP.NET proxies authenticated prediction calls to FastAPI. Connection state disables requests when the service is unavailable.
- Sign Up password helper and inline red Identity errors. The frontend preserves and displays API validation messages, clearing them when the user retries.
- Responsive navigation/layout with an Arabic/RTL language option.
- SQLite migrations and first-run reference seed data.

## Integration and data boundaries

- SQLite defaults to `%LOCALAPPDATA%\Root2Rise\root2rise.db`; set `ROOT2RISE_DB_PATH` to use another location. Migrations run on API startup.
- Local dev confirmation/reset links are exposed through the development inbox; no SMTP or third-party email service is configured.
- Set `ROOT2RISE_ADMIN_EMAIL` and `ROOT2RISE_ADMIN_PASSWORD` before startup to create/promote a local administrator. No default admin password is in source.
- VAPID keys are generated for local use and stored outside the source tree under the app data directory; optional `ROOT2RISE_VAPID_PUBLIC_KEY`, `ROOT2RISE_VAPID_PRIVATE_KEY`, and `ROOT2RISE_VAPID_SUBJECT` override them. Web Push still requires browser permission, an active API process, and internet access.
- Weather requires internet and a usable location; Open-Meteo failure does not block local gardening features.
- Soil dataset is `ML/Reference_Crop_Project/backend/dataset/Crop_recommendation.csv`; it is used as-is and the reference project was not changed. Service/trainer/model/evaluation/tests live in `ML/Root2Rise_Soil_Service/`. API URL defaults to `http://127.0.0.1:8000/` and can be overridden using `ROOT2RISE_SOIL_API_URL`.
- Model inputs are `N`, `P`, `K`, `temperature`, `humidity`, `ph`, and `rainfall`; response is `predicted_crop` (one label). The trained pipeline is `ML/Root2Rise_Soil_Service/artifacts/soil_crop_pipeline.joblib`; metrics and 22x22 confusion matrix are in `artifacts/evaluation.json`.
- No imputer/scaler is required for this numeric Random Forest; feature ordering is preserved in the pipeline artifact bundle. The holdout split is stratified 80/20, CV is five folds within training data, and no dataset duplicates/missing values were found.
- Identity backend password rules remain unchanged: minimum 8, uppercase/lowercase/digit required, non-alphanumeric optional. The requested Sign Up checklist mentions a special character, but the current API does not enforce that item.
- Diagnosis image selection/preview remains in the browser. No photo upload, computer vision, inference, or real diagnosis is performed.

## Run locally

Requirements: Windows PowerShell, .NET 10 SDK, Node.js 26 LTS with npm, and Python 3.13. Run `npm install` once under `src\root2rise-web`; create `ML\Root2Rise_Soil_Service\.venv` and install `requirements.txt` as described in `README.md`; then execute `run-local.ps1`. It builds Vite, copies the build into ignored API `wwwroot`, builds the solution, starts FastAPI on port 8000 and the app/API at `http://localhost:5180`, and opens the browser. Ctrl+C stops both server processes. Ports 5180 and 8000 must be free.

For development with separate processes, run the API on port 5180 and `npm run dev` from `src\root2rise-web` (Vite uses port 5173 and proxies `/api`).

## Verification performed

- `dotnet build Root2Rise.slnx --no-restore`: passed with 0 warnings and 0 errors.
- `dotnet test tests\Root2Rise.Api.Tests\Root2Rise.Api.Tests.csproj`: 8 passed, 0 failed; the knowledge seed test checks all five published categories, preservation, repeat seeding, and visible search terms.
- Python FastAPI unit tests: 3 passed; cover unavailable state, successful one-label output, and invalid-input rejection.
- Frontend production build passed; Vite's JavaScript bundle is about 519 KB before gzip.
- `npm run test:e2e`: 1 Playwright scenario passed, including API uppercase-password error display/retry, onboarding, and a real Soil prediction (`rice` for the test input); diagnosis stays UI-only.
- Direct API integration check passed: Root2Rise reports the model connected and a valid request returns one predicted crop.

## Known limitations and remaining work

- Arabic/RTL is available but translations are partial; most page copy remains English.
- Garden records can be created and viewed in the UI; garden edit/delete endpoints exist, but edit/delete controls are not yet exposed on the garden screens.
- Admin can edit catalog plant profiles, while knowledge/calendar screens currently support adding and deleting entries rather than editing existing entries.
- Harvest history is recorded and reported; a separate harvest edit/delete flow and predicted harvest-window content are not implemented.
- The provided screen designs informed the responsive visual direction and screen components, but exact pixel-by-pixel matching has not been validated against every PDF screen.
- The Agricultural Assistant is a narrow local rules/knowledge guide, not a generative AI service.
- Soil metrics reflect only this source dataset and random holdout; high scores do not establish real-world agronomic validity. Independent validation data is needed before relying on predictions.
- The Soil artifact depends on pinned Python/scikit-learn versions; only load the trusted local project artifact.
- The Sign Up checklist lists special characters, but Identity is configured not to require them. Backend rules were intentionally kept unchanged; the helper and enforced rules differ on this point.
- Disease diagnosis examples/history are demonstration records only. They must not be treated as medical/agricultural diagnoses.
- Web Push was implemented but actual delivery requires browser permission/subscription, internet, and the local API to remain running; if the desktop browser exits, background delivery depends on browser/OS behavior.
- Weather requires internet and a location with coordinates/city lookup available.
- No in-app database backup/restore screen is included; stop the app and copy the SQLite file for a manual backup.
- Admin provisioning requires environment variables. The local Development inbox is not a production email service.
- The current automated browser test covers the primary onboarding/plant path and feature boundaries, not every screen or browser notification delivery scenario.
- Verify the seeded agricultural guidance and seasonal timing for the intended local climate before relying on it.

## Project phases

1. Local application foundation, Identity, SQLite schema/migrations, and API boundaries — complete.
2. Responsive UI and documented feature workflows — implemented with the UI-level gaps listed above still to finish.
3. Soil training/evaluation, FastAPI integration, registration error handling, xUnit, Python API tests, Playwright, and run instructions - complete for local scope. Actual background Web Push delivery remains unverified.
