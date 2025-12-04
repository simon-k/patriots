// Azure Static Web Apps for Frontend (Vue 3)

@description('Static Web App name')
param staticWebAppName string

@description('Location for resources')
param location string

@description('Environment type')
param environment string

// Map location to Static Web Apps supported regions
var staticWebAppLocation = contains(['westus2', 'centralus', 'eastus2', 'westeurope', 'eastasia'], location) ? location : 'westeurope'

@description('Static Web App SKU')
param staticWebAppSku object = environment == 'prod' ? {
  name: 'Standard'
  tier: 'Standard'
} : {
  name: 'Free'
  tier: 'Free'
}

@description('Backend API URL')
param backendApiUrl string

@description('Tags to apply to resources')
param tags object

@description('Repository URL for GitHub Actions integration (optional)')
param repositoryUrl string = ''

@description('Repository branch (optional)')
param repositoryBranch string = 'main'

// Static Web App
resource staticWebApp 'Microsoft.Web/staticSites@2023-12-01' = {
  name: staticWebAppName
  location: staticWebAppLocation
  tags: union(tags, { tier: 'frontend' })
  sku: staticWebAppSku
  properties: {
    repositoryUrl: repositoryUrl != '' ? repositoryUrl : null
    branch: repositoryUrl != '' ? repositoryBranch : null
    buildProperties: {
      appLocation: '/frontend'
      apiLocation: ''
      outputLocation: 'dist'
      appBuildCommand: 'npm run build'
      apiBuildCommand: ''
    }
    stagingEnvironmentPolicy: 'Enabled'
    allowConfigFileUpdates: true
    enterpriseGradeCdnStatus: environment == 'prod' ? 'Enabled' : 'Disabled'
  }
}

// Configure app settings for Static Web App
resource staticWebAppSettings 'Microsoft.Web/staticSites/config@2023-12-01' = {
  name: 'appsettings'
  parent: staticWebApp
  properties: {
    VITE_API_BASE_URL: backendApiUrl
  }
}

// Outputs
output staticWebAppId string = staticWebApp.id
output staticWebAppName string = staticWebApp.name
output staticWebAppUrl string = 'https://${staticWebApp.properties.defaultHostname}'
output staticWebAppDeploymentToken string = staticWebApp.listSecrets().properties.apiKey
