import { defineConfig } from '@playwright/test'
import path from 'node:path'

const root = path.resolve(process.cwd(), '../..')
const testData = path.join(root, '.test-data', 'root2rise.playwright.db')

export default defineConfig({
  testDir: './e2e',
  globalSetup: './e2e/global-setup.js',
  globalTeardown: './e2e/global-teardown.js',
  fullyParallel: false,
  retries: 0,
  reporter: 'list',
  use: {
    baseURL: 'http://localhost:5173',
    browserName: 'chromium',
    launchOptions: { channel: 'msedge', headless: true },
    trace: 'retain-on-failure',
  },
})
