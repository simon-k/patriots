# Tasks: Patriots Social Platform

**Input**: Design documents from `/specs/001-social-platform/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/api.openapi.yaml

**Tests**: Tests are NOT included in this task breakdown per specification requirements.

**Organization**: Tasks grouped by user story to enable independent implementation and testing of each story.

## Format: `- [ ] [ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (US1-US5)
- All paths relative to repository root

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and basic structure

- [ ] T001 Create root project structure with backend/, frontend/, infrastructure/, tests/ directories
- [ ] T002 [P] Initialize .NET 9 solution in backend/ with PatriotsSocial.Api, PatriotsSocial.Core, PatriotsSocial.Infrastructure projects
- [ ] T003 [P] Initialize Vue 3 + TypeScript + Vite project in frontend/ with npm dependencies
- [ ] T004 [P] Configure Tailwind CSS in frontend/tailwind.config.js with Patriots colors (#002244 navy, #C60C30 red, #B0B7BC silver)
- [ ] T005 [P] Setup ESLint and Prettier in frontend/ for code quality
- [ ] T006 [P] Setup .NET analyzers and EditorConfig in backend/ for code formatting
- [ ] T007 [P] Create .gitignore for Node.js, .NET, and Azure artifacts
- [ ] T008 [P] Create backend/appsettings.json with placeholders (no secrets)
- [ ] T009 [P] Create frontend/.env.example with VITE_API_BASE_URL placeholder
- [ ] T010 Add README.md at repository root with project overview and quick links to quickstart.md

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

### Backend Foundation

- [ ] T011 Configure CosmosDB connection in backend/src/PatriotsSocial.Infrastructure/CosmosDb/CosmosDbConfig.cs
- [ ] T012 [P] Create base entity interface IEntity in backend/src/PatriotsSocial.Core/Entities/IEntity.cs
- [ ] T013 [P] Create base repository interface IRepository<T> in backend/src/PatriotsSocial.Core/Repositories/IRepository.cs
- [ ] T014 [P] Implement generic CosmosDB repository BaseCosmosRepository<T> in backend/src/PatriotsSocial.Infrastructure/CosmosDb/BaseCosmosRepository.cs
- [ ] T015 Configure dependency injection in backend/src/PatriotsSocial.Api/Program.cs for repositories and services
- [ ] T016 [P] Implement global exception filter in backend/src/PatriotsSocial.Api/Filters/GlobalExceptionFilter.cs
- [ ] T017 [P] Create ErrorResponse DTO in backend/src/PatriotsSocial.Api/Models/Responses/ErrorResponse.cs
- [ ] T018 [P] Configure CORS in backend/src/PatriotsSocial.Api/Program.cs to allow frontend origin
- [ ] T019 [P] Setup JWT authentication middleware in backend/src/PatriotsSocial.Infrastructure/Auth/JwtTokenService.cs
- [ ] T020 Configure JWT authentication in backend/src/PatriotsSocial.Api/Program.cs with bearer token validation
- [ ] T021 [P] Create constants file in backend/src/PatriotsSocial.Core/Common/Constants.cs for Patriots colors, limits (5000/2000 chars), file size (5MB)
- [ ] T022 [P] Setup Application Insights in backend/src/PatriotsSocial.Api/Program.cs for logging and monitoring

### Frontend Foundation

- [ ] T023 Configure Axios instance in frontend/src/services/api.ts with base URL and auth interceptors
- [ ] T024 [P] Setup Vue Router in frontend/src/router/index.ts with placeholder routes
- [ ] T025 [P] Create Pinia store for auth in frontend/src/stores/auth.ts with token and user state
- [ ] T026 [P] Create auth composable in frontend/src/composables/useAuth.ts
- [ ] T027 [P] Create TypeScript types for User in frontend/src/types/user.ts
- [ ] T028 [P] Create TypeScript types for Post in frontend/src/types/post.ts
- [ ] T029 [P] Create TypeScript types for Reply in frontend/src/types/reply.ts
- [ ] T030 [P] Create TypeScript types for Reaction in frontend/src/types/reaction.ts
- [ ] T031 [P] Create reusable AppButton component in frontend/src/components/common/AppButton.vue with Patriots styling
- [ ] T032 [P] Create reusable AppInput component in frontend/src/components/common/AppInput.vue with validation states
- [ ] T033 [P] Create reusable AppModal component in frontend/src/components/common/AppModal.vue
- [ ] T034 [P] Create LoadingSpinner component in frontend/src/components/common/LoadingSpinner.vue with Patriots colors
- [ ] T035 Create App.vue root component with Patriots-themed header/footer navigation
- [ ] T036 Configure route guards in frontend/src/router/index.ts to protect authenticated routes

### Testing Infrastructure

- [ ] T037 [P] Setup Vitest configuration in frontend/vite.config.ts
- [ ] T038 [P] Setup xUnit test projects in tests/PatriotsSocial.Api.Tests and tests/PatriotsSocial.Core.Tests
- [ ] T039 [P] Configure Testcontainers for CosmosDB emulator in tests/PatriotsSocial.Api.Tests/TestFixtures/
- [ ] T040 [P] Create test utilities and helpers in tests/PatriotsSocial.Core.Tests/Helpers/

**Checkpoint**: Foundation ready - user story implementation can now begin in parallel

---

## Phase 3: User Story 1 - User Registration and Authentication (Priority: P1) 🎯 MVP

**Goal**: Enable new Patriots fans to create accounts and log in to access the platform

**Independent Test**: Create account with username/email/password/profile picture, logout, login with email/password, view profile

### Backend - User Story 1

- [ ] T041 [P] [US1] Create User entity in backend/src/PatriotsSocial.Core/Entities/User.cs (id, email, username, passwordHash, profilePictureUrl, bio, createdAt, updatedAt, isDeleted, deletedAt)
- [ ] T042 [P] [US1] Create Session entity in backend/src/PatriotsSocial.Core/Entities/Session.cs (id, userId, token, expiresAt, createdAt)
- [ ] T043 [P] [US1] Create IUserRepository interface in backend/src/PatriotsSocial.Core/Repositories/IUserRepository.cs
- [ ] T044 [US1] Implement UserRepository in backend/src/PatriotsSocial.Infrastructure/CosmosDb/UserRepository.cs with partition key /id
- [ ] T045 [P] [US1] Create IAuthService interface in backend/src/PatriotsSocial.Core/Services/IAuthService.cs
- [ ] T046 [P] [US1] Create IUserService interface in backend/src/PatriotsSocial.Core/Services/IUserService.cs
- [ ] T047 [P] [US1] Create IImageService interface in backend/src/PatriotsSocial.Core/Services/IImageService.cs
- [ ] T048 [US1] Implement AuthService in backend/src/PatriotsSocial.Core/Services/AuthService.cs with BCrypt password hashing
- [ ] T049 [US1] Implement UserService in backend/src/PatriotsSocial.Core/Services/UserService.cs
- [ ] T050 [US1] Implement AzureBlobImageService in backend/src/PatriotsSocial.Infrastructure/BlobStorage/AzureBlobImageService.cs for profile picture upload and 400x400px resize
- [ ] T051 [P] [US1] Create RegisterRequest DTO in backend/src/PatriotsSocial.Api/Models/Requests/RegisterRequest.cs
- [ ] T052 [P] [US1] Create LoginRequest DTO in backend/src/PatriotsSocial.Api/Models/Requests/LoginRequest.cs
- [ ] T053 [P] [US1] Create UpdateProfileRequest DTO in backend/src/PatriotsSocial.Api/Models/Requests/UpdateProfileRequest.cs
- [ ] T054 [P] [US1] Create AuthResponse DTO in backend/src/PatriotsSocial.Api/Models/Responses/AuthResponse.cs
- [ ] T055 [P] [US1] Create UserProfile DTO in backend/src/PatriotsSocial.Api/Models/Responses/UserProfile.cs
- [ ] T056 [P] [US1] Create RegisterRequestValidator in backend/src/PatriotsSocial.Api/Validators/RegisterRequestValidator.cs (email format, username 3-20 chars alphanumeric+underscore, password min 8 chars)
- [ ] T057 [P] [US1] Create LoginRequestValidator in backend/src/PatriotsSocial.Api/Validators/LoginRequestValidator.cs
- [ ] T058 [P] [US1] Create UpdateProfileRequestValidator in backend/src/PatriotsSocial.Api/Validators/UpdateProfileRequestValidator.cs (bio max 500 chars)
- [ ] T059 [US1] Implement POST /api/auth/register endpoint in backend/src/PatriotsSocial.Api/Endpoints/AuthEndpoints.cs
- [ ] T060 [US1] Implement POST /api/auth/login endpoint in backend/src/PatriotsSocial.Api/Endpoints/AuthEndpoints.cs
- [ ] T061 [US1] Implement GET /api/users/me endpoint in backend/src/PatriotsSocial.Api/Endpoints/UserEndpoints.cs
- [ ] T062 [US1] Implement PATCH /api/users/me endpoint in backend/src/PatriotsSocial.Api/Endpoints/UserEndpoints.cs
- [ ] T063 [US1] Implement DELETE /api/users/me endpoint in backend/src/PatriotsSocial.Api/Endpoints/UserEndpoints.cs (soft delete with isDeleted flag)
- [ ] T064 [US1] Implement POST /api/users/me/profile-picture endpoint in backend/src/PatriotsSocial.Api/Endpoints/UserEndpoints.cs with 5MB limit validation

### Frontend - User Story 1

- [ ] T065 [P] [US1] Create authService in frontend/src/services/authService.ts with register, login, logout methods
- [ ] T066 [P] [US1] Create userService in frontend/src/services/userService.ts with getProfile, updateProfile, deleteAccount, uploadProfilePicture methods
- [ ] T067 [US1] Update auth store in frontend/src/stores/auth.ts with login, logout, register actions
- [ ] T068 [P] [US1] Create LoginForm component in frontend/src/components/auth/LoginForm.vue with email/password inputs and validation
- [ ] T069 [P] [US1] Create RegisterForm component in frontend/src/components/auth/RegisterForm.vue with username/email/password/profile picture inputs
- [ ] T070 [P] [US1] Create ProfileCard component in frontend/src/components/user/ProfileCard.vue to display user profile
- [ ] T071 [P] [US1] Create ProfileEdit component in frontend/src/components/user/ProfileEdit.vue for editing bio and username
- [ ] T072 [P] [US1] Create ProfilePictureUpload component in frontend/src/components/user/ProfilePictureUpload.vue with 5MB client-side validation and preview
- [ ] T073 [US1] Create LoginView in frontend/src/views/LoginView.vue
- [ ] T074 [US1] Create RegisterView in frontend/src/views/RegisterView.vue
- [ ] T075 [US1] Create ProfileView in frontend/src/views/ProfileView.vue
- [ ] T076 [US1] Add routes for /login, /register, /profile in frontend/src/router/index.ts

**Checkpoint**: User Story 1 complete - users can register, login, manage profiles, and delete accounts

---

## Phase 4: User Story 2 - Creating and Reading Posts (Priority: P2)

**Goal**: Enable authenticated users to create formatted posts and allow all visitors to view posts in a feed

**Independent Test**: View feed without login, login, create post with WYSIWYG formatting (bold/italic/links), see post appear in feed

### Backend - User Story 2

- [ ] T077 [P] [US2] Create Post entity in backend/src/PatriotsSocial.Core/Entities/Post.cs (id, authorId, authorUsername, content, createdAt, updatedAt, isEdited, replyCount, reactionCounts)
- [ ] T078 [P] [US2] Create ReactionCounts value object in backend/src/PatriotsSocial.Core/Entities/ReactionCounts.cs (like, love, celebrate, insightful counts)
- [ ] T079 [P] [US2] Create IPostRepository interface in backend/src/PatriotsSocial.Core/Repositories/IPostRepository.cs
- [ ] T080 [US2] Implement PostRepository in backend/src/PatriotsSocial.Infrastructure/CosmosDb/PostRepository.cs with partition key /id and composite index on createdAt
- [ ] T081 [P] [US2] Create IPostService interface in backend/src/PatriotsSocial.Core/Services/IPostService.cs
- [ ] T082 [US2] Implement PostService in backend/src/PatriotsSocial.Core/Services/IPostService.cs with HTML sanitization
- [ ] T083 [P] [US2] Create CreatePostRequest DTO in backend/src/PatriotsSocial.Api/Models/Requests/CreatePostRequest.cs
- [ ] T084 [P] [US2] Create EditPostRequest DTO in backend/src/PatriotsSocial.Api/Models/Requests/EditPostRequest.cs
- [ ] T085 [P] [US2] Create PostResponse DTO in backend/src/PatriotsSocial.Api/Models/Responses/PostResponse.cs
- [ ] T086 [P] [US2] Create PostListResponse DTO in backend/src/PatriotsSocial.Api/Models/Responses/PostListResponse.cs with continuationToken
- [ ] T087 [P] [US2] Create CreatePostRequestValidator in backend/src/PatriotsSocial.Api/Validators/CreatePostRequestValidator.cs (content 1-5000 chars)
- [ ] T088 [P] [US2] Create EditPostRequestValidator in backend/src/PatriotsSocial.Api/Validators/EditPostRequestValidator.cs
- [ ] T089 [US2] Implement GET /api/posts endpoint in backend/src/PatriotsSocial.Api/Endpoints/PostEndpoints.cs (public access, pagination with limit and continuationToken)
- [ ] T090 [US2] Implement POST /api/posts endpoint in backend/src/PatriotsSocial.Api/Endpoints/PostEndpoints.cs (authenticated only)
- [ ] T091 [US2] Implement GET /api/posts/{postId} endpoint in backend/src/PatriotsSocial.Api/Endpoints/PostEndpoints.cs (public access)
- [ ] T092 [US2] Implement PATCH /api/posts/{postId} endpoint in backend/src/PatriotsSocial.Api/Endpoints/PostEndpoints.cs (author only, sets isEdited flag)

### Frontend - User Story 2

- [ ] T093 [P] [US2] Install TipTap dependencies: @tiptap/vue-3, @tiptap/starter-kit, @tiptap/extension-link, @tiptap/extension-character-count, @tiptap/extension-placeholder
- [ ] T094 [P] [US2] Create postService in frontend/src/services/postService.ts with getAllPosts, getPost, createPost, editPost methods
- [ ] T095 [P] [US2] Create usePosts composable in frontend/src/composables/usePosts.ts for post state management
- [ ] T096 [P] [US2] Create WysiwygEditor component in frontend/src/components/post/WysiwygEditor.vue with TipTap (bold, italic, underline, lists, links, alignment, character count display)
- [ ] T097 [US2] Configure WysiwygEditor character limit extension for 5000 chars max
- [ ] T098 [P] [US2] Create PostCreate component in frontend/src/components/post/PostCreate.vue with WysiwygEditor integration
- [ ] T099 [P] [US2] Create PostItem component in frontend/src/components/post/PostItem.vue to display single post with author info
- [ ] T100 [P] [US2] Create PostList component in frontend/src/components/post/PostList.vue to display feed with infinite scroll
- [ ] T101 [US2] Create HomeView in frontend/src/views/HomeView.vue with PostList (accessible without authentication)
- [ ] T102 [US2] Create PostDetailView in frontend/src/views/PostDetailView.vue for single post view
- [ ] T103 [US2] Add routes for /, /posts/:postId in frontend/src/router/index.ts
- [ ] T104 [US2] Add conditional rendering in PostCreate to show "Login to post" prompt for unauthenticated users

**Checkpoint**: User Story 2 complete - visitors can view posts, authenticated users can create and edit formatted posts

---

## Phase 5: User Story 3 - Replying to Posts (Priority: P3)

**Goal**: Enable authenticated users to reply to posts and allow all visitors to view threaded conversations

**Independent Test**: View post with replies without login, login, click Reply, compose response with WYSIWYG editor, see reply appear in thread sorted by date

### Backend - User Story 3

- [ ] T105 [P] [US3] Create Reply entity in backend/src/PatriotsSocial.Core/Entities/Reply.cs (id, postId, authorId, authorUsername, content, createdAt, updatedAt, isEdited, reactionCounts)
- [ ] T106 [P] [US3] Create IReplyRepository interface in backend/src/PatriotsSocial.Core/Repositories/IReplyRepository.cs
- [ ] T107 [US3] Implement ReplyRepository in backend/src/PatriotsSocial.Infrastructure/CosmosDb/ReplyRepository.cs with partition key /postId and index on createdAt
- [ ] T108 [P] [US3] Create IReplyService interface in backend/src/PatriotsSocial.Core/Services/IReplyService.cs
- [ ] T109 [US3] Implement ReplyService in backend/src/PatriotsSocial.Core/Services/ReplyService.cs with HTML sanitization and post.replyCount increment logic
- [ ] T110 [P] [US3] Create CreateReplyRequest DTO in backend/src/PatriotsSocial.Api/Models/Requests/CreateReplyRequest.cs
- [ ] T111 [P] [US3] Create EditReplyRequest DTO in backend/src/PatriotsSocial.Api/Models/Requests/EditReplyRequest.cs
- [ ] T112 [P] [US3] Create ReplyResponse DTO in backend/src/PatriotsSocial.Api/Models/Responses/ReplyResponse.cs
- [ ] T113 [P] [US3] Create CreateReplyRequestValidator in backend/src/PatriotsSocial.Api/Validators/CreateReplyRequestValidator.cs (content 1-2000 chars)
- [ ] T114 [P] [US3] Create EditReplyRequestValidator in backend/src/PatriotsSocial.Api/Validators/EditReplyRequestValidator.cs
- [ ] T115 [US3] Implement GET /api/posts/{postId}/replies endpoint in backend/src/PatriotsSocial.Api/Endpoints/ReplyEndpoints.cs (public access, sorted by createdAt ascending)
- [ ] T116 [US3] Implement POST /api/posts/{postId}/replies endpoint in backend/src/PatriotsSocial.Api/Endpoints/ReplyEndpoints.cs (authenticated only, increments parent post replyCount)
- [ ] T117 [US3] Implement PATCH /api/replies/{replyId} endpoint in backend/src/PatriotsSocial.Api/Endpoints/ReplyEndpoints.cs (author only, sets isEdited flag)

### Frontend - User Story 3

- [ ] T118 [P] [US3] Create replyService in frontend/src/services/replyService.ts with getReplies, createReply, editReply methods
- [ ] T119 [P] [US3] Create useReplies composable in frontend/src/composables/useReplies.ts for reply state management
- [ ] T120 [P] [US3] Create ReplyCreate component in frontend/src/components/reply/ReplyCreate.vue with WysiwygEditor configured for 2000 char limit
- [ ] T121 [P] [US3] Create ReplyItem component in frontend/src/components/reply/ReplyItem.vue with indentation and thread styling
- [ ] T122 [P] [US3] Create ReplyList component in frontend/src/components/reply/ReplyList.vue sorted by date (oldest first)
- [ ] T123 [US3] Update PostDetailView in frontend/src/views/PostDetailView.vue to include ReplyList and ReplyCreate components
- [ ] T124 [US3] Add conditional rendering in ReplyCreate to show "Login to reply" prompt for unauthenticated users
- [ ] T125 [US3] Update PostItem component to display replyCount and link to PostDetailView

**Checkpoint**: User Story 3 complete - visitors can view threaded conversations, authenticated users can reply to posts

---

## Phase 6: User Story 4 - Emoji Reactions (Priority: P4)

**Goal**: Enable authenticated users to react with emojis and allow all visitors to view reaction counts

**Independent Test**: View reaction counts without login, login, click emoji to add reaction, see count update, click again to remove reaction

### Backend - User Story 4

- [ ] T126 [P] [US4] Create Reaction entity in backend/src/PatriotsSocial.Core/Entities/Reaction.cs (id, targetId, targetType enum [post|reply], userId, reactionType enum [like|love|celebrate|insightful], createdAt)
- [ ] T127 [P] [US4] Create IReactionRepository interface in backend/src/PatriotsSocial.Core/Repositories/IReactionRepository.cs
- [ ] T128 [US4] Implement ReactionRepository in backend/src/PatriotsSocial.Infrastructure/CosmosDb/ReactionRepository.cs with partition key /targetId and composite index (targetId, userId)
- [ ] T129 [P] [US4] Create IReactionService interface in backend/src/PatriotsSocial.Core/Services/IReactionService.cs
- [ ] T130 [US4] Implement ReactionService in backend/src/PatriotsSocial.Core/Services/ReactionService.cs with target.reactionCounts update logic (eventual consistency)
- [ ] T131 [P] [US4] Create AddReactionRequest DTO in backend/src/PatriotsSocial.Api/Models/Requests/AddReactionRequest.cs
- [ ] T132 [P] [US4] Create AddReactionRequestValidator in backend/src/PatriotsSocial.Api/Validators/AddReactionRequestValidator.cs (reactionType enum validation)
- [ ] T133 [US4] Implement POST /api/posts/{postId}/reactions endpoint in backend/src/PatriotsSocial.Api/Endpoints/ReactionEndpoints.cs (authenticated only, toggle logic)
- [ ] T134 [US4] Implement DELETE /api/posts/{postId}/reactions endpoint in backend/src/PatriotsSocial.Api/Endpoints/ReactionEndpoints.cs (authenticated only)
- [ ] T135 [US4] Implement POST /api/replies/{replyId}/reactions endpoint in backend/src/PatriotsSocial.Api/Endpoints/ReactionEndpoints.cs (authenticated only, toggle logic)
- [ ] T136 [US4] Implement DELETE /api/replies/{replyId}/reactions endpoint in backend/src/PatriotsSocial.Api/Endpoints/ReactionEndpoints.cs (authenticated only)

### Frontend - User Story 4

- [ ] T137 [P] [US4] Create reactionService in frontend/src/services/reactionService.ts with addReaction, removeReaction methods
- [ ] T138 [P] [US4] Create useReactions composable in frontend/src/composables/useReactions.ts for reaction state management
- [ ] T139 [P] [US4] Create ReactionPicker component in frontend/src/components/reaction/ReactionPicker.vue with 4 emoji buttons (like, love, celebrate, insightful)
- [ ] T140 [P] [US4] Create ReactionCounts component in frontend/src/components/reaction/ReactionCounts.vue to display grouped counts
- [ ] T141 [P] [US4] Create ReactionDetails component in frontend/src/components/reaction/ReactionDetails.vue to show which users reacted (tooltip or modal)
- [ ] T142 [US4] Update PostItem component to include ReactionPicker and ReactionCounts
- [ ] T143 [US4] Update ReplyItem component to include ReactionPicker and ReactionCounts
- [ ] T144 [US4] Add conditional rendering in ReactionPicker to show "Login to react" prompt for unauthenticated users
- [ ] T145 [US4] Implement optimistic UI updates in useReactions composable (update counts immediately, revert on API error)

**Checkpoint**: User Story 4 complete - visitors can view reactions, authenticated users can add/remove emoji reactions

---

## Phase 7: User Story 5 - Patriots-Themed Branding (Priority: P5)

**Goal**: Apply Patriots.com color scheme across the entire platform for consistent fan experience

**Independent Test**: View site on desktop and mobile, verify navy blue (#002244), red (#C60C30), silver colors used throughout

### Frontend - User Story 5

- [ ] T146 [P] [US5] Verify Tailwind config in frontend/tailwind.config.js has patriots-navy, patriots-red, patriots-silver defined (from Phase 1 T004)
- [ ] T147 [P] [US5] Update AppButton component to use Patriots colors for primary (red), secondary (navy), and disabled (silver) states
- [ ] T148 [P] [US5] Update AppInput component to use Patriots colors for focus states and validation
- [ ] T149 [P] [US5] Update App.vue header to use navy background with white/silver text
- [ ] T150 [US5] Apply Patriots colors to LoginForm component (buttons, inputs, links)
- [ ] T151 [US5] Apply Patriots colors to RegisterForm component
- [ ] T152 [US5] Apply Patriots colors to PostItem component (borders, hover states)
- [ ] T153 [US5] Apply Patriots colors to ReplyItem component with visual thread distinction
- [ ] T154 [US5] Apply Patriots colors to ReactionPicker component emoji buttons
- [ ] T155 [US5] Add Patriots logo or typography to App.vue header (optional, if assets available)
- [ ] T156 [US5] Test responsive breakpoints on 320px (mobile), 768px (tablet), 1024px+ (desktop) and verify consistent Patriots branding
- [ ] T157 [US5] Verify all touch targets are minimum 44x44px on mobile viewports

**Checkpoint**: User Story 5 complete - Patriots branding consistently applied across all pages and components

---

## Phase 8: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories and final production readiness

- [ ] T158 [P] Create health check endpoint GET /health in backend/src/PatriotsSocial.Api/Endpoints/HealthEndpoints.cs
- [ ] T159 [P] Add password reset email workflow: IEmailService in backend/src/PatriotsSocial.Core/Services/IEmailService.cs
- [ ] T160 [US1] Implement AzureEmailService in backend/src/PatriotsSocial.Infrastructure/Email/AzureEmailService.cs using Azure Communication Services
- [ ] T161 [US1] Add POST /api/auth/forgot-password and POST /api/auth/reset-password endpoints in backend/src/PatriotsSocial.Api/Endpoints/AuthEndpoints.cs
- [ ] T162 [P] Add PasswordResetForm component in frontend/src/components/auth/PasswordResetForm.vue
- [ ] T163 [P] Add rate limiting middleware in backend/src/PatriotsSocial.Api/Middleware/RateLimitingMiddleware.cs to prevent spam
- [ ] T164 [P] Add content moderation checks in PostService and ReplyService (profanity filter, URL validation)
- [ ] T165 [P] Add pagination support to GET /api/posts with limit (default 20, max 100) and continuationToken
- [ ] T166 [P] Create Azure Bicep templates in infrastructure/bicep/main.bicep for CosmosDB, Blob Storage, Container Apps, Key Vault
- [ ] T167 [P] Create GitHub Actions workflow in infrastructure/.github/workflows/backend-ci.yml for backend CI/CD (build, test, deploy)
- [ ] T168 [P] Create GitHub Actions workflow in infrastructure/.github/workflows/frontend-ci.yml for frontend CI/CD (build, test, deploy)
- [ ] T169 [P] Add Dockerfile for backend in backend/Dockerfile for containerization
- [ ] T170 [P] Add Dockerfile for frontend in frontend/Dockerfile with nginx for static file serving
- [ ] T171 [P] Update README.md with architecture diagram and deployment instructions
- [ ] T172 Run quickstart.md validation: verify all setup steps work from clean environment (CosmosDB emulator, backend startup, frontend startup, create account, create post, reply, react)
- [ ] T173 [P] Add accessibility (a11y) improvements: ARIA labels, semantic HTML, keyboard navigation for all interactive components
- [ ] T174 [P] Performance optimization: lazy loading of routes, code splitting for large components, image optimization for profile pictures
- [ ] T175 [P] Security hardening: CSP headers, HTTPS enforcement, input sanitization audit, SQL injection prevention (via parameterized CosmosDB queries)
- [ ] T176 Code review and refactoring: DRY violations, naming consistency, comments for complex logic
- [ ] T177 [P] Documentation: Add JSDoc/XML comments to all public APIs, services, and complex functions
- [ ] T178 Final testing: End-to-end testing with Playwright for critical user journeys (register → login → post → reply → react → logout)

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories
- **User Story 1 (Phase 3)**: Depends on Foundational (Phase 2) - No dependencies on other stories
- **User Story 2 (Phase 4)**: Depends on Foundational (Phase 2) AND User Story 1 (needs User entity for author references)
- **User Story 3 (Phase 5)**: Depends on Foundational (Phase 2) AND User Story 2 (needs Post entity for replies)
- **User Story 4 (Phase 6)**: Depends on Foundational (Phase 2) AND User Story 2 AND User Story 3 (needs Post and Reply entities for reactions)
- **User Story 5 (Phase 7)**: Depends on all components being created (can run in parallel with US1-US4 as styling overlay)
- **Polish (Phase 8)**: Depends on all user stories being complete

### User Story Dependencies

- **User Story 1 (US1)**: Can start after Foundational (Phase 2) - Foundation for all other stories
- **User Story 2 (US2)**: Requires User entity (US1 T041) for authorId references
- **User Story 3 (US3)**: Requires Post entity (US2 T077) for postId references
- **User Story 4 (US4)**: Requires Post (US2 T077) and Reply (US3 T105) entities for targetId references
- **User Story 5 (US5)**: Can run in parallel with US1-US4 as it's purely visual styling

### Within Each User Story

**General Pattern**:
1. Backend entities before repositories
2. Repositories before services
3. Services before endpoints
4. DTOs and validators can run in parallel with services
5. Frontend services and composables in parallel after backend endpoints exist
6. Frontend components in parallel after services exist
7. Views after components exist

**Tasks marked [P]** within same user story can run in parallel if they don't depend on each other.

### Parallel Opportunities

**Setup Phase (Phase 1)**:
- T002, T003, T004, T005, T006, T007, T008, T009 can all run in parallel

**Foundational Phase (Phase 2)**:
- Backend: T012, T013, T016, T017, T018, T019, T021, T022 can run in parallel after T011
- Frontend: T024, T025, T026, T027, T028, T029, T030, T031, T032, T033, T034 can run in parallel after T023
- Testing: T037, T038, T039, T040 can all run in parallel

**User Story 1**:
- T041 and T042 can run in parallel (both entities)
- T056, T057, T058 can run in parallel (validators)
- T068, T069, T070, T071, T072 can run in parallel (frontend components)

**User Story 2**:
- T077 and T078 can run in parallel (entities)
- T083, T084, T085, T086 can run in parallel (DTOs)
- T096, T098, T099, T100 can run in parallel (frontend components)

**User Story 3**:
- T110, T111, T112 can run in parallel (DTOs)
- T120, T121, T122 can run in parallel (frontend components)

**User Story 4**:
- T131 can run standalone (validator)
- T139, T140, T141 can run in parallel (frontend components)

**User Story 5**:
- T146, T147, T148, T149 can run in parallel (component styling)
- T150-T157 can run in parallel (all styling tasks)

**Polish Phase**:
- T158, T159, T162, T163, T164, T165, T166, T167, T168, T169, T170, T171, T173, T174, T175, T177 can mostly run in parallel

---

## Parallel Example: User Story 1 (Authentication)

```bash
# After completing Foundational phase, launch all User Story 1 entities together:
Task T041: "Create User entity in backend/src/PatriotsSocial.Core/Entities/User.cs"
Task T042: "Create Session entity in backend/src/PatriotsSocial.Core/Entities/Session.cs"

# Then launch all validators together:
Task T056: "Create RegisterRequestValidator"
Task T057: "Create LoginRequestValidator"
Task T058: "Create UpdateProfileRequestValidator"

# Then launch all frontend components together after backend endpoints are done:
Task T068: "Create LoginForm component"
Task T069: "Create RegisterForm component"
Task T070: "Create ProfileCard component"
Task T071: "Create ProfileEdit component"
Task T072: "Create ProfilePictureUpload component"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup (T001-T010)
2. Complete Phase 2: Foundational (T011-T040) - **CRITICAL**
3. Complete Phase 3: User Story 1 (T041-T076)
4. **STOP and VALIDATE**: Test account registration, login, profile management independently
5. Deploy/demo if ready - Users can now create accounts and log in

### Incremental Delivery (Recommended)

1. **Foundation**: Setup + Foundational → Infrastructure ready
2. **Sprint 1 (MVP)**: User Story 1 → Test independently → Deploy (Authentication working!)
3. **Sprint 2**: User Story 2 → Test independently → Deploy (Post creation + viewing working!)
4. **Sprint 3**: User Story 3 → Test independently → Deploy (Replies and conversations working!)
5. **Sprint 4**: User Story 4 → Test independently → Deploy (Reactions and engagement working!)
6. **Sprint 5**: User Story 5 + Polish → Test independently → Deploy (Full Patriots branding + production-ready!)

Each sprint delivers incremental value without breaking previous functionality.

### Parallel Team Strategy

With multiple developers:

1. **Week 1**: All team members collaborate on Setup + Foundational (T001-T040)
2. **Week 2+**: Once Foundational complete:
   - **Developer A**: User Story 1 (Authentication) - T041-T076
   - **Developer B**: Start on shared components for US2 (WysiwygEditor prep)
3. **Week 3+**:
   - **Developer A**: User Story 2 (Posts) - T077-T104
   - **Developer B**: User Story 3 (Replies) - Can start T105-T107 in parallel
4. **Week 4+**:
   - **Developer A**: User Story 4 (Reactions) - T126-T145
   - **Developer B**: User Story 5 (Branding) - T146-T157
5. **Week 5**: Both developers on Polish phase - T158-T178

---

## Task Count Summary

- **Phase 1 (Setup)**: 10 tasks
- **Phase 2 (Foundational)**: 30 tasks
- **Phase 3 (User Story 1 - Authentication)**: 36 tasks
- **Phase 4 (User Story 2 - Posts)**: 28 tasks
- **Phase 5 (User Story 3 - Replies)**: 21 tasks
- **Phase 6 (User Story 4 - Reactions)**: 20 tasks
- **Phase 7 (User Story 5 - Branding)**: 12 tasks
- **Phase 8 (Polish)**: 21 tasks

**Total: 178 tasks**

**Parallelizable tasks**: ~70 tasks marked with [P]

---

## Notes

- **[P] tasks** = Can run in parallel (different files, no blocking dependencies)
- **[Story] labels** = Map task to specific user story for traceability and independent testing
- **Each user story is independently completable and testable** - can deploy after any story completion
- **Tests are NOT included** per specification - focus on implementation tasks only
- Commit after each task or logical group of related tasks
- Stop at any checkpoint to validate story independently before proceeding
- Follow quickstart.md for local development environment setup
- Refer to data-model.md for entity schemas and contracts/api.openapi.yaml for API specifications
- All file paths are relative to repository root
