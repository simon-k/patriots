import { mount, type VueWrapper } from '@vue/test-utils'
import { createPinia } from 'pinia'
import type { Router } from 'vue-router'
import type { Plugin } from 'vue'

export interface TestOptions {
  props?: Record<string, unknown>
  slots?: Record<string, string>
  global?: {
    plugins?: Plugin[]
    mocks?: Record<string, unknown>
  }
}

/**
 * Helper to mount Vue components with Pinia
 */
export function mountWithPinia(component: unknown, options: TestOptions = {}) {
  const pinia = createPinia()
  
  return mount(component as any, {
    ...options,
    global: {
      ...options.global,
      plugins: [pinia, ...(options.global?.plugins || [])],
    },
  })
}

/**
 * Helper to mount Vue components with Router
 */
export function mountWithRouter(component: unknown, router: Router, options: TestOptions = {}) {
  return mount(component as any, {
    ...options,
    global: {
      ...options.global,
      plugins: [router, ...(options.global?.plugins || [])],
    },
  })
}

/**
 * Helper to wait for async updates
 */
export async function flushPromises() {
  return new Promise((resolve) => setTimeout(resolve, 0))
}

/**
 * Helper to find element by test-id
 */
export function findByTestId(wrapper: VueWrapper, testId: string) {
  return wrapper.find(`[data-testid="${testId}"]`)
}

/**
 * Mock user factory for tests
 */
export function createMockUser(overrides = {}) {
  return {
    id: 'test-user-id',
    email: 'test@example.com',
    username: 'testuser',
    profilePictureUrl: null,
    bio: 'Test bio',
    createdAt: new Date().toISOString(),
    ...overrides,
  }
}

/**
 * Mock post factory for tests
 */
export function createMockPost(overrides = {}) {
  return {
    id: 'test-post-id',
    authorId: 'test-user-id',
    authorUsername: 'testuser',
    content: '<p>Test post content</p>',
    createdAt: new Date().toISOString(),
    updatedAt: new Date().toISOString(),
    isEdited: false,
    replyCount: 0,
    reactionCounts: {
      like: 0,
      love: 0,
      celebrate: 0,
      insightful: 0,
    },
    ...overrides,
  }
}

/**
 * Mock reply factory for tests
 */
export function createMockReply(overrides = {}) {
  return {
    id: 'test-reply-id',
    postId: 'test-post-id',
    authorId: 'test-user-id',
    authorUsername: 'testuser',
    content: '<p>Test reply content</p>',
    createdAt: new Date().toISOString(),
    updatedAt: new Date().toISOString(),
    isEdited: false,
    reactionCounts: {
      like: 0,
      love: 0,
      celebrate: 0,
      insightful: 0,
    },
    ...overrides,
  }
}
