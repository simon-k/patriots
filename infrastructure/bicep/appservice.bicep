// Azure App Service for Backend (.NET 9)

@description('App Service Plan name')
param appServicePlanName string

@description('App Service name')
param appServiceName string

@description('Location for resources')
param location string

@description('Environment type')
param environment string

@description('App Service Plan SKU')
param appServicePlanSku object = environment == 'prod' ? {
  name: 'P1v3'
  tier: 'PremiumV3'
  capacity: 1
} : {
  name: 'B1'
  tier: 'Basic'
  capacity: 1
}

@description('CosmosDB connection string')
@secure()
param cosmosDbConnectionString string

@description('Storage account connection string')
@secure()
param storageConnectionString string

@description('JWT secret key')
@secure()
param jwtSecretKey string

@description('JWT issuer')
param jwtIssuer string

@description('JWT audience')
param jwtAudience string

@description('Application Insights connection string')
@secure()
param applicationInsightsConnectionString string = ''

@description('Tags to apply to resources')
param tags object

// App Service Plan (Linux)
resource appServicePlan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: appServicePlanName
  location: location
  tags: tags
  kind: 'linux'
  sku: appServicePlanSku
  properties: {
    reserved: true // Required for Linux
    zoneRedundant: environment == 'prod'
  }
}

// App Service (Web App)
resource appService 'Microsoft.Web/sites@2023-12-01' = {
  name: appServiceName
  location: location
  tags: union(tags, { tier: 'backend' })
  kind: 'app,linux'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: appServicePlan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|9.0'
      alwaysOn: environment == 'prod'
      http20Enabled: true
      minTlsVersion: '1.2'
      ftpsState: 'Disabled'
      healthCheckPath: '/health'
      cors: {
        allowedOrigins: [
          '*'
        ]
        supportCredentials: false
      }
      appSettings: [
        {
          name: 'ASPNETCORE_ENVIRONMENT'
          value: environment == 'prod' ? 'Production' : 'Development'
        }
        {
          name: 'ConnectionStrings__CosmosDB'
          value: cosmosDbConnectionString
        }
        {
          name: 'ConnectionStrings__AzureBlobStorage'
          value: storageConnectionString
        }
        {
          name: 'CosmosDb__DatabaseName'
          value: 'PatriotsSocial'
        }
        {
          name: 'Jwt__SecretKey'
          value: jwtSecretKey
        }
        {
          name: 'Jwt__Issuer'
          value: jwtIssuer
        }
        {
          name: 'Jwt__Audience'
          value: jwtAudience
        }
        {
          name: 'Jwt__ExpirationHours'
          value: '24'
        }
        {
          name: 'AzureStorage__ContainerName'
          value: 'profile-images'
        }
        {
          name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
          value: applicationInsightsConnectionString
        }
      ]
    }
  }
}

// Outputs
output appServiceId string = appService.id
output appServiceName string = appService.name
output appServiceUrl string = 'https://${appService.properties.defaultHostName}'
output appServicePrincipalId string = appService.identity.principalId
output appServicePlanId string = appServicePlan.id
