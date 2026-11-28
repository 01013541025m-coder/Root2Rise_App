# Root2Rise

Root2Rise is a localhost-only responsive gardening web application. The React/Vite frontend is built to static files and served by the ASP.NET Core API. The Soil ML model runs as a separate local FastAPI process, called through the .NET API. SQLite stores account, garden, plant, care, health, diagnosis-demo, notification, harvest, and admin content.

## Start locally

Requirements: Windows PowerShell, the .NET 10 SDK, Node.js 26 LTS with npm, and Python 3.13. The app has no paid service or account requirement. Weather needs internet access; the app and stored gardening records run locally.

1. In a PowerShell window, go to the project folder.
2. If this is the first run, install frontend packages once:

   ```powershell
   cd src\root2rise-web
   npm install
   cd ..\..
   ```

3. If this is the first run or the Python environment has not been created, install the Soil service packages:

   ```powershell
   python -m venv ML\Root2Rise_Soil_Service\.venv
   ML\Root2Rise_Soil_Service\.venv\Scripts\python.exe -m pip install -r ML\Root2Rise_Soil_Service\requirements.txt
   ```

4. Start Root2Rise:

   ```powershell
   .\run-local.ps1
   ```

The script builds the React frontend, copies its static output into the API's ignored `wwwroot` folder, builds the API, starts the Python FastAPI model service on `127.0.0.1:8000`, starts the ASP.NET application at `http://localhost:5180`, and opens the browser. The page and browser-facing API use the .NET process; .NET proxies Soil requests to FastAPI. Press **Ctrl+C** in that PowerShell window to stop both services. Ports 5180 and 8000 must be available.

On the current development laptop, the Node.js runtime used during implementation is in `%LOCALAPPDATA%\Temp\root2rise-node-runtime`. If that temporary runtime has been cleared, install Node.js 26 LTS and npm. Teammates need the .NET 10 SDK, Node.js 26 LTS, Python 3.13 and the Python requirements above; no SQLite server is needed.

## Local data and credentials

- SQLite database: `%LOCALAPPDATA%\Root2Rise\root2rise.db` by default. Set `ROOT2RISE_DB_PATH` before starting the app to choose another database file.
- EF Core migrations create/update the schema; the API seeds the catalog, general knowledge, and seasonal calendar on first launch.
- Web Push VAPID keys are generated once and stored in `%LOCALAPPDATA%\Root2Rise\settings.local.json`, outside the source tree. The file is ignored if the data path is moved into the project. Environment variables `ROOT2RISE_VAPID_PUBLIC_KEY`, `ROOT2RISE_VAPID_PRIVATE_KEY`, and `ROOT2RISE_VAPID_SUBJECT` override the local values when both keys are supplied. Use a valid contact URI as the subject when configuring your own keys.
- No admin account or password is hardcoded. To create/promote a local admin, set `ROOT2RISE_ADMIN_EMAIL` and `ROOT2RISE_ADMIN_PASSWORD` in the same PowerShell session before running `run-local.ps1`. Use a strong password. The startup seeder creates the account or adds the Admin role to that email.
- Registration confirmation and password reset use a local Development inbox/link flow. No SMTP provider or email service is configured.

## Tests

```powershell
dotnet test tests\Root2Rise.Api.Tests\Root2Rise.Api.Tests.csproj
ML\Root2Rise_Soil_Service\.venv\Scripts\python.exe -m unittest discover -s ML\Root2Rise_Soil_Service -p test_app.py -v
```

The xUnit tests cover API behavior. The Python tests cover Soil API readiness, single-crop output, and input validation. The Playwright end-to-end test uses the installed Microsoft Edge browser and does not download a browser bundle:

```powershell
cd src\root2rise-web
npm run test:e2e
```

The end-to-end test starts separate .NET, FastAPI, and Vite processes on ports 5180, 8000, and 5173, and writes its isolated SQLite test database under ignored `.test-data`. Close any process using those ports first.

## Feature boundaries

- Plant Disease Diagnosis is a UI demonstration only. Photo selection/preview stays in the browser; no images are uploaded, evaluated, or analyzed. Preset examples and saved history are labeled as demonstrations and are not real diagnoses.
- Soil-Based Crop Recommendation is the only real ML feature. It uses the existing 2,200-row dataset under `ML/Reference_Crop_Project/` without changing that reference project. The trained 22-class Random Forest predicts one crop from N, P, K, temperature, humidity, pH, and rainfall. The UI/API report unavailable and return no results when the FastAPI/model service is not running.
- The Agricultural Assistant is a small local rule/knowledge guide that uses saved plant records; it is not an external AI model or AI API.
- Weather uses Open-Meteo and needs internet. Location is optional and can be a city or latitude/longitude.
- Reminder layers are: SQLite in-app notification center; browser notifications while open and permission is granted; Web Push when the tab is closed. Web Push delivery requires internet, browser permission/subscription, and the local API process to be running. If the whole desktop browser exits, background delivery depends on that browser's background/push behavior. In-app notifications remain stored if push is unavailable.
- This implementation is local only. No hosting or deployment setup is included.

## Current scope notes

The application includes account/profile/onboarding, gardens, catalog/discovery/suitability, plant profiles, care tasks, health/growth/recovery check-ins, weather, disease/pest reference, diagnosis-demo/history, Soil recommendation service, assistant, harvest/reports, notifications, and role-protected admin catalog/knowledge/calendar screens. Charts are derived from recorded health check-ins. General catalog/seasonal advice should be reviewed for the local climate before relying on it.

Known UI gaps: garden edit/delete controls are not exposed yet; admin knowledge/calendar entries can be added/deleted but not edited from their screens; harvest entries have no separate edit/delete flow, and no predicted harvest-window content is populated. Arabic translation is partial. These gaps are tracked in `PROJECT_CONTEXT.md` and do not imply those features are out of project scope.

The database file is outside the project by default. To make a manual backup, stop the local app and copy `root2rise.db` to a safe location; copy `settings.local.json` too if you want to preserve the Web Push identity. This local starter does not yet expose an in-app backup/restore screen.
