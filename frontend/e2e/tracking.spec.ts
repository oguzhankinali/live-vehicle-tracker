import { expect, test, type Page } from '@playwright/test';
import { createVehicle, mockBackend } from './mockBackend';

const isMobile = (page: Page) => (page.viewportSize()?.width ?? 0) < 1024;

async function openSidebar(page: Page) {
  if (isMobile(page)) {
    await page.getByRole('button', { name: 'Panels' }).click();
  }
}

test('finds a vehicle and follows its delay, history and live position', async ({ page }) => {
  const backend = await mockBackend(page);
  await page.goto('/en');
  await expect(page.getByText('Live', { exact: true })).toBeVisible();

  await openSidebar(page);
  await expect(page.getByText('2 vehicles')).toBeVisible();
  await page.getByLabel('Search').fill('grorud');
  await expect(page).toHaveURL(/search=grorud/);
  await expect(page.getByText('1 of 2 vehicles', { exact: true })).toBeVisible();
  await expect(page.getByText('Line 31 · Ruter · 1 vehicle')).toBeVisible();
  await page.getByRole('button', { name: 'Vehicle 1001' }).click();

  const panel = page.getByRole('region', { name: 'Line 31 · Ruter · Vehicle 1001' });
  await expect(panel.getByRole('heading', { name: 'Fornebu - Grorud' })).toBeVisible();
  await expect(panel.getByText('Jernbanetorget')).toBeVisible();
  await expect(panel.getByText('36 km/h')).toBeVisible();
  await expect(panel.getByText('3 min late')).toBeVisible();
  await expect(panel.getByText('Linje 31 er forsinket')).toBeVisible();

  backend.sendHubEvent('ReceiveUpdates', [
    createVehicle('1001', 'RUT:Line:31', { speed: 20, timestamp: new Date(Date.now() + 1000).toISOString() }),
  ]);
  await expect(panel.getByText('72 km/h')).toBeVisible();

  await panel.getByRole('button', { name: 'Position history' }).click();
  await expect(panel.getByRole('row')).toHaveCount(3);
});

test('shows every vehicle of a line', async ({ page }) => {
  await mockBackend(page);
  await page.goto('/en');
  await openSidebar(page);
  await page.getByRole('button', { name: 'Vehicle 2002' }).click();

  await page.getByRole('button', { name: 'Show all vehicles on this line' }).click();

  await expect(page).toHaveURL(/\?route=RUT%3ALine%3A54$/);
  await expect(page.getByRole('button', { name: 'Show all vehicles on this line' })).toBeHidden();
  // Where the sidebar is closed, the map itself says that vehicles are hidden.
  await expect(page.getByText('Filter is on: 1 of 2 vehicles')).toBeVisible({ visible: isMobile(page) });
  await openSidebar(page);
  await expect(page.getByText('1 of 2 vehicles', { exact: true })).toBeVisible();
  await page.getByRole('button', { name: 'Remove line filter' }).click();
  await expect(page.getByText('2 vehicles', { exact: true })).toBeVisible();
});

test('keeps the filter when the language changes', async ({ page }) => {
  await mockBackend(page);
  await page.goto('/tr?search=2002');

  await page.getByRole('link', { name: 'English' }).click();

  await expect(page).toHaveURL(/\/en\?search=2002$/);
  await openSidebar(page);
  await expect(page.getByLabel('Search')).toHaveValue('2002');
  await expect(page.getByText('1 of 2 vehicles', { exact: true })).toBeVisible();
});

test('clearing the filter empties the fields and shows every vehicle', async ({ page }) => {
  await mockBackend(page);
  await page.goto('/en?search=2002&route=54&mode=bus');
  await openSidebar(page);

  await page.getByRole('button', { name: 'Clear filter' }).click();

  await expect(page.getByText('2 vehicles', { exact: true })).toBeVisible();
  await expect(page.getByLabel('Search')).toHaveValue('');
  await expect(page.getByLabel('Vehicle type')).toHaveValue('any');
  await expect(page).toHaveURL(/\/en$/);
});

test('an unknown address leads back to the map', async ({ page }) => {
  await mockBackend(page);
  const response = await page.goto('/en/unknown');

  expect(response?.status()).toBe(404);
  await page.getByRole('link', { name: 'Back to the map' }).click();
  await expect(page).toHaveURL(/\/en$/);
});

test('nothing is wider than the screen', async ({ page }) => {
  await mockBackend(page);
  await page.goto('/tr');
  await expect(page.getByText('Canlı', { exact: true })).toBeVisible();

  const overflow = await page.evaluate(() => document.documentElement.scrollWidth - window.innerWidth);

  expect(overflow).toBeLessThanOrEqual(0);
});

test('remembers the dark mode after a reload and in the other language', async ({ page }) => {
  await mockBackend(page);
  await page.goto('/en');
  const root = page.locator('html');
  await expect(root).toHaveAttribute('data-theme', 'light');

  await page.getByRole('button', { name: 'Switch to dark mode' }).click();
  await expect(root).toHaveAttribute('data-theme', 'dark');

  await page.reload();
  await expect(root).toHaveAttribute('data-theme', 'dark');

  await page.getByRole('link', { name: 'Türkçe' }).click();
  await expect(page).toHaveURL(/\/tr$/);
  await expect(page.getByRole('button', { name: 'Aydınlık moda geç' })).toBeVisible();
  await expect(root).toHaveAttribute('data-theme', 'dark');
});
