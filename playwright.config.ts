import { defineConfig, devices } from '@playwright/test';

/**
 * Playwright configuration for Patriots Social Platform E2E tests
 * Tests critical user journeys: register → login → post → reply → react → logout
 */
export default defineConfig({
  testDir: './tests/e2e',
  fullyParallel: false, // Run tests sequentially to avoid conflicts
  forbidOnly: !!process.env.CI,
  retries: process.env.CI ? 2 : 0,
  workers: 1, // Single worker to avoid database conflicts
  reporter: 'html',
  
  use: {
    baseURL: 'http://localhost:5173',
    trace: 'on-first-retry',
    screenshot: 'only-on-failure',
    video: 'retain-on-failure',
  },

  projects: [
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] },
    },
  ],

  // Start dev servers before running tests
  // In CI, servers are started manually in the workflow
  // Locally, Playwright starts them automatically
  webServer: process.env.CI ? [] : [
    {
      command: 'cd backend/src/PatriotsSocial.Api && dotnet run',
      url: 'http://localhost:5002/api/health',
      reuseExistingServer: false,
      timeout: 120000,
      env: {
        ASPNETCORE_ENVIRONMENT: 'Development',
        ConnectionStrings__CosmosDB: process.env.PLAYWRIGHT_COSMOS_CONNECTION_STRING || '',
        Jwt__SecretKey: process.env.Jwt__SecretKey || '',
        Jwt__Issuer: process.env.Jwt__Issuer || '',
        Jwt__Audience: process.env.Jwt__Audience || '',
      },
    },
    {
      command: 'cd frontend && npm run dev',
      url: 'http://localhost:5173',
      reuseExistingServer: false,
      timeout: 120000,
    },
  ],
});
