# Quickstart: Patriots Social Platform

**Last Updated**: 2025-11-25  
**For**: New developers joining the project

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

Create `appsettings.Development.json` (not committed to Git):
```json
{
  "ConnectionStrings": {
    "CosmosDB": "AccountEndpoint=https://localhost:8081/;AccountKey=C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw=="
  },
  "Jwt": {
    "SecretKey": "your-local-dev-secret-key-min-32-chars",
    "Issuer": "https://localhost:5001",
    "Audience": "https://localhost:5173"
  },
  "AzureStorage": {
    "ConnectionString": "UseDevelopmentStorage=true"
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

Start the API:
```bash
dotnet run
```

Backend should now be running at:
- HTTPS: `https://localhost:5001`
- HTTP: `http://localhost:5000`

Test health check:
```bash
curl https://localhost:5001/health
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
VITE_API_BASE_URL=https://localhost:5001
```

#### Run Frontend Development Server

```bash
npm run dev
```

Frontend should now be running at: `http://localhost:5173`

Open your browser and navigate to `http://localhost:5173`

### 4. Verify Setup

1. **Frontend loads**: You should see the Patriots-themed homepage
2. **Can register**: Create a test account
3. **Can login**: Authenticate with test account
4. **Can create post**: Write a test post
5. **Backend responds**: Check browser DevTools Network tab for API calls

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
│   ├── Api/                    # API endpoints (Minimal API)
│   ├── Services/               # Business logic services
│   ├── Repositories/           # Data access layer
│   ├── Models/                 # Domain models
│   ├── DTOs/                   # Data Transfer Objects
│   ├── Validators/             # FluentValidation validators
│   ├── Middleware/             # Custom middleware
│   ├── Program.cs              # Application entry point
│   └── appsettings.json        # Configuration (non-secrets)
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
- **Solution**: Verify backend is running at `https://localhost:5001`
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
| `backend/appsettings.Development.json` | Backend secrets (local, not committed) |
| `backend/appsettings.json` | Backend configuration (committed) |
| `tailwind.config.js` | Tailwind CSS customization (Patriots colors) |
| `vite.config.ts` | Vite build configuration |
| `backend/Program.cs` | .NET application configuration |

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

## Next Steps

1. **Read the specification**: `specs/001-social-platform/spec.md`
2. **Review data model**: `specs/001-social-platform/data-model.md`
3. **Explore API contract**: `specs/001-social-platform/contracts/api.openapi.yaml`
4. **Check constitution**: `.specify/memory/constitution.md` (project principles)
5. **Start building**: Pick a task and follow the development workflow above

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
