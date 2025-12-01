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

### Testing Docker Containers Locally

Before deploying to Azure, you can test your Docker containers locally to ensure they work correctly.

#### Build and Run Backend Container Locally

**Navigate to backend directory:**
```bash
cd backend
```

**Build the Docker image:**
```bash
docker build -t patriots-social-backend:local -f Dockerfile .
```

**Run the container:**
```bash
docker run -d \
  --name patriots-backend-test \
  -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Development \
  -e ConnectionStrings__CosmosDB="<your-cosmosdb-connection-string>" \
  -e Jwt__SecretKey="<your-jwt-secret-min-32-chars>" \
  -e Jwt__Issuer="http://localhost:8080" \
  -e Jwt__Audience="http://localhost:5173" \
  -e Frontend__Url="http://localhost:5173" \
  patriots-social-backend:local
```

**Test the container:**
```bash
# Check if container is running
docker ps

# View logs
docker logs patriots-backend-test

# Test health endpoint
curl http://localhost:8080/health

# Follow logs in real-time
docker logs -f patriots-backend-test
```

**Stop and remove container:**
```bash
docker stop patriots-backend-test
docker rm patriots-backend-test
```

#### Build and Run Frontend Container Locally

**Navigate to frontend directory:**
```bash
cd frontend
```

**Build the Docker image:**
```bash
docker build \
  --build-arg VITE_API_BASE_URL=http://localhost:8080 \
  -t patriots-social-frontend:local \
  -f Dockerfile .
```

**Run the container:**
```bash
docker run -d \
  --name patriots-frontend-test \
  -p 8081:80 \
  patriots-social-frontend:local
```

**Test the container:**
```bash
# Check if container is running
docker ps

# View logs
docker logs patriots-frontend-test

# Open in browser
open http://localhost:8081
```

**Stop and remove container:**
```bash
docker stop patriots-frontend-test
docker rm patriots-frontend-test
```

#### Run Both Containers Together with Docker Compose

Create a `docker-compose.yml` in the repository root:

```yaml
version: '3.8'

services:
  backend:
    build:
      context: ./backend
      dockerfile: Dockerfile
    ports:
      - "8080:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__CosmosDB=${COSMOSDB_CONNECTION_STRING}
      - Jwt__SecretKey=${JWT_SECRET_KEY}
      - Jwt__Issuer=http://localhost:8080
      - Jwt__Audience=http://localhost:5173
      - Frontend__Url=http://localhost:8081
    networks:
      - patriots-network

  frontend:
    build:
      context: ./frontend
      dockerfile: Dockerfile
      args:
        - VITE_API_BASE_URL=http://localhost:8080
    ports:
      - "8081:80"
    depends_on:
      - backend
    networks:
      - patriots-network

networks:
  patriots-network:
    driver: bridge
```

**Create a `.env` file in the repository root:**
```bash
COSMOSDB_CONNECTION_STRING=AccountEndpoint=https://localhost:8081/;AccountKey=C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw==
JWT_SECRET_KEY=your-local-dev-secret-key-min-32-chars-CHANGEME
```

**Run both containers:**
```bash
# Start all services
docker-compose up -d

# View logs
docker-compose logs -f

# Stop all services
docker-compose down
```

**Access the application:**
- Frontend: http://localhost:8081
- Backend API: http://localhost:8080
- Backend Health: http://localhost:8080/health
- Backend Swagger: http://localhost:8080/swagger

**Troubleshooting Docker Containers:**

**Issue: Container exits immediately**
```bash
# Check exit reason
docker logs patriots-backend-test

# Run interactively to see errors
docker run -it --rm patriots-social-backend:local
```

**Issue: Can't connect to CosmosDB from container**
```bash
# On macOS/Linux, use host.docker.internal instead of localhost
-e ConnectionStrings__CosmosDB="AccountEndpoint=https://host.docker.internal:8081/;AccountKey=..."
```

**Issue: Frontend can't reach backend**
```bash
# Make sure CORS is configured correctly in backend
# Check frontend is using correct API URL
docker exec patriots-frontend-test cat /usr/share/nginx/html/index.html
```

## Deploying to Azure

This section covers deploying the Patriots Social Platform to Azure using the provided Bicep infrastructure templates.

### Prerequisites for Deployment

1. **Azure CLI** installed and authenticated
2. **Azure subscription** with appropriate permissions
3. **Docker** for building container images
4. **Azure Container Registry** (ACR) for hosting images (optional for dev, required for prod)

### Step 1: Prepare Azure Environment

#### Login to Azure

```bash
# Login to Azure
az login

# Set your subscription
az account set --subscription "<your-subscription-id>"

# Verify current subscription
az account show
```

#### Create Resource Groups

```bash
# Development environment
az group create \
  --name rg-patriots-social-dev \
  --location swedencentral

# Production environment (when ready)
az group create \
  --name rg-patriots-social-prod \
  --location swedencentral
```

### Step 2: Generate Secrets

Generate a secure JWT secret key (minimum 32 characters):

```bash
# macOS/Linux
openssl rand -base64 32

# Windows PowerShell
[Convert]::ToBase64String((1..32 | ForEach-Object { Get-Random -Minimum 0 -Maximum 256 }))
```

**Save this value securely** - you'll need it for deployment.

### Step 3: Build and Push Container Images

#### Option A: Use Default Images (Quick Start)

For initial testing, the Bicep templates use default Microsoft sample images. Skip to Step 4.

#### Option B: Build Custom Images (Recommended for Production)

**Set up Azure Container Registry:**

```bash
# Create ACR
az acr create \
  --resource-group rg-patriots-social-dev \
  --name patriotssocialacr \
  --sku Basic

# Login to ACR
az acr login --name patriotssocialacr
```

**Build and push backend image:**

```bash
cd backend

# Build image
docker build -t patriots-social-backend:latest -f Dockerfile .

# Tag for ACR
docker tag patriots-social-backend:latest \
  patriotssocialacr.azurecr.io/patriots-social-backend:latest

# Push to ACR
docker push patriotssocialacr.azurecr.io/patriots-social-backend:latest
```

**Build and push frontend image:**

```bash
cd ../frontend

# Build image (with production API URL as build arg)
docker build \
  --build-arg VITE_API_BASE_URL=https://patriots-social-backend-dev.azurecontainerapps.io \
  -t patriots-social-frontend:latest \
  -f Dockerfile .

# Tag for ACR
docker tag patriots-social-frontend:latest \
  patriotssocialacr.azurecr.io/patriots-social-frontend:latest

# Push to ACR
docker push patriotssocialacr.azurecr.io/patriots-social-frontend:latest
```

### Step 4: Deploy Infrastructure

Navigate to infrastructure directory:

```bash
cd infrastructure/bicep
```

#### Deploy Development Environment

```bash
# Deploy with inline parameters (quick start)
az deployment group create \
  --resource-group rg-patriots-social-dev \
  --template-file main.bicep \
  --parameters environment=dev \
               projectName=patriots-social \
               jwtSecretKey="<your-jwt-secret-from-step-2>" \
               backendImage="mcr.microsoft.com/dotnet/samples:aspnetapp" \
               frontendImage="nginx:alpine"
```

**Or use parameter file:**

1. Edit `main.parameters.dev.json` to update values
2. Deploy:

```bash
az deployment group create \
  --resource-group rg-patriots-social-dev \
  --template-file main.bicep \
  --parameters main.parameters.dev.json \
  --parameters jwtSecretKey="<your-jwt-secret>"
```

**Deployment takes approximately 10-15 minutes.**

### Step 5: Retrieve Deployment Information

After successful deployment, get the output values:

```bash
az deployment group show \
  --resource-group rg-patriots-social-dev \
  --name main \
  --query properties.outputs
```

Key outputs you'll receive:
- `backendUrl` - Your backend API endpoint
- `frontendUrl` - Your frontend application URL
- `cosmosDbConnectionString` - CosmosDB connection string
- `storageConnectionString` - Blob storage connection string
- `keyVaultName` - Key Vault name

**Save these values!** You'll need them for configuration and monitoring.

### Step 6: Update Container Apps with Your Images

If you built custom images in Step 3, you need to grant the Container Apps access to pull from ACR:

**Step 6.1: Enable Managed Identity on Container Apps**

First, enable system-assigned managed identity on both container apps:

```bash
# Enable managed identity on backend container app
az containerapp identity assign \
  --name patriots-social-backend-dev \
  --resource-group rg-patriots-social-dev \
  --system-assigned

# Enable managed identity on frontend container app
az containerapp identity assign \
  --name patriots-social-frontend-dev \
  --resource-group rg-patriots-social-dev \
  --system-assigned
```

**Step 6.2: Grant ACR Pull Access**

Now retrieve the managed identity principal IDs and grant ACR access:

```bash
# Get the Container App's managed identity principal ID
BACKEND_PRINCIPAL_ID=$(az containerapp identity show \
  --name patriots-social-backend-dev \
  --resource-group rg-patriots-social-dev \
  --query principalId -o tsv)

FRONTEND_PRINCIPAL_ID=$(az containerapp identity show \
  --name patriots-social-frontend-dev \
  --resource-group rg-patriots-social-dev \
  --query principalId -o tsv)

# Verify the IDs are set (should see GUIDs)
echo "Backend Principal ID: $BACKEND_PRINCIPAL_ID"
echo "Frontend Principal ID: $FRONTEND_PRINCIPAL_ID"

# Get ACR resource ID
ACR_ID=$(az acr show \
  --name patriotssocialacr \
  --resource-group rg-patriots-social-dev \
  --query id -o tsv)

echo "ACR ID: $ACR_ID"

# Assign AcrPull role to backend container app
az role assignment create \
  --assignee $BACKEND_PRINCIPAL_ID \
  --role AcrPull \
  --scope $ACR_ID

# Assign AcrPull role to frontend container app
az role assignment create \
  --assignee $FRONTEND_PRINCIPAL_ID \
  --role AcrPull \
  --scope $ACR_ID

# Wait a moment for role assignments to propagate
echo "Waiting 30 seconds for role assignments to propagate..."
sleep 30
```

**Step 6.3: Update Container Apps with Custom Images**

Now update the container apps with your custom images:

```bash
# Update backend container app
az containerapp update \
  --name patriots-social-backend-dev \
  --resource-group rg-patriots-social-dev \
  --image patriotssocialacr.azurecr.io/patriots-social-backend:latest

# Update frontend container app
az containerapp update \
  --name patriots-social-frontend-dev \
  --resource-group rg-patriots-social-dev \
  --image patriotssocialacr.azurecr.io/patriots-social-frontend:latest
```

**Note**: The image names should match what you pushed to ACR. If you're getting "repository not found" errors, verify the exact image name with:

```bash
az acr repository list --name patriotssocialacr --output table
```

### Step 7: Verify Deployment

**Check backend health:**

```bash
# Get backend URL from outputs
BACKEND_URL=$(az deployment group show \
  --resource-group rg-patriots-social-dev \
  --name main \
  --query properties.outputs.backendUrl.value -o tsv)

# Test health endpoint
curl $BACKEND_URL/health
```

**Visit frontend:**

```bash
# Get frontend URL
FRONTEND_URL=$(az deployment group show \
  --resource-group rg-patriots-social-dev \
  --name main \
  --query properties.outputs.frontendUrl.value -o tsv)

echo "Frontend: $FRONTEND_URL"
```

Open the frontend URL in your browser and verify the application loads.

### Monitoring Deployed Application

**View container logs:**

```bash
# Backend logs
az containerapp logs show \
  --name patriots-social-backend-dev \
  --resource-group rg-patriots-social-dev \
  --follow

# Frontend logs
az containerapp logs show \
  --name patriots-social-frontend-dev \
  --resource-group rg-patriots-social-dev \
  --follow
```

**Check Application Insights:**

```bash
# Get instrumentation key
az monitor app-insights component show \
  --app patriots-social-insights-dev \
  --resource-group rg-patriots-social-dev \
  --query instrumentationKey -o tsv
```

Visit Azure Portal → Application Insights to view metrics, logs, and performance data.

### Scaling Your Application

**Manual scaling:**

```bash
# Scale backend
az containerapp update \
  --name patriots-social-backend-dev \
  --resource-group rg-patriots-social-dev \
  --min-replicas 2 \
  --max-replicas 10

# Scale frontend
az containerapp update \
  --name patriots-social-frontend-dev \
  --resource-group rg-patriots-social-dev \
  --min-replicas 1 \
  --max-replicas 5
```

Auto-scaling is already configured based on HTTP requests (100 concurrent requests per replica).

### Updating Your Application

**After making code changes:**

1. Build new images with version tags:
   ```bash
   docker build -t patriotssocialacr.azurecr.io/patriots-social-backend:v1.1.0 .
   docker push patriotssocialacr.azurecr.io/patriots-social-backend:v1.1.0
   ```

2. Update container app:
   ```bash
   az containerapp update \
     --name patriots-social-backend-dev \
     --resource-group rg-patriots-social-dev \
     --image patriotssocialacr.azurecr.io/patriots-social-backend:v1.1.0
   ```

### Managing Secrets

**Store additional secrets in Key Vault:**

```bash
# Get Key Vault name from deployment outputs
KV_NAME=$(az deployment group show \
  --resource-group rg-patriots-social-dev \
  --name main \
  --query properties.outputs.keyVaultName.value -o tsv)

# Add a secret
az keyvault secret set \
  --vault-name $KV_NAME \
  --name EmailServiceApiKey \
  --value "<your-email-api-key>"

# List all secrets
az keyvault secret list --vault-name $KV_NAME
```

### Cost Management

**View estimated costs:**

```bash
# Check resource group costs
az consumption usage list \
  --resource-group rg-patriots-social-dev \
  --start-date 2025-11-01 \
  --end-date 2025-11-30
```

**Cost optimization tips:**
- **Development**: Container Apps scale to zero when not in use
- **CosmosDB**: Uses serverless tier (pay per request)
- **Storage**: Standard LRS for local redundancy
- **Estimated dev cost**: $10-50/month (depending on usage)

### Cleanup Resources

**⚠️ WARNING: This deletes everything!**

```bash
# Delete entire resource group
az group delete \
  --name rg-patriots-social-dev \
  --yes \
  --no-wait
```

**Delete specific resources only:**

```bash
# Delete just the container apps
az containerapp delete \
  --name patriots-social-backend-dev \
  --resource-group rg-patriots-social-dev \
  --yes

az containerapp delete \
  --name patriots-social-frontend-dev \
  --resource-group rg-patriots-social-dev \
  --yes
```

### Production Deployment Checklist

Before deploying to production:

- [ ] Use custom domain names
- [ ] Enable HTTPS with valid SSL certificates
- [ ] Configure production secrets in Key Vault
- [ ] Enable zone redundancy (included in prod templates)
- [ ] Set up Azure Front Door or Application Gateway
- [ ] Configure backup retention policies
- [ ] Enable Azure Defender for Cloud
- [ ] Set up monitoring alerts
- [ ] Configure log retention (90 days for prod)
- [ ] Test disaster recovery procedures
- [ ] Document rollback procedures
- [ ] Set up CI/CD pipelines (T167-T168)

### Troubleshooting Deployment

**Issue: Storage account name not available**
```bash
# Storage names must be globally unique, add random suffix
RANDOM_SUFFIX=$(openssl rand -hex 4)
storageAccountName="patriotsstorage${RANDOM_SUFFIX}"
```

**Issue: Container Apps not starting**
```bash
# Check logs for errors
az containerapp logs show \
  --name patriots-social-backend-dev \
  --resource-group rg-patriots-social-dev \
  --tail 100
```

**Issue: Can't access Key Vault**
```bash
# Grant yourself access
USER_ID=$(az ad signed-in-user show --query id -o tsv)
az role assignment create \
  --role "Key Vault Secrets Officer" \
  --assignee $USER_ID \
  --scope "/subscriptions/<subscription-id>/resourceGroups/rg-patriots-social-dev/providers/Microsoft.KeyVault/vaults/$KV_NAME"
```

For more detailed deployment documentation, see: `infrastructure/bicep/README.md`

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
- ✅ Azure Bicep templates (CosmosDB, Blob Storage, Container Apps, Key Vault, App Insights)

**Remaining Tasks:**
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
