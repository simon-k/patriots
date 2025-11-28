// Patriots Social Platform - Main Infrastructure Template
// This template orchestrates the deployment of all Azure resources

targetScope = 'resourceGroup'

@description('Environment name (dev, staging, prod)')
@allowed([
  'dev'
  'staging'
  'prod'
])
param environment string = 'dev'

@description('Location for all resources')
param location string = resourceGroup().location

@description('Base name for all resources (will be suffixed with environment)')
param projectName string = 'patriots-social'

@description('JWT secret key for authentication (should come from Key Vault in production)')
@secure()
param jwtSecretKey string

@description('CosmosDB account name')
param cosmosDbAccountName string = '${projectName}-cosmos-${environment}'

@description('Storage account name for blob storage')
param storageAccountName string = replace('${projectName}storage${environment}', '-', '')

@description('Key Vault name')
param keyVaultName string = '${projectName}-kv-${environment}'

@description('Container Apps Environment name')
param containerAppsEnvironmentName string = '${projectName}-env-${environment}'

@description('Backend container image')
param backendImage string = 'mcr.microsoft.com/dotnet/samples:aspnetapp'

@description('Frontend container image')
param frontendImage string = 'nginx:alpine'

@description('Enable Application Insights')
param enableApplicationInsights bool = true

@description('Tags to apply to all resources')
param tags object = {
  environment: environment
  project: 'patriots-social'
  managedBy: 'bicep'
}

// Deploy CosmosDB
module cosmosDb 'cosmosdb.bicep' = {
  name: 'cosmosdb-deployment'
  params: {
    accountName: cosmosDbAccountName
    location: location
    environment: environment
    tags: tags
  }
}

// Deploy Blob Storage
module storage 'storage.bicep' = {
  name: 'storage-deployment'
  params: {
    storageAccountName: storageAccountName
    location: location
    environment: environment
    tags: tags
  }
}

// Deploy Key Vault
module keyVault 'keyvault.bicep' = {
  name: 'keyvault-deployment'
  params: {
    keyVaultName: keyVaultName
    location: location
    environment: environment
    tags: tags
  }
}

// Deploy Application Insights (optional)
module appInsights 'appinsights.bicep' = if (enableApplicationInsights) {
  name: 'appinsights-deployment'
  params: {
    appInsightsName: '${projectName}-insights-${environment}'
    location: location
    environment: environment
    tags: tags
  }
}

// Deploy Container Apps Environment and Apps
module containerApps 'containerapps.bicep' = {
  name: 'containerapps-deployment'
  params: {
    environmentName: containerAppsEnvironmentName
    location: location
    environment: environment
    backendImage: backendImage
    frontendImage: frontendImage
    cosmosDbConnectionString: cosmosDb.outputs.connectionString
    storageConnectionString: storage.outputs.connectionString
    jwtSecretKey: jwtSecretKey
    applicationInsightsKey: enableApplicationInsights ? appInsights.outputs.instrumentationKey : ''
    tags: tags
  }
}

// Store secrets in Key Vault
resource kvSecretCosmosDb 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  name: '${keyVaultName}/CosmosDbConnectionString'
  properties: {
    value: cosmosDb.outputs.connectionString
  }
  dependsOn: [
    keyVault
  ]
}

resource kvSecretStorage 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  name: '${keyVaultName}/StorageConnectionString'
  properties: {
    value: storage.outputs.connectionString
  }
  dependsOn: [
    keyVault
  ]
}

resource kvSecretJwt 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  name: '${keyVaultName}/JwtSecretKey'
  properties: {
    value: jwtSecretKey
  }
  dependsOn: [
    keyVault
  ]
}

// Outputs
output cosmosDbEndpoint string = cosmosDb.outputs.endpoint
output cosmosDbConnectionString string = cosmosDb.outputs.connectionString
output storageAccountName string = storage.outputs.storageAccountName
output storageConnectionString string = storage.outputs.connectionString
output keyVaultName string = keyVault.outputs.keyVaultName
output keyVaultUri string = keyVault.outputs.keyVaultUri
output backendUrl string = containerApps.outputs.backendFqdn
output frontendUrl string = containerApps.outputs.frontendFqdn
output applicationInsightsInstrumentationKey string = enableApplicationInsights ? appInsights.outputs.instrumentationKey : ''
