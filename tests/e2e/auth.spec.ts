import { test, expect } from '@playwright/test';
import { AuthPage } from './page-objects';
import { createTestUser, clearAuth, isAuthenticated } from './helpers';

/**
 * E2E Test: User Registration and Login Journey
 * Tests the critical path: register → logout → login
 */
test.describe('User Registration and Login', () => {
  let authPage: AuthPage;

  test.beforeEach(async ({ page }) => {
    authPage = new AuthPage(page);
    await clearAuth(page);
  });

  test('should register a new user, logout, and login again', async ({ page }) => {
    const testUser = createTestUser();

    // Step 1: Register new user
    await authPage.register(testUser);
    
    // Verify registration success - should NOT be on login/register page
    await authPage.verifyLoginSuccess();
    
    // Verify user sees welcome or is authenticated
    const hasWelcome = await page.locator('text=/welcome/i').count();
    const isAuth = await isAuthenticated(page);
    expect(hasWelcome > 0 || isAuth).toBe(true);

    // Step 2: Logout
    await authPage.logout();
    
    // Verify logout success
    const isAuthAfterLogout = await isAuthenticated(page);
    expect(isAuthAfterLogout).toBe(false);

    // Step 3: Login with same credentials
    await authPage.login(testUser.email, testUser.password);
    
    // Verify login success - should see welcome or be authenticated
    await authPage.verifyLoginSuccess();
    const hasWelcomeAfterLogin = await page.locator('text=/welcome/i').count();
    const isAuthAfterLogin = await isAuthenticated(page);
    expect(hasWelcomeAfterLogin > 0 || isAuthAfterLogin).toBe(true);
  });

  test('should show validation errors for invalid registration', async ({ page }) => {
    await authPage.goToRegister();

    // Try to submit with empty form
    await page.getByRole('button', { name: /register/i }).click();
    
    // Should show validation errors (text-red-600 class from AppInput or text-patriots-red from general error)
    const errors = page.locator('.text-red-600, .text-patriots-red');
    await expect(errors.first()).toBeVisible();
  });

  test('should reset login form when submitting wrong credentials', async ({ page }) => {
    await authPage.goToLogin();
    
    // Fill in invalid credentials
    await page.locator('input[type="email"]').fill('nonexistent@test.com');
    await page.locator('input[type="password"]').fill('wrongpassword');
    
    // Submit the form
    await page.getByRole('button', { name: /login/i }).click();
    
    // Wait for the response and form reset
    await page.waitForTimeout(1000);
    
    // Verify form is reset - password field should be empty
    const passwordValue = await page.locator('input[type="password"]').inputValue();
    expect(passwordValue).toBe('');
    
    // Should still be on the login page
    expect(page.url()).toContain('/login');
  });
});
