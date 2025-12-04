# End-to-End Tests - Patriots Social Platform

This directory contains Playwright E2E tests for the Patriots Social Platform critical user journeys.

## Overview

The E2E tests validate the complete user experience across the entire stack:
- Frontend (Vue 3 + TypeScript)
- Backend (.NET 9 API)
- Database (CosmosDB)

## Test Suites

### 1. Authentication (`auth.spec.ts`)
Tests user registration and login flows:
- ✓ Register new user → logout → login
- ✓ Validation error handling
- ✓ Invalid credentials handling

### 2. Posts (`posts.spec.ts`)
Tests post creation and viewing:
- ✓ Create post with WYSIWYG editor
- ✓ View posts in feed
- ✓ Multiple posts creation
- ✓ Unauthenticated viewing

### 3. Replies (`replies.spec.ts`)
Tests threaded conversations:
- ✓ Add reply to post
- ✓ Multiple replies
- ✓ Chronological ordering (oldest first)
- ✓ Unauthenticated viewing

### 4. Reactions (`reactions.spec.ts`)
Tests emoji reactions (like, love, celebrate, insightful):
- ✓ Add reaction to post
- ✓ Add reaction to reply
- ✓ Toggle reaction on/off
- ✓ Switch between reactions
- ✓ Unauthenticated viewing

### 5. Complete Journey (`complete-journey.spec.ts`)
Tests the full critical path:
- ✓ **Complete flow**: register → login → post → reply → react → logout
- ✓ Multi-user interactions
- ✓ Data persistence across page refreshes

## Running Tests

### Prerequisites

**Environment Setup:**

1. Copy the example environment file:
   ```bash
   cp .env.playwright.example .env.playwright
   ```

2. Edit `.env.playwright` and add your Azure CosmosDB connection string:
   ```bash
   PLAYWRIGHT_COSMOS_CONNECTION_STRING=your_actual_connection_string
   ```

Both backend and frontend servers must be running:

```bash
# Terminal 1 - Backend
cd backend/src/PatriotsSocial.Api
dotnet run

# Terminal 2 - Frontend
cd frontend
npm run dev
```

**Note:** The Playwright configuration will automatically start these servers if they're not already running.

### Run All Tests

```bash
# From repository root
npm run test:e2e
```

### Run with UI (Interactive Mode)

```bash
npm run test:e2e:ui
```

### Run with Headed Browser (See browser)

```bash
npm run test:e2e:headed
```

### View Test Report

```bash
npm run test:e2e:report
```

### Run Specific Test File

```bash
npx playwright test auth.spec.ts
npx playwright test complete-journey.spec.ts
```

## Test Architecture

### Page Objects (`page-objects.ts`)

Page Object Model pattern for maintainable tests:
- `AuthPage` - Login and registration pages
- `HomePage` - Main feed and post creation
- `PostDetailPage` - Post detail, replies, reactions
- `ProfilePage` - User profile management

### Helpers (`helpers.ts`)

Utility functions:
- `createTestUser()` - Generate unique test users
- `generateTestEmail()` - Random email addresses
- `clearAuth()` - Clean authentication state
- `isAuthenticated()` - Check auth status
- `waitForPageLoad()` - Wait for network idle

## Configuration

See `playwright.config.ts` in the repository root.

Key settings:
- **Base URL**: http://localhost:5173 (frontend)
- **API URL**: http://localhost:5002 (backend)
- **Workers**: 1 (sequential to avoid DB conflicts)
- **Screenshots**: Only on failure
- **Videos**: Retained on failure
- **Trace**: On first retry

## CI/CD Integration

The tests automatically:
- Start backend and frontend servers (via webServer config)
- Wait for health checks
- Run all test suites
- Generate HTML report
- Retry failed tests (2 retries in CI)

## Debugging

### Debug a specific test

```bash
npx playwright test --debug auth.spec.ts
```

### View traces

```bash
npx playwright show-trace test-results/.../trace.zip
```

### Screenshots and Videos

Failures automatically capture:
- Screenshot at failure point
- Video of entire test run
- Network trace

Located in: `test-results/`

## Writing New Tests

1. Create new `.spec.ts` file in `tests/e2e/`
2. Import page objects and helpers
3. Use Page Object Model pattern
4. Follow existing test structure
5. Add meaningful test descriptions

Example:

```typescript
import { test, expect } from '@playwright/test';
import { AuthPage, HomePage } from './page-objects';
import { createTestUser, clearAuth } from './helpers';

test.describe('My Feature', () => {
  test.beforeEach(async ({ page }) => {
    await clearAuth(page);
  });

  test('should do something', async ({ page }) => {
    const user = createTestUser();
    const authPage = new AuthPage(page);
    
    await authPage.register(user);
    // ... test steps
  });
});
```

## Best Practices

1. **Isolation**: Each test should be independent
2. **Cleanup**: Use `beforeEach` to clear state
3. **Unique Data**: Use timestamps in test data
4. **Waits**: Use `waitForLoadState` and `waitForTimeout` appropriately
5. **Selectors**: Prefer `data-testid`, role, and text selectors
6. **Assertions**: Use Playwright's `expect` for auto-waiting

## Troubleshooting

### Tests timeout
- Ensure backend and frontend are running
- Check CosmosDB emulator is running
- Increase timeout in config if needed

### Flaky tests
- Add appropriate waits
- Check for race conditions
- Verify data uniqueness

### Connection refused
- Verify backend is on port 5002
- Verify frontend is on port 5173
- Check firewall settings

## Patriots Branding

Tests verify Patriots color scheme (#002244, #C60C30, silver) is applied throughout the application.

## License

Part of Patriots Social Platform project.
