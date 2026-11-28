import { test, expect } from '@playwright/test'

test('theme toggle switches modes and persists across route changes and refreshes', async ({ page }) => {
  await page.goto('/')
  const root = page.locator('html')

  await expect(root).toHaveAttribute('data-theme', 'light')
  await page.getByRole('button', { name: 'Switch to dark mode' }).first().click()
  await expect(root).toHaveAttribute('data-theme', 'dark')
  await expect.poll(() => page.evaluate(() => localStorage.getItem('r2r-theme'))).toBe('dark')
  const darkBackground = await page.locator('body').evaluate(element => getComputedStyle(element).backgroundColor)
  expect(darkBackground).not.toBe('rgb(248, 249, 245)')
  const darkCardBackground = await page.locator('.landing-feature-card').first().evaluate(element => getComputedStyle(element).backgroundColor)
  expect(darkCardBackground).not.toBe('rgb(255, 255, 255)')

  await page.getByRole('button', { name: 'Log in' }).first().click()
  await expect(page.getByRole('heading', { name: 'Good to see you again.' })).toBeVisible()
  await expect(root).toHaveAttribute('data-theme', 'dark')
  await page.getByRole('button', { name: 'Switch to light mode' }).click()
  await expect(root).toHaveAttribute('data-theme', 'light')
  await expect.poll(() => page.evaluate(() => localStorage.getItem('r2r-theme'))).toBe('light')
  const lightBackground = await page.locator('body').evaluate(element => getComputedStyle(element).backgroundColor)
  expect(lightBackground).toBe('rgb(248, 249, 245)')

  await page.getByRole('button', { name: 'Switch to dark mode' }).click()
  await page.reload()
  await expect(root).toHaveAttribute('data-theme', 'dark')
  await expect(page.getByRole('button', { name: 'Switch to light mode' })).toBeVisible()
})
