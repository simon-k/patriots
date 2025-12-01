# Implementation Plan: Patriots Social Platform

**Branch**: `001-social-platform` | **Date**: 2025-11-25 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/001-social-platform/spec.md`

## Summary

Build a social media platform for New England Patriots fans from Denmark featuring user registration, authentication, threaded discussions with WYSIWYG post/reply editor, emoji reactions, and Patriots.com branding. The platform will use Vue 3 + Tailwind CSS for the frontend, .NET Core 9 Minimal API for the backend, Azure CosmosDB for data storage, and deploy to Microsoft Azure cloud infrastructure. Public viewing of content is allowed; authentication required for posting, replying, and reacting.

## Technical Context

**Language/Version**: 
- Frontend: TypeScript 5.x with Vue 3.4+
- Backend: C# with .NET Core 9.0

**Primary Dependencies**:
- Frontend: Vue 3, Vite, TypeScript, Tailwind CSS, Pinia (state management), Vue Router, Quill (WYSIWYG editor)
- Backend: ASP.NET Core 9 Minimal API, FluentValidation, Azure.Cosmos SDK, BCrypt.Net (password hashing)
- Testing: Frontend (Vitest, Vue Test Utils), Backend (xUnit, Shouldly, Testcontainers for integration tests)

**Storage**: Azure CosmosDB (NoSQL) with containers for Users, Posts, Replies, Reactions

**Testing**: 
- Frontend: Vitest + Vue Test Utils for unit/component tests
- Backend: xUnit + Shouldly for unit tests, integration tests with Testcontainers
- E2E: Playwright (optional for critical paths)

**Target Platform**: Microsoft Azure (Azure App Service for backend, Azure Static Web Apps for frontend)

**Project Type**: Web application (frontend + backend)

**Performance Goals**:
- 100 concurrent users without degradation
- Page load: <3s mobile (4G), <2s desktop (broadband)
- Reaction updates: Eventual consistency (visible on refresh)
- Account registration: <90 seconds
- Post creation: <2 minutes

**Constraints**:
- Minimum 80% code coverage required
- Mobile-first responsive design (320px minimum width)
- Touch targets minimum 44x44px
- Posts max 5,000 characters, Replies max 2,000 characters
- Profile pictures max 5MB, resized to 400x400px
- Patriots color scheme mandatory: #002244 (navy), #C60C30 (red), silver/white

**Scale/Scope**:
- Initial: 100 concurrent users
- Content: Unlimited posts/replies with character limits
- Storage: CosmosDB with appropriate partition keys for scalability
- Images: Profile pictures stored in Azure Blob Storage

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

### Principle I: Clean Code & Maintainability
✅ **PASS** - Plan emphasizes SRP, DRY, clear naming conventions through use of DTOs, services, components
- Frontend: Composition API with single-purpose composables
- Backend: Minimal API with route groups, separate service layer
- Shared: TypeScript/C# type safety enforces contracts

### Principle II: Test Coverage (NON-NEGOTIABLE)
✅ **PASS** - Comprehensive testing strategy defined
- Frontend: Vitest + Vue Test Utils for 80%+ coverage
- Backend: xUnit + Shouldly for unit tests, Testcontainers for integration
- TDD encouraged: Tests before implementation
- All tests must pass before merge

### Principle III: Responsive Design
✅ **PASS** - Mobile-first approach with specific targets
- Tailwind CSS utility-first responsive design
- Breakpoints: 320px (mobile), 768px (tablet), 1024px+ (desktop)
- Touch targets 44x44px minimum
- Testing on multiple viewports required

### Principle IV: Azure Cloud Compatibility
✅ **PASS** - Azure-native architecture
- CosmosDB for data storage with partition key strategy
- Azure Blob Storage for profile pictures
- Azure App Service (Linux, .NET 9) for backend API hosting
- Azure Static Web Apps for frontend hosting
- Application Insights for monitoring
- Azure Key Vault for secrets
- Infrastructure as Code (Bicep) for deployment

### Principle V: Technology Stack Adherence
✅ **PASS** - Strict adherence to constitutional requirements
- Frontend: Vue 3 Composition API + TypeScript + Tailwind CSS ✅
- Backend: .NET Core 9 Minimal API ✅
- Database: Azure CosmosDB ✅
- Auth: JWT tokens ✅
- Hosting: Azure ✅
- Testing: xUnit + Shouldly (backend), Vitest (frontend) ✅
- Validation: FluentValidation ✅

**GATE STATUS**: ✅ **ALL CHECKS PASSED** - Proceed to Phase 0 Research

## Project Structure

### Documentation (this feature)

```text
specs/001-social-platform/
├── spec.md              # Feature specification (completed)
├── plan.md              # This file (implementation plan)
├── research.md          # Phase 0: Technology research and decisions
├── data-model.md        # Phase 1: Entity models and relationships
├── quickstart.md        # Phase 1: Developer onboarding guide
├── contracts/           # Phase 1: API contracts (OpenAPI)
│   └── api.openapi.yaml
└── checklists/          # Quality validation checklists
    └── requirements.md
```

### Source Code (repository root)

```text
backend/
├── src/
│   ├── PatriotsSocial.Api/              # Minimal API project
│   │   ├── Program.cs                    # API entry point, middleware, route registration
│   │   ├── Endpoints/                    # Route groups
│   │   │   ├── AuthEndpoints.cs          # Registration, login, logout
│   │   │   ├── UserEndpoints.cs          # Profile management, deletion
│   │   │   ├── PostEndpoints.cs          # Create, list posts
│   │   │   ├── ReplyEndpoints.cs         # Create, list replies
│   │   │   └── ReactionEndpoints.cs      # Add, remove, view reactions
│   │   ├── Models/                       # Request/Response DTOs
│   │   │   ├── Requests/
│   │   │   └── Responses/
│   │   ├── Validators/                   # FluentValidation validators
│   │   └── Filters/                      # Exception filters, auth filters
│   ├── PatriotsSocial.Core/             # Business logic library
│   │   ├── Entities/                     # Domain models
│   │   │   ├── User.cs
│   │   │   ├── Post.cs
│   │   │   ├── Reply.cs
│   │   │   ├── Reaction.cs
│   │   │   └── Session.cs
│   │   ├── Services/                     # Business logic services
│   │   │   ├── IAuthService.cs
│   │   │   ├── IUserService.cs
│   │   │   ├── IPostService.cs
│   │   │   ├── IReplyService.cs
│   │   │   ├── IReactionService.cs
│   │   │   └── IImageService.cs
│   │   ├── Repositories/                 # Data access interfaces
│   │   │   ├── IUserRepository.cs
│   │   │   ├── IPostRepository.cs
│   │   │   ├── IReplyRepository.cs
│   │   │   └── IReactionRepository.cs
│   │   └── Common/                       # Shared utilities
│   │       ├── Constants.cs
│   │       ├── Exceptions/
│   │       └── Helpers/
│   └── PatriotsSocial.Infrastructure/   # External services integration
│       ├── CosmosDb/                     # CosmosDB repositories
│       │   ├── CosmosDbConfig.cs
│       │   ├── UserRepository.cs
│       │   ├── PostRepository.cs
│       │   ├── ReplyRepository.cs
│       │   └── ReactionRepository.cs
│       ├── BlobStorage/                  # Image storage
│       │   └── AzureBlobImageService.cs
│       ├── Auth/                         # JWT token service
│       │   └── JwtTokenService.cs
│       └── Email/                        # Password reset emails
│           └── AzureEmailService.cs
└── tests/
    ├── PatriotsSocial.Api.Tests/        # API integration tests
    │   ├── Integration/
    │   │   ├── AuthEndpointsTests.cs
    │   │   ├── PostEndpointsTests.cs
    │   │   └── ...
    │   └── TestFixtures/
    ├── PatriotsSocial.Core.Tests/       # Unit tests
    │   ├── Services/
    │   └── Validators/
    └── PatriotsSocial.Infrastructure.Tests/
        └── Repositories/

frontend/
├── src/
│   ├── assets/                           # Static assets
│   │   └── images/
│   ├── components/                       # Reusable Vue components
│   │   ├── common/                       # Shared UI components
│   │   │   ├── AppButton.vue
│   │   │   ├── AppInput.vue
│   │   │   ├── AppModal.vue
│   │   │   └── LoadingSpinner.vue
│   │   ├── auth/                         # Authentication components
│   │   │   ├── LoginForm.vue
│   │   │   ├── RegisterForm.vue
│   │   │   └── PasswordResetForm.vue
│   │   ├── user/                         # User profile components
│   │   │   ├── ProfileCard.vue
│   │   │   ├── ProfileEdit.vue
│   │   │   └── ProfilePictureUpload.vue
│   │   ├── post/                         # Post components
│   │   │   ├── PostList.vue
│   │   │   ├── PostItem.vue
│   │   │   ├── PostCreate.vue
│   │   │   └── WysiwygEditor.vue
│   │   ├── reply/                        # Reply components
│   │   │   ├── ReplyList.vue
│   │   │   ├── ReplyItem.vue
│   │   │   └── ReplyCreate.vue
│   │   └── reaction/                     # Reaction components
│   │       ├── ReactionPicker.vue
│   │       ├── ReactionCounts.vue
│   │       └── ReactionDetails.vue
│   ├── views/                            # Page-level components
│   │   ├── HomeView.vue                  # Main feed (public)
│   │   ├── LoginView.vue                 # Login page
│   │   ├── RegisterView.vue              # Registration page
│   │   ├── ProfileView.vue               # User profile page
│   │   └── PostDetailView.vue            # Single post with replies
│   ├── composables/                      # Composition API logic
│   │   ├── useAuth.ts                    # Auth state and operations
│   │   ├── useUser.ts                    # User operations
│   │   ├── usePosts.ts                   # Post operations
│   │   ├── useReplies.ts                 # Reply operations
│   │   └── useReactions.ts               # Reaction operations
│   ├── stores/                           # Pinia stores
│   │   ├── auth.ts                       # Auth state
│   │   └── user.ts                       # Current user state
│   ├── services/                         # API client services
│   │   ├── api.ts                        # Axios instance config
│   │   ├── authService.ts                # Auth API calls
│   │   ├── userService.ts                # User API calls
│   │   ├── postService.ts                # Post API calls
│   │   ├── replyService.ts               # Reply API calls
│   │   └── reactionService.ts            # Reaction API calls
│   ├── types/                            # TypeScript type definitions
│   │   ├── user.ts
│   │   ├── post.ts
│   │   ├── reply.ts
│   │   └── reaction.ts
│   ├── router/                           # Vue Router configuration
│   │   └── index.ts
│   ├── App.vue                           # Root component
│   ├── main.ts                           # Application entry point
│   └── tailwind.config.js                # Tailwind configuration (Patriots colors)
├── tests/
│   ├── unit/                             # Component unit tests
│   │   ├── components/
│   │   └── composables/
│   └── integration/                      # Integration tests
│       └── views/
├── index.html
├── vite.config.ts                        # Vite configuration
├── tsconfig.json                         # TypeScript configuration
└── package.json

infrastructure/
├── bicep/                                # Infrastructure as Code
│   ├── main.bicep                        # Main deployment
│   ├── cosmosdb.bicep                    # CosmosDB resources
│   ├── storage.bicep                     # Blob storage
│   ├── appservice.bicep                  # App Service Plan + Web App
│   ├── staticwebapp.bicep                # Static Web App
│   └── keyvault.bicep                    # Key Vault
└── .github/
    └── workflows/
        ├── backend-ci.yml                # Backend CI/CD (build, test, deploy to App Service)
        └── frontend-ci.yml               # Frontend CI/CD (build, test, deploy to Static Web App)
```

**Structure Decision**: Selected **Web application** structure (Option 2) because the feature requires both a Vue 3 frontend for the user interface and a .NET Core 9 backend API for business logic and data access. This separation aligns with the constitution's technology stack requirements and enables independent scaling, testing, and deployment of frontend and backend components.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

No violations detected. All constitutional principles are satisfied by the proposed architecture.

---

## Post-Design Constitution Re-Check

*GATE: Verify constitutional compliance after Phase 1 design decisions*

**Date**: 2025-11-25  
**Phase**: After Phase 1 - Data Model, Contracts, and Quickstart completed

### Design Artifacts Reviewed

1. **research.md** - Technology choices documented (Quill, BCrypt, JWT RS256, Pinia, FluentValidation)
2. **data-model.md** - CosmosDB schema with 4 entities (User, Post, Reply, Reaction)
3. **contracts/api.openapi.yaml** - REST API specification with 15 endpoints
4. **quickstart.md** - Developer onboarding guide

### Principle I: Clean Code & Maintainability
✅ **PASS** - Design reinforces clean code principles
- **Data Model**: Clear entity boundaries with single responsibility (User, Post, Reply, Reaction)
- **API Design**: RESTful conventions with consistent error responses
- **Denormalization Strategy**: Explicitly documented trade-offs (e.g., `authorUsername` in Post/Reply)
- **Validation**: FluentValidation separates validation logic from models (SRP)
- **Type Safety**: OpenAPI schema ensures type contracts between frontend/backend

**Evidence**: Data model defines 4 entities with clear responsibilities, API uses standard HTTP status codes (400, 401, 403, 404, 409, 500), FluentValidation examples in research.md

### Principle II: Test Coverage (NON-NEGOTIABLE)
✅ **PASS** - Testing strategy expanded with specifics
- **Frontend**: Vitest + Vue Test Utils, unit tests for components/composables, integration tests for user flows
- **Backend**: xUnit + Shouldly for services/validators (90%+ coverage goal), Testcontainers for integration tests
- **Coverage Goals**: Services 90%+, Validators 100%, Endpoints 80%+, Components 80%+
- **Test Organization**: Separated unit/ and integration/ directories

**Evidence**: Research.md section 10 defines comprehensive testing strategy, quickstart.md includes test commands, plan.md specifies 80% minimum coverage

### Principle III: Responsive Design
✅ **PASS** - Tailwind configuration enforces responsive design
- **Mobile-First**: Quickstart.md emphasizes mobile-first approach
- **Patriots Theme**: Tailwind config defines Patriots colors (navy #002244, red #C60C30, silver #B0B7BC)
- **Responsive Utilities**: Tailwind CSS enables utility-first responsive design
- **Touch Targets**: 44x44px minimum specified in plan constraints
- **Breakpoints**: 320px mobile minimum validated

**Evidence**: Quickstart.md shows Tailwind config with Patriots colors, research.md section 9 defines theme customization

### Principle IV: Azure Cloud Compatibility
✅ **PASS** - Azure-native design validated
- **Database**: CosmosDB with partition key strategy per container (research.md section 2)
- **Image Storage**: Azure Blob Storage for profile pictures (research.md section 3)
- **Secrets**: Azure Key Vault for JWT private keys (research.md section 5)
- **Hosting**: Azure App Service (backend) + Azure Static Web Apps (frontend) (quickstart.md, plan.md)
- **Monitoring**: Application Insights (plan.md)
- **IaC**: Bicep templates defined (infrastructure/ directory in project structure)

**Evidence**: Data-model.md defines CosmosDB containers with partition keys, research.md documents Azure Blob Storage, OpenAPI spec references Azure blob URLs

### Principle V: Technology Stack Adherence
✅ **PASS** - All constitutional requirements satisfied
- **Frontend**: Vue 3 Composition API (`<script setup>`), TypeScript 5.x, Tailwind CSS ✅
- **Backend**: .NET Core 9 Minimal API ✅
- **Database**: Azure CosmosDB (containers: Users, Posts, Replies, Reactions) ✅
- **Auth**: JWT tokens (RS256, 24-hour expiration) ✅
- **Validation**: FluentValidation (corrected from initial plan) ✅
- **Testing**: xUnit + Shouldly (backend), Vitest (frontend) ✅
- **Editor**: Quill (mature, battle-tested, research decision) ✅
- **State Management**: Pinia (official Vue 3 store) ✅

**Evidence**: Research.md documents all technology choices, data-model.md uses TypeScript interfaces, OpenAPI spec defines REST API, quickstart.md shows .NET 9 commands

### New Considerations Post-Design

1. **Denormalization Trade-offs**: Data model includes `authorUsername` denormalized in Post/Reply entities
   - **Justification**: Avoids cross-partition queries on every post display, acceptable trade-off per specification's eventual consistency requirement
   - **Impact**: Must update all posts/replies if user changes username (rare operation)

2. **Partition Key Strategy**: Different partition keys per container
   - **Users**: `/id` (user lookup by ID)
   - **Posts**: `/id` (post lookup, enables feed query)
   - **Replies**: `/postId` (efficient threaded conversation loading)
   - **Reactions**: `/targetId` (efficient reaction count aggregation)
   - **Justification**: Optimizes for read patterns, avoids hot partitions

3. **Eventual Consistency**: Reaction counts updated asynchronously
   - **Justification**: Specification explicitly allows eventual consistency (clarification #1)
   - **Impact**: Brief delay before counts visible, acceptable per requirements

**GATE STATUS**: ✅ **ALL CHECKS PASSED POST-DESIGN** - Proceed to Phase 2 Task Breakdown

**No constitutional violations detected. Design decisions align with all 5 core principles.**
