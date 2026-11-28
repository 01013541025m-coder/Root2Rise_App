import fs from 'node:fs'
import path from 'node:path'

export default async function globalTeardown() {
  const pidFile = path.resolve(process.cwd(), '../../.test-data/playwright-processes.json')
  if (!fs.existsSync(pidFile)) return
  const pids = JSON.parse(fs.readFileSync(pidFile, 'utf8'))
  for (const pid of pids) {
    if (!pid) continue
    try { process.kill(pid) } catch { /* process already stopped */ }
  }
  fs.rmSync(pidFile, { force: true })
}
