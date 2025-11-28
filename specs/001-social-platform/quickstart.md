# Quickstart: Patriots Social Platform

**Last Updated**: 2025-11-28  
**For**: New developers joining the project
**Status**: All User Stories Complete + Password Reset ✅

## Overview

Patriots Social is a social media platform for New England Patriots fans, built with Vue 3 frontend and .NET Core 9 backend, deployed to Azure.

**Tech Stack Summary**:
- **Frontend**: Vue 3 + TypeScript + Tailwind CSS + Vite
- **Backend**: .NET Core 9 Minimal API + CosmosDB
- **Cloud**: Azure (Container Apps, Blob Storage, CosmosDB)
- **Testing**: Vitest (frontend), xUnit + Shouldly (backend)

## Prerequisites

### Required Software

1. **Node.js 20+ and npm** ([Download](https://nodejs.org/))
   ```bash
   node --version  # Should be v20.x or higher
   npm --version   # Should be 10.x or higher
   ```

2. **.NET 9 SDK** ([Download](https://dotnet.microsoft.com/download/dotnet/9.0))
   ```bash
   dotnet --version  # Should be 9.0.x
   ```

3. **Git** ([Download](https://git-scm.com/))
   ```bash
   git --version
   ```

4. **Azure CLI** (for deployment) ([Download](https://learn.microsoft.com/en-us/cli/azure/install-azure-cli))
   ```bash
   az --version
   ```

5. **Code Editor**: VS Code recommended with extensions:
   - Vue - Official (Vue Language Features)
   - C# Dev Kit
   - Tailwind CSS IntelliSense
   - Azure Tools
   - REST Client (for testing API)

### Optional Tools

- **Docker Desktop** (for running CosmosDB Emulator locally)
- **Postman** or **Insomnia** (API testing alternative to REST Client)

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd patriots
```

### 2. Set Up Backend (.NET Core)

Navigate to backend directory:
```bash
cd backend
```

Install dependencies (restore NuGet packages):
```bash
dotnet restore
```

#### Configure Local Secrets

Create `src/PatriotsSocial.Api/appsettings.Development.json` (not committed to Git):
```json
{
  "ConnectionStrings": {
    "CosmosDB": "AccountEndpoint=https://localhost:8081/;AccountKey=C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw==",
    "AzureBlobStorage": "UseDevelopmentStorage=true"
  },
  "CosmosDb": {
    "DatabaseName": "PatriotsSocial"
  },
  "Jwt": {
    "SecretKey": "your-local-dev-secret-key-min-32-chars-CHANGEME",
    "Issuer": "https://localhost:7203",
    "Audience": "https://localhost:5173",
    "ExpirationHours": 24
  },
  "AzureBlobStorage": {
    "ContainerName": "profile-images"
  },
  "Frontend": {
    "Url": "https://localhost:5173"
  }
}
```

**Note**: The CosmosDB connection string above is for the **CosmosDB Emulator** (default key).

#### Run CosmosDB Emulator

**Option 1 - Docker** (recommended):
```bash
docker pull mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator
docker run -p 8081:8081 -p 10251:10251 -p 10252:10252 -p 10253:10253 -p 10254:10254 \
  -e AZURE_COSMOS_EMULATOR_PARTITION_COUNT=10 \
  -e AZURE_COSMOS_EMULATOR_ENABLE_DATA_PERSISTENCE=false \
  mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator
```

**Option 2 - Windows Installer**:
Download from [Microsoft Docs](https://learn.microsoft.com/en-us/azure/cosmos-db/local-emulator)

Verify emulator is running: Visit https://localhost:8081/_explorer/index.html

#### Run Backend

Navigate to the API project:
```bash
cd src/PatriotsSocial.Api
```

Start the API:
```bash
dotnet run
```

Backend should now be running at:
- HTTPS: `https://localhost:7203`
- HTTP: `http://localhost:5002`
- Swagger UI: `https://localhost:7203/swagger`

Test health check:
```bash
curl http://localhost:5002/api/health
```

### 3. Set Up Frontend (Vue 3)

Open a **new terminal** and navigate to frontend:
```bash
cd frontend
```

Install dependencies:
```bash
npm install
```

#### Configure Environment

Create `.env.local` (not committed to Git):
```env
VITE_API_BASE_URL=https://localhost:7203
```

#### Run Frontend Development Server

```bash
npm run dev
```

Frontend should now be running at: `http://localhost:5173`

Open your browser and navigate to `http://localhost:5173`

### 4. Verify Setup

1. **Frontend loads**: You should see the Patriots-themed homepage at `http://localhost:5173`
2. **Backend health check**: Visit `http://localhost:5002/api/health` (should return `{"status":"healthy","timestamp":"..."}")
3. **Swagger docs**: Open `https://localhost:7203/swagger` to see API documentation
4. **Can register**: 
   - Navigate to `/register`
   - Create account with username, email, password
   - Should redirect to profile page after successful registration
5. **Can login**: 
   - Navigate to `/login`
   - Authenticate with credentials
   - Should redirect to profile page
6. **Can reset password**:
   - Click "Forgot password?" on login page
   - Enter email address
   - Receive confirmation message
   - (With email service configured: receive reset link via email)
7. **Can view profile**: 
   - Visit `/profile` (must be logged in)
   - See user information, edit profile, upload profile picture
8. **Can logout**: Click logout button, should redirect to login
9. **Backend responds**: Check browser DevTools Network tab for API calls to `/api/auth/*` and `/api/users/*`

## Project Structure

```
patriots/
├── frontend/                    # Vue 3 frontend
│   ├── src/
│   │   ├── components/         # Reusable Vue components
│   │   ├── views/              # Page components (Home, Login, etc.)
│   │   ├── stores/             # Pinia state management
│   │   ├── composables/        # Vue composables (hooks)
│   │   ├── services/           # API service layer
│   │   ├── types/              # TypeScript type definitions
│   │   └── assets/             # Static assets (images, styles)
│   ├── tests/                  # Vitest tests
│   ├── tailwind.config.js      # Tailwind configuration
│   ├── vite.config.ts          # Vite configuration
│   └── package.json
│
├── backend/                     # .NET Core 9 backend
│   ├── src/
│   │   ├── PatriotsSocial.Api/        # Web API layer
│   │   │   ├── Controllers/           # MVC Controllers
│   │   │   ├── Models/                # DTOs (Auth, User, etc.)
│   │   │   ├── Validators/            # FluentValidation validators
│   │   │   ├── Filters/               # Global exception filter
│   │   │   ├── Program.cs             # Application entry point
│   │   │   └── appsettings.json       # Configuration (non-secrets)
│   │   ├── PatriotsSocial.Core/       # Business logic layer
│   │   │   ├── Entities/              # Domain entities (User, Session, etc.)
│   │   │   ├── Repositories/          # Repository interfaces
│   │   │   ├── Services/              # Service interfaces & implementations
│   │   │   └── Common/                # Constants, utilities
│   │   └── PatriotsSocial.Infrastructure/  # Infrastructure layer
│   │       ├── CosmosDb/              # CosmosDB repositories
│   │       ├── Auth/                  # JWT token service
│   │       └── BlobStorage/           # Azure Blob Storage
│   └── tests/
│       ├── PatriotsSocial.Api.Tests/
│       └── PatriotsSocial.Core.Tests/
│
├── tests/                       # Backend tests
│   ├── unit/                   # Unit tests (xUnit)
│   └── integration/            # Integration tests (Testcontainers)
│
├── infrastructure/              # Azure Bicep templates
│   ├── main.bicep              # Main infrastructure template
│   ├── modules/                # Reusable Bicep modules
│   └── parameters/             # Environment-specific parameters
│
└── specs/                       # Specifications and documentation
    └── 001-social-platform/
        ├── spec.md             # Feature specification
        ├── plan.md             # Implementation plan
        ├── data-model.md       # Data model design
        ├── research.md         # Technology research
        └── contracts/          # API contracts
```

## Common Development Tasks

### Running Tests

**Frontend tests**:
```bash
cd frontend
npm run test        # Run once
npm run test:watch  # Watch mode
npm run test:ui     # Vitest UI
```

**Backend tests**:
```bash
cd backend
dotnet test                    # All tests
dotnet test --filter "FullyQualifiedName~Unit"  # Unit tests only
dotnet test --collect:"XPlat Code Coverage"     # With coverage
```

### Code Quality

**Frontend linting**:
```bash
cd frontend
npm run lint        # Check for issues
npm run lint:fix    # Auto-fix issues
```

**Backend formatting**:
```bash
cd backend
dotnet format       # Format code
```

### Database Management

**View CosmosDB data** (while emulator running):
- Open: https://localhost:8081/_explorer/index.html
- Navigate to your database → containers → browse items

**Reset local database**:
Stop CosmosDB emulator, delete data folder, restart.

### Building for Production

**Frontend build**:
```bash
cd frontend
npm run build       # Output to dist/
npm run preview     # Preview production build locally
```

**Backend build**:
```bash
cd backend
dotnet publish -c Release -o ./publish
```

## Development Workflow

1. **Pick a task** from `specs/001-social-platform/tasks.md` (once created)
2. **Create a feature branch**:
   ```bash
   git checkout -b feature/US2-create-post
   ```
3. **Write tests first** (TDD encouraged):
   - Backend: Create test in `tests/unit/` or `tests/integration/`
   - Frontend: Create test in `frontend/tests/`
4. **Implement feature**
5. **Verify tests pass**:
   ```bash
   npm run test      # Frontend
   dotnet test       # Backend
   ```
6. **Check code coverage** (must be 80%+):
   ```bash
   npm run test:coverage           # Frontend
   dotnet test --collect:"XPlat Code Coverage"  # Backend
   ```
7. **Commit and push**:
   ```bash
   git add .
   git commit -m "feat(US2): Add create post functionality"
   git push origin feature/US2-create-post
   ```
8. **Create Pull Request**
9. **Ensure CI passes** (tests, linting, coverage)
10. **Request code review**

## Troubleshooting

### Frontend Issues

**Problem**: "Cannot connect to API"
- **Solution**: Verify backend is running at `https://localhost:7203` or `http://localhost:5002`
- Check `.env.local` has correct `VITE_API_BASE_URL`
- Check browser console for CORS errors

**Problem**: Tailwind styles not applying
- **Solution**: Restart Vite dev server (`Ctrl+C`, then `npm run dev`)
- Verify `tailwind.config.js` is correct

### Backend Issues

**Problem**: "Unable to connect to CosmosDB"
- **Solution**: Verify CosmosDB emulator is running (Docker container or Windows app)
- Check `appsettings.Development.json` connection string
- Try accessing https://localhost:8081/_explorer/index.html

**Problem**: "JWT validation failed"
- **Solution**: Check `Jwt:SecretKey` in `appsettings.Development.json` is at least 32 characters
- Verify token expiration (24 hours from issue)
- Clear browser localStorage and re-login

**Problem**: NuGet restore fails
- **Solution**: Clear NuGet cache:
  ```bash
  dotnet nuget locals all --clear
  dotnet restore
  ```

### General Issues

**Problem**: Port already in use
- **Solution**: Kill process using port:
  ```bash
  # macOS/Linux
  lsof -ti:5001 | xargs kill -9
  lsof -ti:5173 | xargs kill -9
  
  # Windows
  netstat -ano | findstr :5001
  taskkill /PID <PID> /F
  ```

## Key Configuration Files

| File | Purpose |
|------|---------|
| `frontend/.env.local` | Frontend environment variables (local) |
| `backend/src/PatriotsSocial.Api/appsettings.Development.json` | Backend secrets (local, not committed) |
| `backend/src/PatriotsSocial.Api/appsettings.json` | Backend configuration (committed) |
| `frontend/tailwind.config.js` | Tailwind CSS customization (Patriots colors) |
| `frontend/vite.config.ts` | Vite build configuration |
| `backend/src/PatriotsSocial.Api/Program.cs` | .NET application configuration |

## Patriots Branding Colors

Use these Tailwind classes for consistent branding:

```html
<!-- Navy background -->
<div class="bg-patriots-navy">

<!-- Red accent -->
<button class="bg-patriots-red hover:bg-patriots-red/90">

<!-- Silver text -->
<p class="text-patriots-silver">
```

Hex values:
- **Navy**: `#002244`
- **Red**: `#C60C30`
- **Silver**: `#B0B7BC`

## Current Implementation Status

### ✅ Completed (Phase 1-5 + Partial Phase 8)

**Phase 1: Project Setup (T001-T010)**
- .NET 9 solution with 3 projects (Api, Core, Infrastructure)
- Vue 3 frontend with TypeScript, Vite, Tailwind CSS
- Testing infrastructure (xUnit, Vitest)
- Configuration files and project structure

**Phase 2: Foundation (T011-T040)**
- CosmosDB configuration and base repositories
- JWT authentication infrastructure
- Global exception handling
- CORS configuration
- Vue Router with navigation guards
- Pinia state management
- Reusable UI components (AppButton, AppInput, AppModal, LoadingSpinner)
- TypeScript type definitions

**Phase 3: User Story 1 - Authentication (T041-T076)** ✅
- ✅ User and Session entities
- ✅ User repository with CosmosDB
- ✅ Authentication service with BCrypt password hashing
- ✅ User service with profile management
- ✅ Image service with Azure Blob Storage (400x400px resize)
- ✅ DTOs and FluentValidation validators
- ✅ Auth endpoints: register, login
- ✅ User endpoints: get profile, update profile, delete account, upload profile picture
- ✅ Frontend auth services
- ✅ Login and Register forms
- ✅ Profile page with edit and picture upload
- ✅ Password reset functionality (forgot password + reset with token)
- ✅ All routes configured

**Phase 4: User Story 2 - Creating and Reading Posts (T077-T104)** ✅
- ✅ Post and ReactionCounts entities
- ✅ Post repository with CosmosDB
- ✅ Post service with HTML sanitization (Ganss.Xss)
- ✅ Post DTOs and FluentValidation validators
- ✅ Post endpoints: GET /api/posts (pagination), POST, GET /api/posts/{postId}, PATCH, DELETE
- ✅ Quill WYSIWYG editor integration (@vueup/vue-quill)
- ✅ WysiwygEditor component with character count (5000 max)
- ✅ PostCreate component with authentication check
- ✅ PostItem component with author info, edit/delete
- ✅ PostList component with infinite scroll
- ✅ HomeView with post feed
- ✅ PostDetailView for single posts
- ✅ All routes configured

**Phase 5: User Story 3 - Replying to Posts (T105-T125)** ✅
- ✅ Reply entity with CosmosDB
- ✅ Reply repository with partition key /postId
- ✅ Reply service with HTML sanitization and replyCount increment
- ✅ Reply DTOs and FluentValidation validators (1-2000 chars)
- ✅ Reply endpoints: GET /api/posts/{postId}/replies, POST, PATCH, DELETE
- ✅ replyService and useReplies composable
- ✅ ReplyCreate component with 2000 char limit
- ✅ ReplyItem component with author info, edit/delete
- ✅ ReplyList component sorted by date (oldest first)
- ✅ PostDetailView integrated with reply functionality
- ✅ "Login to reply" conditional rendering

### ✅ User Story 4 - Reactions (T126-T145) - COMPLETE

**Completed Features:**
- ✅ Reaction entity with ReactionType enum (Like, Love, Celebrate, Insightful)
- ✅ Toggle-based reaction system (click same = remove, click different = change)
- ✅ Reaction CRUD endpoints for posts and replies
- ✅ ReactionPicker component with 4 emoji buttons
- ✅ ReactionCounts component to display grouped counts
- ✅ Optimistic UI updates in useReactions composable
- ✅ "Login to react" conditional rendering
- ✅ Eventual consistency for reaction count updates

### ✅ User Story 5 - Patriots Branding (T146-T157) - COMPLETE

**Completed Features:**
- ✅ Patriots color scheme verified (#002244 Navy, #C60C30 Red, #B0B7BC Silver)
- ✅ AppButton using Patriots colors (primary=red, secondary=navy)
- ✅ AppInput with Patriots focus states and validation
- ✅ App.vue header with navy background and Patriots branding
- ✅ LoginForm and RegisterForm with Patriots colors
- ✅ PostItem and ReplyItem with Patriots borders and hover states
- ✅ ReactionPicker with Patriots-themed active states
- ✅ Responsive breakpoints verified (mobile/tablet/desktop)
- ✅ Touch targets minimum 44x44px on mobile viewports

### ✅ Phase 8 - Polish & Production Readiness (Partial) - IN PROGRESS

**Completed Features:**
- ✅ Health check endpoint (GET /api/health)
- ✅ Password reset workflow (IEmailService, AzureEmailService, forgot-password/reset-password endpoints)
- ✅ Password reset form with two-step flow (request → reset)
- ✅ "Forgot password?" link on login page
- ✅ Backend Dockerfile with multi-stage build
- ✅ Frontend Dockerfile with nginx and security headers
- ✅ README.md updated with architecture and deployment
- ✅ Accessibility improvements (ARIA labels, skip links, semantic HTML)
- ✅ Performance optimization (lazy routes, code splitting)
- ✅ Security hardening (CSP headers, HTML sanitization)
- ✅ Code review completed (DRY principles, Patriots branding)
- ✅ .prettierignore file created for frontend
- ✅ Pagination fully implemented (limit 1-100, continuation tokens, XML docs)
- ✅ Rate limiting middleware (.NET 9 built-in rate limiter with multiple policies)

**Remaining Tasks:**
- ⏳ Azure Bicep templates (T166)
- ⏳ CI/CD workflows (T167-T168)
- ⏳ Quickstart validation (T172)
- ⏳ Documentation (JSDoc/XML comments) (T177)
- ⏳ End-to-end testing (T178)

### 🚧 Next: Complete Phase 8 Polish Tasks

**Upcoming Features:**
- Password reset email workflow
- Rate limiting and spam prevention
- Azure infrastructure templates
- Automated CI/CD pipelines
- Comprehensive documentation
- End-to-end testing

## Next Steps

1. **Read the specification**: `specs/001-social-platform/spec.md`
2. **Review data model**: `specs/001-social-platform/data-model.md`
3. **Review tasks**: `specs/001-social-platform/tasks.md`
4. **Explore API contract**: `specs/001-social-platform/contracts/api.openapi.yaml`
5. **Check constitution**: `.specify/memory/constitution.md` (project principles)
6. **Start building**: Pick a task from Phase 8 and follow the development workflow above

## Getting Help

- **Constitution**: `.specify/memory/constitution.md` - Project principles and standards
- **Specification**: `specs/001-social-platform/spec.md` - Feature requirements
- **API Docs**: `specs/001-social-platform/contracts/api.openapi.yaml` - Endpoint reference
- **Research Notes**: `specs/001-social-platform/research.md` - Technology decisions

## Useful Commands Cheat Sheet

```bash
# Frontend
npm install                 # Install dependencies
npm run dev                 # Start dev server
npm run build               # Production build
npm run test                # Run tests
npm run lint                # Lint code

# Backend
dotnet restore              # Restore packages
dotnet run                  # Start API
dotnet test                 # Run tests
dotnet build                # Build project
dotnet format               # Format code

# Docker
docker ps                   # List running containers
docker logs <container-id>  # View container logs
docker stop <container-id>  # Stop container

# Git
git status                  # Check changes
git checkout -b <branch>    # Create branch
git add .                   # Stage changes
git commit -m "<message>"   # Commit changes
git push origin <branch>    # Push to remote
```

---

**Welcome to Patriots Social development! Go Pats! 🏈**
