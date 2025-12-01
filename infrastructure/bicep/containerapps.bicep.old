// Azure Container Apps for Backend and Frontend

@description('Container Apps Environment name')
param environmentName string

@description('Location for resources')
param location string

@description('Environment type')
param environment string

@description('Backend container image')
param backendImage string

@description('Frontend container image')
param frontendImage string

@description('CosmosDB connection string')
@secure()
param cosmosDbConnectionString string

@description('Storage account connection string')
@secure()
param storageConnectionString string

@description('JWT secret key')
@secure()
param jwtSecretKey string

@description('Application Insights instrumentation key')
@secure()
param applicationInsightsKey string

@description('Tags to apply to resources')
param tags object

@description('Backend container app name')
param backendAppName string = 'patriots-social-backend-${environment}'

@description('Frontend container app name')
param frontendAppName string = 'patriots-social-frontend-${environment}'

@description('Minimum replicas')
param minReplicas int = environment == 'prod' ? 1 : 0

@description('Maximum replicas')
param maxReplicas int = environment == 'prod' ? 10 : 3

// Container Apps Environment
resource containerAppEnvironment 'Microsoft.App/managedEnvironments@2024-03-01' = {
  name: environmentName
  location: location
  tags: tags
  properties: {
    appLogsConfiguration: {
      destination: 'azure-monitor'
    }
    zoneRedundant: environment == 'prod'
  }
}

// Backend Container App
resource backendApp 'Microsoft.App/containerApps@2024-03-01' = {
  name: backendAppName
  location: location
  tags: union(tags, { tier: 'backend' })
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    environmentId: containerAppEnvironment.id
    configuration: {
      activeRevisionsMode: 'Single'
      ingress: {
        external: true
        targetPort: 5002
        transport: 'http'
        allowInsecure: false
        traffic: [
          {
            latestRevision: true
            weight: 100
          }
        ]
        corsPolicy: {
          allowedOrigins: [
            '*'
          ]
          allowedMethods: [
            'GET'
            'POST'
            'PUT'
            'PATCH'
            'DELETE'
            'OPTIONS'
          ]
          allowedHeaders: [
            '*'
          ]
          allowCredentials: true
        }
      }
      secrets: [
        {
          name: 'cosmosdb-connection-string'
          value: cosmosDbConnectionString
        }
        {
          name: 'storage-connection-string'
          value: storageConnectionString
        }
        {
          name: 'jwt-secret-key'
          value: jwtSecretKey
        }
        {
          name: 'appinsights-key'
          value: applicationInsightsKey
        }
      ]
      registries: []
    }
    template: {
      containers: [
        {
          name: 'backend'
          image: backendImage
          resources: {
            cpu: json('0.5')
            memory: '1Gi'
          }
          env: [
            {
              name: 'ASPNETCORE_ENVIRONMENT'
              value: environment == 'prod' ? 'Production' : 'Development'
            }
            {
              name: 'ConnectionStrings__CosmosDB'
              secretRef: 'cosmosdb-connection-string'
            }
            {
              name: 'ConnectionStrings__AzureBlobStorage'
              secretRef: 'storage-connection-string'
            }
            {
              name: 'CosmosDb__DatabaseName'
              value: 'PatriotsSocial'
            }
            {
              name: 'Jwt__SecretKey'
              secretRef: 'jwt-secret-key'
            }
            {
              name: 'Jwt__Issuer'
              value: 'https://${backendAppName}.${containerAppEnvironment.properties.defaultDomain}'
            }
            {
              name: 'Jwt__Audience'
              value: 'https://${frontendAppName}.${containerAppEnvironment.properties.defaultDomain}'
            }
            {
              name: 'Jwt__ExpirationHours'
              value: '24'
            }
            {
              name: 'AzureBlobStorage__ContainerName'
              value: 'profile-images'
            }
            {
              name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
              secretRef: 'appinsights-key'
            }
          ]
          probes: [
            {
              type: 'Liveness'
              httpGet: {
                path: '/health'
                port: 5002
                scheme: 'HTTP'
              }
              initialDelaySeconds: 10
              periodSeconds: 30
            }
            {
              type: 'Readiness'
              httpGet: {
                path: '/health'
                port: 5002
                scheme: 'HTTP'
              }
              initialDelaySeconds: 5
              periodSeconds: 10
            }
          ]
        }
      ]
      scale: {
        minReplicas: minReplicas
        maxReplicas: maxReplicas
        rules: [
          {
            name: 'http-scaling'
            http: {
              metadata: {
                concurrentRequests: '100'
              }
            }
          }
        ]
      }
    }
  }
}

// Frontend Container App
resource frontendApp 'Microsoft.App/containerApps@2024-03-01' = {
  name: frontendAppName
  location: location
  tags: union(tags, { tier: 'frontend' })
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    environmentId: containerAppEnvironment.id
    configuration: {
      activeRevisionsMode: 'Single'
      ingress: {
        external: true
        targetPort: 80
        transport: 'http'
        allowInsecure: false
        traffic: [
          {
            latestRevision: true
            weight: 100
          }
        ]
      }
      registries: []
    }
    template: {
      containers: [
        {
          name: 'frontend'
          image: frontendImage
          resources: {
            cpu: json('0.25')
            memory: '0.5Gi'
          }
          env: [
            {
              name: 'VITE_API_BASE_URL'
              value: 'https://${backendApp.properties.configuration.ingress.fqdn}'
            }
          ]
        }
      ]
      scale: {
        minReplicas: minReplicas
        maxReplicas: maxReplicas
        rules: [
          {
            name: 'http-scaling'
            http: {
              metadata: {
                concurrentRequests: '100'
              }
            }
          }
        ]
      }
    }
  }
}

// Outputs
output environmentId string = containerAppEnvironment.id
output environmentDefaultDomain string = containerAppEnvironment.properties.defaultDomain
output backendFqdn string = 'https://${backendApp.properties.configuration.ingress.fqdn}'
output frontendFqdn string = 'https://${frontendApp.properties.configuration.ingress.fqdn}'
output backendAppName string = backendApp.name
output frontendAppName string = frontendApp.name
