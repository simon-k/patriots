# Patriots Social Platform 🏈

A social media platform for New England Patriots fans from Denmark, featuring user registration, authentication, threaded discussions with WYSIWYG editors, emoji reactions, and Patriots.com branding.

## Overview

Patriots Social enables fans to:
- **Register and authenticate** with email/username/password
- **Create formatted posts** up to 5,000 characters with WYSIWYG editor (bold, italic, links, lists)
- **Reply to posts** with up to 2,000 characters in threaded conversations
- **React with emojis** (like, love, celebrate, insightful)
- **View content publicly** (authentication only required for posting, replying, and reacting)
- **Upload profile pictures** with automatic resize to 400x400px

## Tech Stack

### Frontend
- **Vue 3** (Composition API with `<script setup>`)
- **TypeScript 5.x**
- **Tailwind CSS** (Patriots color theme)
- **Vite** (build tool)
- **Pinia** (state management)
- **Vue Router** (routing)
- **Quill** (WYSIWYG editor)
- **Vitest** (testing)

### Backend
- **.NET Core 9** (Minimal API)
- **Azure CosmosDB** (NoSQL database)
- **FluentValidation** (request validation)
- **BCrypt** (password hashing)
- **JWT** (RS256 authentication)
- **xUnit + Shouldly** (testing)

### Cloud Infrastructure
- **Azure Container Apps** (hosting)
- **Azure Blob Storage** (profile pictures)
- **Azure Key Vault** (secrets management)
- **Application Insights** (monitoring)

## Quick Start

**New to this project?** Start here: [Quickstart Guide](./specs/001-social-platform/quickstart.md)

The quickstart guide covers:
- Prerequisites (Node.js, .NET 9, Docker)
- Local development setup (CosmosDB emulator, backend, frontend)
- Project structure overview
- Development workflow
- Testing procedures
- Troubleshooting common issues

## Project Structure

```
patriots/
├── frontend/                # Vue 3 TypeScript frontend
├── backend/                 # .NET 9 backend
│   ├── src/
│   │   ├── PatriotsSocial.Api/           # API endpoints
│   │   ├── PatriotsSocial.Core/          # Business logic
│   │   └── PatriotsSocial.Infrastructure/  # External services
│   └── tests/              # Backend tests
├── infrastructure/          # Azure Bicep templates
├── tests/                   # Integration/E2E tests
└── specs/                   # Specifications and documentation
    └── 001-social-platform/
        ├── spec.md          # Feature requirements
        ├── plan.md          # Implementation plan
        ├── data-model.md    # Database schema
        ├── research.md      # Technology decisions
        ├── contracts/       # API contracts (OpenAPI)
        ├── quickstart.md    # Developer guide
        └── tasks.md         # Implementation tasks
```

## Documentation

- **[Feature Specification](./specs/001-social-platform/spec.md)** - User requirements and acceptance criteria
- **[Implementation Plan](./specs/001-social-platform/plan.md)** - Architecture and technical context
- **[Data Model](./specs/001-social-platform/data-model.md)** - CosmosDB schema and entities
- **[API Contracts](./specs/001-social-platform/contracts/api.openapi.yaml)** - OpenAPI specification
- **[Research Notes](./specs/001-social-platform/research.md)** - Technology decisions and rationale
- **[Tasks](./specs/001-social-platform/tasks.md)** - Implementation task breakdown
- **[Quickstart](./specs/001-social-platform/quickstart.md)** - Developer onboarding guide

## Constitutional Principles

This project adheres to strict constitutional principles:

1. **Clean Code & Maintainability** - SRP, DRY, clear naming, type safety
2. **Test Coverage (NON-NEGOTIABLE)** - 80% minimum coverage, TDD encouraged
3. **Responsive Design** - Mobile-first, 320px minimum, 44px touch targets
4. **Azure Cloud Compatibility** - Azure-native architecture
5. **Technology Stack Adherence** - Vue 3, .NET 9, CosmosDB, Tailwind CSS

See [Constitution](./.specify/memory/constitution.md) for full details.

## Patriots Branding

The platform uses the official Patriots color scheme:
- **Navy**: `#002244` (primary)
- **Red**: `#C60C30` (accent)
- **Silver**: `#B0B7BC` (secondary)

Tailwind classes:
- `bg-patriots-navy`
- `bg-patriots-red`
- `bg-patriots-silver`

## Development Commands

### Frontend
```bash
cd frontend
npm install           # Install dependencies
npm run dev           # Start dev server (http://localhost:5173)
npm run build         # Production build
npm run test          # Run tests
npm run lint          # Lint code
```

### Backend
```bash
cd backend
dotnet restore        # Restore packages
dotnet build          # Build solution
dotnet run            # Start API (https://localhost:5001)
dotnet test           # Run tests
dotnet format         # Format code
```

### Docker Deployment

```bash
# Build backend image
cd backend
docker build -t patriots-social-api:latest .

# Build frontend image
cd frontend
docker build -t patriots-social-web:latest .

# Run backend
docker run -p 8080:8080 \
  -e CosmosDb__ConnectionString="your-connection-string" \
  -e Azure__StorageConnectionString="your-storage-connection" \
  -e Jwt__Secret="your-jwt-secret" \
  patriots-social-api:latest

# Run frontend
docker run -p 80:80 patriots-social-web:latest

# Health checks
curl http://localhost:8080/api/health  # Backend health
curl http://localhost:80/health        # Frontend health
```

## Testing

### Backend Tests
- **Unit Tests**: xUnit + Shouldly
- **Coverage**: 90%+ for services, 100% for validators, 80%+ for endpoints
- **Run**: `cd backend && dotnet test`

### Frontend Tests
- **Unit/Component Tests**: Vitest + Vue Test Utils
- **Coverage**: 80%+ for components and composables
- **Run**: `cd frontend && npm run test`
- **UI Mode**: `cd frontend && npm run test:ui`

### End-to-End Tests
- **Framework**: Playwright
- **Coverage**: Critical user journeys (register → login → post → reply → react → logout)
- **Run**: `npm run test:e2e` (from repository root)
- **UI Mode**: `npm run test:e2e:ui`
- **Documentation**: See [E2E Tests README](./tests/e2e/README.md)

**E2E Test Suites**:
1. Authentication - Registration and login flows
2. Posts - Post creation and viewing with WYSIWYG editor
3. Replies - Threaded conversations
4. Reactions - Emoji reactions (like, love, celebrate, insightful)
5. Complete Journey - Full user journey integration test

**TDD Encouraged**: Write tests before implementation for all features.

## Feature Status

- [x] Phase 1: Setup - Project structure, Tailwind config, base components
- [x] Phase 2: Foundational - CosmosDB repositories, DTOs, base infrastructure
- [x] Phase 3: US1 - Authentication & User Management (Complete)
- [x] Phase 4: US2 - Posts with WYSIWYG Editor (Complete)
- [x] Phase 5: US3 - Threaded Replies (Complete)
- [x] Phase 6: US4 - Emoji Reactions (Complete)
- [x] Phase 7: US5 - Patriots Branding (Complete)
- [x] Phase 8: Polish - Production readiness (Complete)

**Current Progress**: 178 of 178 tasks complete (100%) ✅🎉

## User Stories

1. **✅ US1 - User Registration and Authentication** (P1 - MVP) - COMPLETE
   - Register with email, username, password
   - Login/logout with JWT authentication
   - View and edit profile (bio, profile picture)
   - Profile picture upload to Azure Blob Storage

2. **✅ US2 - Creating and Reading Posts** (P2) - COMPLETE
   - Public viewing of posts feed with pagination
   - Authenticated users can create formatted posts (up to 5,000 chars)
   - WYSIWYG editor with rich text support
   - Edit and delete own posts
   - HTML sanitization for security

3. **✅ US3 - Replying to Posts** (P3) - COMPLETE
   - Public viewing of threaded conversations
   - Authenticated users can reply (up to 2,000 chars)
   - Edit and delete own replies
   - Reply count tracking
   - Chronological threading (oldest first)

4. **✅ US4 - Emoji Reactions** (P4) - COMPLETE
   - Public viewing of reaction counts
   - Authenticated users can add/remove reactions
   - 4 reaction types: Like (👍), Love (❤️), Celebrate (🎉), Insightful (💡)
   - Toggle-based UX (click to add/remove)
   - Optimistic UI updates

5. **✅ US5 - Patriots-Themed Branding** (P5) - COMPLETE
   - Consistent Patriots colors across all pages
   - Responsive design (320px mobile to 1024px+ desktop)
   - Accessible touch targets (44x44px minimum)
   - Official Patriots color scheme (#002244 Navy, #C60C30 Red, #B0B7BC Silver)

## Performance Goals

- **Concurrent Users**: 100 without degradation
- **Page Load**: <3s mobile (4G), <2s desktop (broadband)
- **Reaction Updates**: Eventual consistency (visible on refresh)
- **Account Registration**: <90 seconds
- **Post Creation**: <2 minutes

## Contributing

1. Pick a task from [tasks.md](./specs/001-social-platform/tasks.md)
2. Create feature branch: `git checkout -b feature/US2-create-post`
3. Write tests first (TDD encouraged)
4. Implement feature
5. Verify tests pass and coverage meets requirements
6. Submit pull request

See [Quickstart Guide](./specs/001-social-platform/quickstart.md) for detailed workflow.

## License

MIT

---

**Go Pats! 🏈**
