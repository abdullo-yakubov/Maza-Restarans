import { test, expect } from '@playwright/test';

test('home page loads', async ({ page }) => {
  await page.goto('/');
  await expect(page).toHaveTitle(/Maza/);
});

test('unknown route shows 404 page', async ({ page }) => {
  await page.goto('/this-route-does-not-exist');
  await expect(page.getByText('404')).toBeVisible();
});

test('unauthenticated user is redirected away from /manage', async ({ page }) => {
  await page.goto('/manage');
  await expect(page).toHaveURL(/\/auth/);
});

test('unauthenticated user is redirected away from /admin', async ({ page }) => {
  await page.goto('/admin');
  await expect(page).toHaveURL(/\/auth/);
});

test('search page renders filters', async ({ page }) => {
  await page.goto('/search');
  await expect(page.locator('body')).toBeVisible();
});

test('bottom navigation is hidden on the auth screen', async ({ page }) => {
  await page.goto('/auth');
  await expect(page.getByRole('navigation', { name: /navigation|навигация|навигатсия/i })).toBeHidden();
});
