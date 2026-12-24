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
  await page.getByLabel('Filter by line').fill('line:31');
  await expect(page).toHaveURL(/route=line%3A31/);
  await expect(page.getByText('1 of 2 vehicles')).toBeVisible();
  await page.getByRole('button', { name: '1001' }).click();

  const panel = page.getByRole('region', { name: 'Vehicle 1001' });
  await expect(panel.getByText('31 - Fornebu - Grorud')).toBeVisible();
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

test('keeps the filter when the language changes', async ({ page }) => {
  await mockBackend(page);
  await page.goto('/tr?search=2002');

  await page.getByRole('link', { name: 'English' }).click();

  await expect(page).toHaveURL(/\/en\?search=2002$/);
  await openSidebar(page);
  await expect(page.getByLabel('Search vehicles')).toHaveValue('2002');
  await expect(page.getByText('1 of 2 vehicles')).toBeVisible();
});

test('clearing the filter empties the fields and shows every vehicle', async ({ page }) => {
  await mockBackend(page);
  await page.goto('/en?search=2002&route=Line:54');
  await openSidebar(page);

  await page.getByRole('button', { name: 'Clear filter' }).click();

  await expect(page.getByText('2 vehicles', { exact: true })).toBeVisible();
  await expect(page.getByLabel('Search vehicles')).toHaveValue('');
  await expect(page.getByLabel('Filter by line')).toHaveValue('');
  await expect(page).toHaveURL(/\/en$/);
});

test('nothing is wider than the screen', async ({ page }) => {
  await mockBackend(page);
  await page.goto('/tr');
  await expect(page.getByText('Canlı', { exact: true })).toBeVisible();

  const overflow = await page.evaluate(() => document.documentElement.scrollWidth - window.innerWidth);

  expect(overflow).toBeLessThanOrEqual(0);
});
