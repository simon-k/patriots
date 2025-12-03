import { Page } from '@playwright/test';

/**
 * Test utilities for Patriots Social Platform E2E tests
 */

/**
 * Generate a unique test username (3-20 chars, alphanumeric + underscore)
 */
export function generateTestUsername(): string {
  // Generate a short random string to keep username under 20 chars
  const randomPart = Math.random().toString(36).substring(2, 8); // 6 chars
  return `test_${randomPart}`; // Format: test_abc123 (11 chars max)
}

/**
 * Generate a unique test email
 */
export function generateTestEmail(): string {
  const username = generateTestUsername();
  return `${username}@test.patriots.com`;
}

/**
 * Generate a test password
 */
export function generateTestPassword(): string {
  return 'TestPass123!';
}

/**
 * Test user credentials
 */
export interface TestUser {
  username: string;
  email: string;
  password: string;
}

/**
 * Create a new test user with random credentials
 */
export function createTestUser(): TestUser {
  return {
    username: generateTestUsername(),
    email: generateTestEmail(),
    password: generateTestPassword(),
  };
}

/**
 * Wait for navigation and network idle
 */
export async function waitForPageLoad(page: Page): Promise<void> {
  await page.waitForLoadState('networkidle');
}

/**
 * Clear all cookies and local storage
 */
export async function clearAuth(page: Page): Promise<void> {
  await page.context().clearCookies();
  
  // Navigate to base URL first to avoid localStorage security errors
  try {
    await page.goto('/');
    await page.evaluate(() => {
      localStorage.clear();
      sessionStorage.clear();
    });
  } catch (error) {
    // If page not loaded yet, just clear cookies
    console.log('Could not clear localStorage, page not loaded');
  }
}

/**
 * Check if user is authenticated by checking localStorage
 */
export async function isAuthenticated(page: Page): Promise<boolean> {
  try {
    // Wait a bit for auth state to be saved to localStorage
    await page.waitForTimeout(500);
    
    const token = await page.evaluate(() => {
      const authStore = localStorage.getItem('auth');
      if (!authStore) return null;
      try {
        const parsed = JSON.parse(authStore);
        return parsed.token || null;
      } catch {
        return null;
      }
    });
    return !!token;
  } catch (error) {
    // If localStorage not accessible, user is not authenticated
    return false;
  }
}
