# Azure Infrastructure Deployment Guide

This directory contains Bicep templates for deploying the Patriots Social Platform infrastructure to Azure.

## 📋 Prerequisites

1. **Azure CLI** installed and configured ([Install](https://docs.microsoft.com/en-us/cli/azure/install-azure-cli))
2. **Azure subscription** with appropriate permissions
3. **Bicep CLI** installed ([Install](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/install))
4. **Docker** for building container images (optional for initial deployment)

## 🏗️ Infrastructure Components

The deployment includes:

- **Azure CosmosDB** - NoSQL database with serverless tier
  - Users container (partition key: `/id`)
  - Posts container (partition key: `/id`)
  - Replies container (partition key: `/postId`)
  - Reactions container (partition key: `/targetId`)

- **Azure Blob Storage** - Profile picture storage
  - Profile images container with public blob access

- **Azure Key Vault** - Secrets management
  - Stores connection strings and JWT secret

- **Azure Container Apps** - Serverless container hosting
  - Backend API (.NET 9)
  - Frontend (Vue 3 + Nginx)

- **Application Insights** - Monitoring and logging (optional)
  - Connected to Log Analytics workspace

## 📁 File Structure

```
infrastructure/bicep/
├── main.bicep                      # Main orchestration template
├── cosmosdb.bicep                  # CosmosDB account and containers
├── storage.bicep                   # Blob storage configuration
├── keyvault.bicep                  # Key Vault setup
├── appinsights.bicep              # Application Insights
├── containerapps.bicep            # Container Apps environment and apps
├── main.parameters.dev.json       # Development environment parameters
├── main.parameters.prod.json      # Production environment parameters
└── README.md                      # This file
```

## 🚀 Deployment Steps

### Step 1: Login to Azure

```bash
az login
az account set --subscription "<your-subscription-id>"
```

### Step 2: Create Resource Group

```bash
# Development
az group create --name rg-patriots-social-dev --location eastus

# Production
az group create --name rg-patriots-social-prod --location eastus
```

### Step 3: Generate JWT Secret

Generate a secure JWT secret key (minimum 32 characters):

```bash
# Linux/macOS
openssl rand -base64 32

# Windows (PowerShell)
[Convert]::ToBase64String((1..32 | ForEach-Object { Get-Random -Minimum 0 -Maximum 256 }))
```

Save this value - you'll need it for the deployment.

### Step 4: Update Parameter Files

Edit the parameter files (`main.parameters.dev.json` or `main.parameters.prod.json`):

1. Replace `<subscription-id>`, `<rg-name>`, `<kv-name>` with your values (for Key Vault reference)
2. Update container image URLs if using Azure Container Registry
3. Adjust resource names if needed (ensure global uniqueness for storage accounts)

**Note**: For initial deployment, you can pass the JWT secret directly instead of using Key Vault reference.

### Step 5: Deploy Infrastructure

#### Option A: Deploy with inline parameters (for testing)

```bash
az deployment group create \
  --resource-group rg-patriots-social-dev \
  --template-file main.bicep \
  --parameters environment=dev \
               projectName=patriots-social \
               jwtSecretKey="<your-jwt-secret-from-step-3>"
```

#### Option B: Deploy with parameter file

```bash
# Development
az deployment group create \
  --resource-group rg-patriots-social-dev \
  --template-file main.bicep \
  --parameters main.parameters.dev.json \
  --parameters jwtSecretKey="<your-jwt-secret>"

# Production
az deployment group create \
  --resource-group rg-patriots-social-prod \
  --template-file main.bicep \
  --parameters main.parameters.prod.json \
  --parameters jwtSecretKey="<your-jwt-secret>"
```

### Step 6: Retrieve Deployment Outputs

After successful deployment, get the output values:

```bash
az deployment group show \
  --resource-group rg-patriots-social-dev \
  --name main \
  --query properties.outputs
```

Key outputs:
- `backendUrl` - Backend API endpoint
- `frontendUrl` - Frontend application URL
- `cosmosDbConnectionString` - CosmosDB connection string
- `keyVaultName` - Key Vault name for secrets

## 🐳 Building and Pushing Container Images

Before deploying to production, build and push your container images:

### Backend Image

```bash
cd backend
docker build -t patriots-social-backend:latest -f Dockerfile .

# Tag and push to Azure Container Registry
docker tag patriots-social-backend:latest <your-acr>.azurecr.io/patriots-social-backend:latest
docker push <your-acr>.azurecr.io/patriots-social-backend:latest
```

### Frontend Image

```bash
cd frontend
docker build -t patriots-social-frontend:latest -f Dockerfile .

# Tag and push to Azure Container Registry
docker tag patriots-social-frontend:latest <your-acr>.azurecr.io/patriots-social-frontend:latest
docker push <your-acr>.azurecr.io/patriots-social-frontend:latest
```

## 🔐 Managing Secrets

### Store Secrets in Key Vault

```bash
# Set CosmosDB connection string
az keyvault secret set \
  --vault-name patriots-social-kv-dev \
  --name CosmosDbConnectionString \
  --value "<connection-string>"

# Set Storage connection string
az keyvault secret set \
  --vault-name patriots-social-kv-dev \
  --name StorageConnectionString \
  --value "<connection-string>"

# Set JWT secret
az keyvault secret set \
  --vault-name patriots-social-kv-dev \
  --name JwtSecretKey \
  --value "<your-jwt-secret>"
```

### Grant Access to Key Vault

If using RBAC (recommended):

```bash
# Get your user object ID
USER_ID=$(az ad signed-in-user show --query id -o tsv)

# Assign Key Vault Secrets Officer role
az role assignment create \
  --role "Key Vault Secrets Officer" \
  --assignee $USER_ID \
  --scope /subscriptions/<subscription-id>/resourceGroups/rg-patriots-social-dev/providers/Microsoft.KeyVault/vaults/patriots-social-kv-dev
```

## 📊 Monitoring and Troubleshooting

### View Container App Logs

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

### Check Application Insights

```bash
# Get Application Insights instrumentation key
az monitor app-insights component show \
  --app patriots-social-insights-dev \
  --resource-group rg-patriots-social-dev \
  --query instrumentationKey -o tsv
```

### Scale Container Apps

```bash
# Update backend scaling
az containerapp update \
  --name patriots-social-backend-dev \
  --resource-group rg-patriots-social-dev \
  --min-replicas 1 \
  --max-replicas 10
```

## 🧹 Cleanup

To delete all resources:

```bash
# Delete entire resource group (USE WITH CAUTION!)
az group delete --name rg-patriots-social-dev --yes --no-wait
```

To delete specific resources:

```bash
# Delete container app
az containerapp delete \
  --name patriots-social-backend-dev \
  --resource-group rg-patriots-social-dev \
  --yes
```

## 💰 Cost Optimization

### Development Environment
- CosmosDB: Serverless tier (pay per request)
- Storage: Standard LRS (local redundancy)
- Container Apps: Scale to zero when not in use
- Free tier enabled where available

**Estimated monthly cost**: $10-50 (depending on usage)

### Production Environment
- CosmosDB: Serverless with higher throughput
- Storage: Standard GRS (geo-redundant)
- Container Apps: Minimum 1 replica, scale up to 10
- Zone redundancy enabled
- 90-day log retention

**Estimated monthly cost**: $100-500 (depending on traffic)

## 🔒 Security Best Practices

1. **Enable RBAC** for Key Vault instead of access policies
2. **Use managed identities** for Container Apps to access Key Vault
3. **Enable soft delete** on Key Vault (enabled by default)
4. **Use HTTPS only** for all endpoints
5. **Enable diagnostic logging** for production
6. **Restrict network access** using firewall rules
7. **Rotate secrets** regularly (JWT keys, connection strings)
8. **Enable Azure Defender** for production workloads

## 📚 Additional Resources

- [Azure Bicep Documentation](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/)
- [Azure Container Apps Documentation](https://learn.microsoft.com/en-us/azure/container-apps/)
- [Azure CosmosDB Documentation](https://learn.microsoft.com/en-us/azure/cosmos-db/)
- [Azure Key Vault Documentation](https://learn.microsoft.com/en-us/azure/key-vault/)

## 🐛 Common Issues

### Issue: Storage account name not available
**Solution**: Storage account names must be globally unique. Try adding a random suffix.

### Issue: CosmosDB connection failed
**Solution**: Verify firewall settings allow Container Apps environment subnet.

### Issue: Container Apps not starting
**Solution**: Check container logs and verify environment variables are set correctly.

### Issue: Key Vault access denied
**Solution**: Grant appropriate RBAC role or update access policies.

## 📞 Support

For issues specific to the Patriots Social Platform:
- Review the main project [README.md](../../README.md)
- Check [quickstart.md](../../specs/001-social-platform/quickstart.md)
- Review deployment logs in Azure Portal
