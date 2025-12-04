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

@description('App Service Plan name')
param appServicePlanName string = '${projectName}-plan-${environment}'

@description('App Service name')
param appServiceName string = '${projectName}-api-${environment}'

@description('Static Web App name')
param staticWebAppName string = '${projectName}-web-${environment}'

@description('Repository URL for GitHub Actions integration (optional)')
param repositoryUrl string = ''

@description('Repository branch (optional)')
param repositoryBranch string = 'main'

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

// Deploy App Service for Backend
module appService 'appservice.bicep' = {
  name: 'appservice-deployment'
  params: {
    appServicePlanName: appServicePlanName
    appServiceName: appServiceName
    location: location
    environment: environment
    cosmosDbConnectionString: cosmosDb.outputs.connectionString
    storageConnectionString: storage.outputs.connectionString
    jwtSecretKey: jwtSecretKey
    jwtIssuer: 'https://${appServiceName}.azurewebsites.net'
    jwtAudience: 'https://${staticWebAppName}.azurestaticapps.net'
    applicationInsightsConnectionString: enableApplicationInsights ? appInsights.outputs.connectionString : ''
    tags: tags
  }
}

// Deploy Static Web App for Frontend
module staticWebApp 'staticwebapp.bicep' = {
  name: 'staticwebapp-deployment'
  params: {
    staticWebAppName: staticWebAppName
    location: location
    environment: environment
    backendApiUrl: appService.outputs.appServiceUrl
    repositoryUrl: repositoryUrl
    repositoryBranch: repositoryBranch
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
output appServiceName string = appService.outputs.appServiceName
output backendUrl string = appService.outputs.appServiceUrl
output staticWebAppName string = staticWebApp.outputs.staticWebAppName
output frontendUrl string = staticWebApp.outputs.staticWebAppUrl
output applicationInsightsInstrumentationKey string = enableApplicationInsights ? appInsights.outputs.instrumentationKey : ''
output staticWebAppDeploymentToken string = staticWebApp.outputs.staticWebAppDeploymentToken
