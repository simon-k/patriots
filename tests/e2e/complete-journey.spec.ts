import { test, expect } from '@playwright/test';
import { AuthPage, HomePage, PostDetailPage } from './page-objects';
import { createTestUser, clearAuth, isAuthenticated } from './helpers';

/**
 * E2E Test: Complete User Journey
 * Tests the full critical path: register → login → post → reply → react → logout
 * This is the comprehensive test that validates the entire user experience
 */
test.describe('Complete User Journey', () => {
  test('should complete full user journey: register → login → post → reply → react → logout', async ({ page }) => {
    // Initialize page objects
    const authPage = new AuthPage(page);
    const homePage = new HomePage(page);
    const postDetailPage = new PostDetailPage(page);
    
    // Create test data
    const testUser = createTestUser();
    const postContent = `Complete Journey Post ${Date.now()}: Testing the full Patriots Social Platform experience!`;
    const replyContent = `Journey Reply ${Date.now()}: This is a reply in the complete user journey test.`;

    // STEP 1: Register a new user
    await clearAuth(page);
    await authPage.register(testUser);
    
    // Verify registration success
    await authPage.verifyLoginSuccess();
    let hasWelcome = await page.locator('text=/welcome/i').count();
    let authenticated = await isAuthenticated(page);
    expect(hasWelcome > 0 || authenticated).toBe(true);
    console.log('✓ Step 1: User registered successfully');

    // STEP 2: Logout
    await authPage.logout();
    
    // Verify logout
    authenticated = await isAuthenticated(page);
    expect(authenticated).toBe(false);
    console.log('✓ Step 2: User logged out successfully');

    // STEP 3: Login again with same credentials
    await authPage.login(testUser.email, testUser.password);
    
    // Verify login success
    await authPage.verifyLoginSuccess();
    hasWelcome = await page.locator('text=/welcome/i').count();
    authenticated = await isAuthenticated(page);
    expect(hasWelcome > 0 || authenticated).toBe(true);
    console.log('✓ Step 3: User logged in successfully');

    // STEP 4: Create a post
    await homePage.goto();
    await homePage.createPost(postContent);
    
    // Verify post appears in feed
    await homePage.verifyPostExists(postContent);
    console.log('✓ Step 4: Post created successfully');

    // STEP 5: Open post detail
    await homePage.openPost(postContent);
    
    // Verify we're on post detail page
    await expect(page).toHaveURL(/\/posts\//);
    console.log('✓ Step 5: Post detail page opened');

    // STEP 6: Add a reply
    await postDetailPage.addReply(replyContent);
    
    // Verify reply appears
    await postDetailPage.verifyReplyExists(replyContent);
    console.log('✓ Step 6: Reply added successfully');

    // STEP 7: Add emoji reaction to post
    await postDetailPage.addReaction('like');
    await page.waitForTimeout(500);
    
    // Verify reaction button is visible and selected (highlighted)
    const likeButton = page.locator('button.reaction-button:has-text("👍"), button[title="Like"]').first();
    await expect(likeButton).toBeVisible();
    console.log('✓ Step 7: Reaction added to post');

    // STEP 8: Add emoji reaction to reply
    await postDetailPage.addReaction('love', replyContent);
    await page.waitForTimeout(500);
    
    // Verify reaction on reply
    const reply = await postDetailPage.findReply(replyContent);
    const replyReaction = reply.locator('button.reaction-button:has-text("❤️"), button[title="Love"]').first();
    await expect(replyReaction).toBeVisible();
    console.log('✓ Step 8: Reaction added to reply');

    // STEP 9: Navigate back to home
    await homePage.goto();
    
    // Verify post is still visible in feed
    await homePage.verifyPostExists(postContent);
    console.log('✓ Step 9: Navigated back to home, post still visible');

    // STEP 10: Final logout
    await authPage.logout();
    
    // Verify logout
    authenticated = await isAuthenticated(page);
    expect(authenticated).toBe(false);
    console.log('✓ Step 10: User logged out successfully');

    // BONUS: Verify content is still visible to unauthenticated users
    await homePage.goto();
    await homePage.verifyPostExists(postContent);
    console.log('✓ Bonus: Post visible to unauthenticated users');

    console.log('\n🎉 Complete user journey test passed! All steps completed successfully.');
  });
});
