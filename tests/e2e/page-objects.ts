import { Page, Locator, expect } from '@playwright/test';
import { TestUser, waitForPageLoad } from './helpers';

/**
 * Page Object Model for Authentication pages (Login, Register)
 */
export class AuthPage {
  readonly page: Page;
  readonly loginLink: Locator;
  readonly registerLink: Locator;

  constructor(page: Page) {
    this.page = page;
    this.loginLink = page.getByRole('link', { name: /login/i });
    this.registerLink = page.getByRole('link', { name: /register/i });
  }

  /**
   * Navigate to login page
   */
  async goToLogin(): Promise<void> {
    await this.page.goto('/login');
    await waitForPageLoad(this.page);
  }

  /**
   * Navigate to register page
   */
  async goToRegister(): Promise<void> {
    await this.page.goto('/register');
    await waitForPageLoad(this.page);
  }

  /**
   * Register a new user
   */
  async register(user: TestUser): Promise<void> {
    await this.goToRegister();
    
    // Fill form fields by finding inputs near their labels
    await this.page.locator('input[type="text"]').first().fill(user.username);
    await this.page.locator('input[type="email"]').fill(user.email);
    await this.page.locator('input[type="password"]').fill(user.password);
    
    // Click register button
    await this.page.getByRole('button', { name: /register/i }).click();
    
    // Wait for navigation away from register page (longer timeout for CI)
    await this.page.waitForURL(url => !url.pathname.includes('/register'), { timeout: 30000 });
    
    await waitForPageLoad(this.page);
  }

  /**
   * Login with credentials
   */
  async login(email: string, password: string): Promise<void> {
    await this.goToLogin();
    
    await this.page.locator('input[type="email"]').fill(email);
    await this.page.locator('input[type="password"]').fill(password);
    
    // Click login button
    await this.page.getByRole('button', { name: /login/i }).click();
    
    // Wait for navigation away from login page (longer timeout for CI)
    await this.page.waitForURL(url => !url.pathname.includes('/login'), { timeout: 30000 });
    
    await waitForPageLoad(this.page);
  }

  /**
   * Logout
   */
  async logout(): Promise<void> {
    // Look for logout button or link in navigation
    const logoutButton = this.page.locator('button:has-text("Logout"), a:has-text("Logout"), button:has-text("Sign out"), a:has-text("Sign out")').first();
    await logoutButton.click();
    await waitForPageLoad(this.page);
  }

  /**
   * Verify user is on home page after login
   */
  async verifyLoginSuccess(): Promise<void> {
    // After successful login/register, should NOT be on login or register page
    const currentUrl = this.page.url();
    expect(currentUrl).not.toContain('/login');
    expect(currentUrl).not.toContain('/register');
  }
}

/**
 * Page Object Model for Home/Feed page
 */
export class HomePage {
  readonly page: Page;
  readonly postCreateButton: Locator;
  readonly postList: Locator;

  constructor(page: Page) {
    this.page = page;
    this.postCreateButton = page.getByRole('button', { name: /create post|new post/i });
    this.postList = page.locator('[data-testid="post-list"], .post-list');
  }

  /**
   * Navigate to home page
   */
  async goto(): Promise<void> {
    await this.page.goto('/');
    await waitForPageLoad(this.page);
  }

  /**
   * Create a new post with content
   */
  async createPost(content: string, title?: string): Promise<void> {
    // Use provided title or generate from content
    const postTitle = title || content.substring(0, 50);
    
    // Fill in the title field
    const titleInput = this.page.locator('input#post-title, input[placeholder*="title" i]');
    await titleInput.fill(postTitle);
    
    // Fill in the editor content
    const editor = this.page.locator('.ql-editor, [contenteditable="true"]').first();
    await editor.click();
    await editor.fill(content);
    
    // Submit the post
    await this.page.getByRole('button', { name: /post|publish|submit/i }).click();
    await this.page.waitForTimeout(1000); // Wait for post to appear
  }

  /**
   * Find a post by content
   */
  async findPost(content: string): Promise<Locator> {
    return this.page.locator('.post-item, [data-testid="post-item"]').filter({ hasText: content });
  }

  /**
   * Verify post exists
   */
  async verifyPostExists(content: string): Promise<void> {
    const post = await this.findPost(content);
    await expect(post).toBeVisible();
  }

  /**
   * Click on a post to view details
   */
  async openPost(content: string): Promise<void> {
    const post = await this.findPost(content);
    await post.click();
    await waitForPageLoad(this.page);
  }
}

/**
 * Page Object Model for Post Detail page
 */
export class PostDetailPage {
  readonly page: Page;
  readonly replyButton: Locator;
  readonly replyEditor: Locator;
  readonly replyList: Locator;

  constructor(page: Page) {
    this.page = page;
    this.replyButton = page.getByRole('button', { name: /reply/i });
    this.replyEditor = page.locator('.ql-editor, [contenteditable="true"]').first();
    this.replyList = page.locator('[data-testid="reply-list"], .reply-list');
  }

  /**
   * Add a reply to the post
   */
  async addReply(content: string): Promise<void> {
    await this.replyEditor.click();
    await this.replyEditor.fill(content);
    
    await this.page.getByRole('button', { name: /reply|submit/i }).click();
    await this.page.waitForTimeout(1000); // Wait for reply to appear
  }

  /**
   * Find a reply by content
   */
  async findReply(content: string): Promise<Locator> {
    return this.page.locator('.reply-item, [data-testid="reply-item"]').filter({ hasText: content });
  }

  /**
   * Verify reply exists
   */
  async verifyReplyExists(content: string): Promise<void> {
    const reply = await this.findReply(content);
    await expect(reply.first()).toBeVisible();
  }

  /**
   * Add reaction to post or reply
   */
  async addReaction(type: 'like' | 'love' | 'celebrate' | 'insightful', target?: string): Promise<void> {
    let container = this.page;
    
    if (target) {
      // Find specific post or reply
      container = await this.findReply(target);
    }
    
    // Map reaction types to emojis and labels
    const reactionMap = {
      'like': { emoji: '👍', label: 'Like' },
      'love': { emoji: '❤️', label: 'Love' },
      'celebrate': { emoji: '🎉', label: 'Celebrate' },
      'insightful': { emoji: '💡', label: 'Insightful' }
    };
    
    const reaction = reactionMap[type];
    
    // Click the reaction button by emoji or title
    const reactionButton = container.locator(`button.reaction-button:has-text("${reaction.emoji}"), button[title="${reaction.label}"]`).first();
    await reactionButton.click();
    await this.page.waitForTimeout(500); // Wait for reaction to register
  }

  /**
   * Verify reaction count
   */
  async verifyReactionCount(type: 'like' | 'love' | 'celebrate' | 'insightful', expectedCount: number): Promise<void> {
    const countElement = this.page.locator(`[data-testid="reaction-count-${type}"]`).first();
    await expect(countElement).toContainText(expectedCount.toString());
  }
}

/**
 * Page Object Model for Profile page
 */
export class ProfilePage {
  readonly page: Page;
  readonly usernameDisplay: Locator;
  readonly emailDisplay: Locator;

  constructor(page: Page) {
    this.page = page;
    this.usernameDisplay = page.locator('[data-testid="profile-username"], .profile-username');
    this.emailDisplay = page.locator('[data-testid="profile-email"], .profile-email');
  }

  /**
   * Navigate to profile page
   */
  async goto(): Promise<void> {
    await this.page.goto('/profile');
    await waitForPageLoad(this.page);
  }

  /**
   * Verify profile information
   */
  async verifyProfile(username: string, email: string): Promise<void> {
    await expect(this.usernameDisplay).toContainText(username);
    await expect(this.emailDisplay).toContainText(email);
  }
}
