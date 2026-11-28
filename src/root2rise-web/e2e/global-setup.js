import { spawn } from 'node:child_process'
import fs from 'node:fs'
import path from 'node:path'

const root = path.resolve(process.cwd(), '../..')
const webDir = process.cwd()
const dataDir = path.join(root, '.test-data')
const pidFile = path.join(dataDir, 'playwright-processes.json')

export default async function globalSetup() {
  fs.mkdirSync(dataDir, { recursive: true })
  for (const port of [5173, 5180, 8000]) {
    try {
      const response = await fetch(`http://localhost:${port}`)
      if (response.ok) throw new Error(`Port ${port} is already serving a site. Close it before running Playwright.`)
    } catch (error) {
      if (error.message.includes('already serving')) throw error
    }
  }

  const api = spawn('dotnet', [path.join(root, 'src/Root2Rise.Api/bin/Debug/net10.0/Root2Rise.Api.dll'), '--urls', 'http://localhost:5180'], {
    cwd: root,
    windowsHide: true,
    stdio: 'ignore',
    env: { ...process.env, ASPNETCORE_ENVIRONMENT: 'Development', ROOT2RISE_DB_PATH: path.join(dataDir, 'root2rise.playwright.db'), ROOT2RISE_WEB_ORIGIN: 'http://localhost:5173', ROOT2RISE_SOIL_API_URL: 'http://127.0.0.1:8000/' },
  })
  const soilDir = path.join(root, 'ML/Root2Rise_Soil_Service')
  const soil = spawn(path.join(soilDir, '.venv/Scripts/python.exe'), ['-m', 'uvicorn', 'app:app', '--host', '127.0.0.1', '--port', '8000'], {
    cwd: soilDir,
    windowsHide: true,
    stdio: 'ignore',
  })
  const vite = spawn(process.execPath, [path.join(webDir, 'node_modules/vite/bin/vite.js'), '--host', 'localhost'], {
    cwd: webDir,
    windowsHide: true,
    stdio: 'ignore',
  })
  fs.writeFileSync(pidFile, JSON.stringify([api.pid, vite.pid, soil.pid]))

  const startedAt = Date.now()
  while (Date.now() - startedAt < 90000) {
    if (api.exitCode !== null || vite.exitCode !== null || soil.exitCode !== null) {
      api.kill(); vite.kill(); soil.kill()
      throw new Error('A Root2Rise test server stopped during startup. Run dotnet build and npm install, then retry.')
    }
    try {
      const [apiResponse, webResponse, soilResponse] = await Promise.all([fetch('http://localhost:5180/api/health'), fetch('http://localhost:5173'), fetch('http://localhost:8000/health')])
      if (apiResponse.ok && webResponse.ok && soilResponse.ok) return
    } catch { /* wait for the local servers */ }
    await new Promise(resolve => setTimeout(resolve, 500))
  }
  api.kill(); vite.kill(); soil.kill()
  throw new Error('Root2Rise test servers did not become ready within 90 seconds.')
}
