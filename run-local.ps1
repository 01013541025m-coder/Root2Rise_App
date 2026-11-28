$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$apiProcess = $null
$soilProcess = $null
$logDirectory = Join-Path $env:TEMP ("Root2Rise-local-logs-" + (Get-Date -Format 'yyyyMMdd-HHmmss'))

function Test-LocalPortFree([int]$Port) {
    $connection = [System.Net.Sockets.TcpClient]::new()
    try {
        $attempt = $connection.BeginConnect('localhost', $Port, $null, $null)
        if ($attempt.AsyncWaitHandle.WaitOne(300)) {
            try { $connection.EndConnect($attempt); return $false } catch { return $true }
        }
        return $true
    }
    finally { $connection.Dispose() }
}

try {
    $dotnet = Get-Command dotnet.exe -ErrorAction SilentlyContinue
    if (-not $dotnet) { throw '.NET 10 SDK is required. Install .NET 10, then run this script again.' }

    $node = Get-Command node.exe -ErrorAction SilentlyContinue
    if (-not $node) {
        $temporaryNode = Join-Path $env:LOCALAPPDATA 'Temp\root2rise-node-runtime\node-v26.13.1-win-x64\node.exe'
        if (Test-Path $temporaryNode) { $node = [pscustomobject]@{ Source = $temporaryNode } }
    }
    if (-not $node) { throw 'Node.js 26 LTS is required to build the frontend. Install Node.js, then run this script again.' }

    $npm = Get-Command npm.cmd -ErrorAction SilentlyContinue
    if (-not $npm) {
        $siblingNpm = Join-Path (Split-Path $node.Source) 'npm.cmd'
        if (Test-Path $siblingNpm) { $npm = [pscustomobject]@{ Source = $siblingNpm } }
    }
    if (-not $npm) { throw 'npm was not found next to Node.js. Reinstall Node.js with npm included.' }

    $webDirectory = Join-Path $root 'src\root2rise-web'
    $soilDirectory = Join-Path $root 'ML\Root2Rise_Soil_Service'
    $soilPython = Join-Path $soilDirectory '.venv\Scripts\python.exe'
    if (-not (Test-Path $soilPython)) { throw 'Soil service environment is missing. From the repository root run: python -m venv --system-site-packages ML\Root2Rise_Soil_Service\.venv; then ML\Root2Rise_Soil_Service\.venv\Scripts\python.exe -m pip install -r ML\Root2Rise_Soil_Service\requirements.txt' }
    if (-not (Test-Path (Join-Path $webDirectory 'node_modules\vite\bin\vite.js'))) {
        throw 'Frontend packages are missing. From src\root2rise-web run: npm install'
    }

    if (-not (Test-LocalPortFree 5180)) { throw 'Port 5180 is already in use. Close the other process and retry.' }
    if (-not (Test-LocalPortFree 8000)) { throw 'Port 8000 is already in use. Close the other process and retry.' }

    Write-Host 'Building the Root2Rise frontend…'
    Push-Location $webDirectory
    try { & $npm.Source run build }
    finally { Pop-Location }
    if ($LASTEXITCODE -ne 0) { throw 'The frontend build failed. Review the build output above.' }

    $apiProject = Join-Path $root 'src\Root2Rise.Api'
    $webRoot = Join-Path $apiProject 'wwwroot'
    New-Item -ItemType Directory -Path $webRoot -Force | Out-Null
    Copy-Item -Path (Join-Path $webDirectory 'dist\*') -Destination $webRoot -Recurse -Force

    Write-Host 'Building the Root2Rise API…'
    & $dotnet.Source build (Join-Path $root 'Root2Rise.slnx')
    if ($LASTEXITCODE -ne 0) { throw 'The API build failed. Review the build output above.' }

    New-Item -ItemType Directory -Path $logDirectory -Force | Out-Null
    $apiStdout = Join-Path $logDirectory 'api.stdout.log'
    $apiStderr = Join-Path $logDirectory 'api.stderr.log'
    $soilStdout = Join-Path $logDirectory 'soil.stdout.log'
    $soilStderr = Join-Path $logDirectory 'soil.stderr.log'
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $env:ROOT2RISE_WEB_ORIGIN = 'http://localhost:5180'
    $env:ROOT2RISE_SOIL_API_URL = 'http://127.0.0.1:8000/'
    $soilProcess = Start-Process -FilePath $soilPython -ArgumentList @('-m', 'uvicorn', 'app:app', '--host', '127.0.0.1', '--port', '8000') -WorkingDirectory $soilDirectory -PassThru -WindowStyle Hidden -RedirectStandardOutput $soilStdout -RedirectStandardError $soilStderr
    $soilReady = $false
    for ($attempt = 0; $attempt -lt 60; $attempt++) {
        if ($soilProcess.HasExited) { throw 'The Soil model service stopped during startup. Inspect the temporary Root2Rise-local-logs folder.' }
        try {
            Invoke-RestMethod 'http://127.0.0.1:8000/health' -TimeoutSec 2 | Out-Null
            $soilReady = $true
            break
        }
        catch { Start-Sleep -Seconds 1 }
    }
    if (-not $soilReady) { throw 'The Soil model service did not become ready. Inspect its temporary log.' }
    $apiDll = Join-Path $apiProject 'bin\Debug\net10.0\Root2Rise.Api.dll'
    $apiProcess = Start-Process -FilePath $dotnet.Source -ArgumentList @("`"$apiDll`"", '--urls', 'http://localhost:5180') -WorkingDirectory $apiProject -PassThru -WindowStyle Hidden -RedirectStandardOutput $apiStdout -RedirectStandardError $apiStderr

    $ready = $false
    for ($attempt = 0; $attempt -lt 60; $attempt++) {
        if ($apiProcess.HasExited) { throw 'The API stopped during startup. Inspect the logs in the temporary Root2Rise-local-logs folder.' }
        try {
            Invoke-RestMethod 'http://localhost:5180/api/health' -TimeoutSec 2 | Out-Null
            Invoke-WebRequest 'http://localhost:5180' -TimeoutSec 2 -UseBasicParsing | Out-Null
            $ready = $true
            break
        }
        catch { Start-Sleep -Seconds 1 }
    }
    if (-not $ready) { throw 'Root2Rise did not become ready. Inspect the logs in the temporary Root2Rise-local-logs folder.' }

    Write-Host ''
    Write-Host 'Root2Rise is running at http://localhost:5180'
    Write-Host 'The React site and browser-facing API are served by one .NET process.'
    Write-Host 'The Soil ML service runs separately on http://127.0.0.1:8000.'
    Write-Host 'SQLite data is stored under %LOCALAPPDATA%\Root2Rise.'
    Write-Host 'Press Ctrl+C here to stop Root2Rise.'
    Start-Process 'http://localhost:5180'

    while (-not $apiProcess.HasExited) { Start-Sleep -Seconds 1 }
}
finally {
    if ($apiProcess -and -not $apiProcess.HasExited) { Stop-Process -Id $apiProcess.Id -Force -ErrorAction SilentlyContinue }
    if ($soilProcess -and -not $soilProcess.HasExited) { Stop-Process -Id $soilProcess.Id -Force -ErrorAction SilentlyContinue }
}
