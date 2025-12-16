import { test, expect } from '@playwright/test'

test('Invoice Approval System - Complete Flow', async ({ page }) => {
  // Navigate to the application
  await page.goto('/')
  await page.screenshot({ path: 'test-results/01-home.png' })

  // Verify the title exists
  await expect(page.getByRole('heading', { name: 'Invoice Approval System' })).toBeVisible()

  // Verify the form exists
  await expect(page.locator('input[type="number"]')).toBeVisible()
  await expect(page.locator('input[type="checkbox"]')).toBeVisible()
  await expect(page.locator('button:has-text("Get Approvers")')).toBeVisible()

  // Fill the form with amount 5000
  await page.locator('input[type="number"]').fill('5000')
  await expect(page.locator('input[type="number"]')).toHaveValue('5000')
  await page.screenshot({ path: 'test-results/02-form-filled.png' })

  // Verify the submit button is enabled
  const submitButton = page.locator('button:has-text("Get Approvers")')
  await expect(submitButton).toBeEnabled()

  // Click the submit button
  await submitButton.click()
  await page.screenshot({ path: 'test-results/03-after-submit.png' })

  // Wait for the response and verify the workflow is displayed
  await expect(page.locator('.approval-workflow')).toBeVisible({ timeout: 5000 })

  // Verify approvers are shown
  const badges = page.locator('.approver-badge')
  const count = await badges.count()
  expect(count).toBeGreaterThan(0)
  await page.screenshot({ path: 'test-results/04-approvers-displayed.png' })

  // Verify the approvers count
  await expect(page.locator('.info p')).toContainText('Required approvers:')

  // Verify the Clear button exists
  const clearButton = page.locator('button:has-text("Clear")')
  await expect(clearButton).toBeVisible()

  // Click Clear
  await clearButton.click()
  await page.screenshot({ path: 'test-results/05-after-clear.png' })

  // Verify the form was cleared
  await expect(page.locator('.info')).toBeHidden()
  await expect(page.locator('input[type="number"]')).toHaveValue('0')
})

test('Invoice Approval System - Validation Errors', async ({ page }) => {
  await page.goto('/')

  const submitButton = page.locator('button:has-text("Get Approvers")')

  // Button should be disabled initially (amount = 0)
  await expect(submitButton).toBeDisabled()

  // Enter negative amount
  await page.locator('input[type="number"]').fill('-100')
  await submitButton.click()

  // Verify validation error is displayed
  const validationError = page.locator('.validation-error')
  await expect(validationError).toBeVisible()
  await expect(validationError).toContainText('Amount must be greater than zero')
})

test('Invoice Approval System - Preferred Vendor', async ({ page }) => {
  await page.goto('/')

  // Check Preferred Vendor
  await page.locator('input[type="checkbox"]').check()
  await expect(page.locator('input[type="checkbox"]')).toBeChecked()

  // Fill amount (500 with preferred vendor = no approvers needed)
  await page.locator('input[type="number"]').fill('500')

  // Submit
  await page.locator('button:has-text("Get Approvers")').click()

  // Wait for response
  await expect(page.locator('.approval-workflow')).toBeVisible({ timeout: 5000 })

  // Verify "No approvers required" message
  await expect(page.locator('.no-approvers')).toContainText('No approvers required')
})
