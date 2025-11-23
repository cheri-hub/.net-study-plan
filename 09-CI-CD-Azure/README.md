# 🔄 CI/CD com Azure DevOps - Diferenciais

## 🎯 Objetivos

- Entender conceitos de CI/CD
- Criar pipelines no Azure DevOps
- Automatizar build e deploy
- Implementar estratégias de release
- Testes automatizados em pipeline

## 📚 Conceitos Fundamentais

### CI/CD

**Continuous Integration (CI)**
- Build automático ao fazer push
- Testes automáticos
- Análise de código
- Feedback rápido

**Continuous Deployment (CD)**
- Deploy automático após CI
- Deploy em múltiplos ambientes
- Rollback automático
- Zero downtime

### Azure DevOps Components

- **Repos**: Repositórios Git
- **Pipelines**: CI/CD
- **Boards**: Gerenciamento ágil
- **Test Plans**: Testes
- **Artifacts**: Pacotes

## 🏗️ Pipeline YAML Básico

### azure-pipelines.yml - .NET API

```yaml
# Pipeline básico para API .NET
trigger:
  branches:
    include:
      - main
      - develop

pool:
  vmImage: 'ubuntu-latest'

variables:
  buildConfiguration: 'Release'
  dotnetVersion: '8.x'

stages:
  - stage: Build
    displayName: 'Build Stage'
    jobs:
      - job: Build
        displayName: 'Build Job'
        steps:
          # Instalar .NET SDK
          - task: UseDotNetCore@2
            displayName: 'Install .NET SDK'
            inputs:
              version: $(dotnetVersion)

          # Restaurar dependências
          - task: DotNetCoreCLI@2
            displayName: 'Restore Dependencies'
            inputs:
              command: 'restore'
              projects: '**/*.csproj'

          # Build
          - task: DotNetCoreCLI@2
            displayName: 'Build Project'
            inputs:
              command: 'build'
              projects: '**/*.csproj'
              arguments: '--configuration $(buildConfiguration)'

          # Executar testes
          - task: DotNetCoreCLI@2
            displayName: 'Run Tests'
            inputs:
              command: 'test'
              projects: '**/*Tests.csproj'
              arguments: '--configuration $(buildConfiguration) --collect:"XPlat Code Coverage"'

          # Publicar
          - task: DotNetCoreCLI@2
            displayName: 'Publish'
            inputs:
              command: 'publish'
              publishWebProjects: true
              arguments: '--configuration $(buildConfiguration) --output $(Build.ArtifactStagingDirectory)'
              zipAfterPublish: true

          # Upload de artefatos
          - task: PublishBuildArtifacts@1
            displayName: 'Publish Artifacts'
            inputs:
              PathtoPublish: '$(Build.ArtifactStagingDirectory)'
              ArtifactName: 'drop'
              publishLocation: 'Container'
```

## 🚀 Pipeline Completo - Multi-stage

```yaml
# Pipeline completo com múltiplos estágios
trigger:
  branches:
    include:
      - main
  paths:
    exclude:
      - README.md
      - docs/*

variables:
  buildConfiguration: 'Release'
  vmImageName: 'ubuntu-latest'
  projectPath: 'src/MeuProjeto.Api/MeuProjeto.Api.csproj'

stages:
  # ====================
  # STAGE: BUILD
  # ====================
  - stage: Build
    displayName: 'Build and Test'
    jobs:
      - job: BuildJob
        pool:
          vmImage: $(vmImageName)
        steps:
          # Checkout
          - checkout: self
            clean: true

          # Setup .NET
          - task: UseDotNetCore@2
            inputs:
              version: '8.x'

          # Restore
          - script: dotnet restore $(projectPath)
            displayName: 'Restore NuGet Packages'

          # Build
          - script: dotnet build $(projectPath) --configuration $(buildConfiguration) --no-restore
            displayName: 'Build Project'

          # Unit Tests
          - task: DotNetCoreCLI@2
            displayName: 'Run Unit Tests'
            inputs:
              command: 'test'
              projects: '**/*UnitTests.csproj'
              arguments: '--configuration $(buildConfiguration) --logger trx --collect:"XPlat Code Coverage"'

          # Publicar resultados dos testes
          - task: PublishTestResults@2
            displayName: 'Publish Test Results'
            inputs:
              testResultsFormat: 'VSTest'
              testResultsFiles: '**/*.trx'
              mergeTestResults: true

          # Code Coverage
          - task: PublishCodeCoverageResults@1
            displayName: 'Publish Code Coverage'
            inputs:
              codeCoverageTool: 'Cobertura'
              summaryFileLocation: '$(Agent.TempDirectory)/**/coverage.cobertura.xml'

          # Publish
          - task: DotNetCoreCLI@2
            displayName: 'Publish Application'
            inputs:
              command: 'publish'
              projects: $(projectPath)
              arguments: '--configuration $(buildConfiguration) --output $(Build.ArtifactStagingDirectory)'
              publishWebProjects: false
              zipAfterPublish: true

          # Upload Artifacts
          - task: PublishBuildArtifacts@1
            inputs:
              PathtoPublish: '$(Build.ArtifactStagingDirectory)'
              ArtifactName: 'api-drop'

  # ====================
  # STAGE: DEV
  # ====================
  - stage: DeployDev
    displayName: 'Deploy to Development'
    dependsOn: Build
    condition: succeeded()
    jobs:
      - deployment: DeployDev
        displayName: 'Deploy to Dev Environment'
        environment: 'Development'
        pool:
          vmImage: $(vmImageName)
        strategy:
          runOnce:
            deploy:
              steps:
                - task: AzureWebApp@1
                  displayName: 'Deploy to Azure Web App - Dev'
                  inputs:
                    azureSubscription: 'Azure-Subscription'
                    appName: 'minha-api-dev'
                    package: '$(Pipeline.Workspace)/**/*.zip'

  # ====================
  # STAGE: STAGING
  # ====================
  - stage: DeployStaging
    displayName: 'Deploy to Staging'
    dependsOn: DeployDev
    condition: succeeded()
    jobs:
      - deployment: DeployStaging
        displayName: 'Deploy to Staging Environment'
        environment: 'Staging'
        pool:
          vmImage: $(vmImageName)
        strategy:
          runOnce:
            deploy:
              steps:
                - task: AzureWebApp@1
                  displayName: 'Deploy to Azure Web App - Staging'
                  inputs:
                    azureSubscription: 'Azure-Subscription'
                    appName: 'minha-api-staging'
                    package: '$(Pipeline.Workspace)/**/*.zip'

                # Smoke Tests
                - script: |
                    echo "Running smoke tests..."
                    curl -f https://minha-api-staging.azurewebsites.net/health || exit 1
                  displayName: 'Run Smoke Tests'

  # ====================
  # STAGE: PRODUCTION
  # ====================
  - stage: DeployProduction
    displayName: 'Deploy to Production'
    dependsOn: DeployStaging
    condition: succeeded()
    jobs:
      - deployment: DeployProduction
        displayName: 'Deploy to Production Environment'
        environment: 'Production'
        pool:
          vmImage: $(vmImageName)
        strategy:
          runOnce:
            deploy:
              steps:
                # Aprovação manual necessária (configurado no Environment)
                
                - task: AzureWebApp@1
                  displayName: 'Deploy to Azure Web App - Production'
                  inputs:
                    azureSubscription: 'Azure-Subscription'
                    appName: 'minha-api-prod'
                    package: '$(Pipeline.Workspace)/**/*.zip'
                    deploymentMethod: 'zipDeploy'

                # Validação pós-deploy
                - script: |
                    echo "Validating production deployment..."
                    curl -f https://minha-api-prod.azurewebsites.net/health || exit 1
                  displayName: 'Validate Production Deployment'
```

## 🐳 Pipeline com Docker

```yaml
# Pipeline para build de imagem Docker
trigger:
  branches:
    include:
      - main

variables:
  dockerRegistryServiceConnection: 'DockerHub'
  imageRepository: 'meu-usuario/minha-api'
  dockerfilePath: '$(Build.SourcesDirectory)/Dockerfile'
  tag: '$(Build.BuildId)'
  vmImageName: 'ubuntu-latest'

stages:
  - stage: Build
    displayName: 'Build Docker Image'
    jobs:
      - job: Build
        pool:
          vmImage: $(vmImageName)
        steps:
          # Build Docker Image
          - task: Docker@2
            displayName: 'Build Docker Image'
            inputs:
              command: 'build'
              repository: $(imageRepository)
              dockerfile: $(dockerfilePath)
              tags: |
                $(tag)
                latest

          # Push to Docker Hub
          - task: Docker@2
            displayName: 'Push to Docker Hub'
            inputs:
              command: 'push'
              repository: $(imageRepository)
              containerRegistry: $(dockerRegistryServiceConnection)
              tags: |
                $(tag)
                latest

          # Scan de segurança (opcional)
          - task: Bash@3
            displayName: 'Security Scan'
            inputs:
              targetType: 'inline'
              script: |
                docker run --rm -v /var/run/docker.sock:/var/run/docker.sock \
                  aquasec/trivy image $(imageRepository):$(tag)

  - stage: DeployK8s
    displayName: 'Deploy to Kubernetes'
    dependsOn: Build
    jobs:
      - deployment: DeployK8s
        displayName: 'Deploy to AKS'
        environment: 'kubernetes-prod'
        pool:
          vmImage: $(vmImageName)
        strategy:
          runOnce:
            deploy:
              steps:
                - task: KubernetesManifest@0
                  displayName: 'Deploy to Kubernetes'
                  inputs:
                    action: 'deploy'
                    kubernetesServiceConnection: 'AKS-Connection'
                    namespace: 'production'
                    manifests: |
                      $(Pipeline.Workspace)/k8s/deployment.yaml
                      $(Pipeline.Workspace)/k8s/service.yaml
                    containers: |
                      $(imageRepository):$(tag)
```

## 🧪 Pipeline com Testes Automatizados

```yaml
# Pipeline focado em qualidade
trigger:
  branches:
    include:
      - main
      - develop
      - feature/*

pool:
  vmImage: 'ubuntu-latest'

stages:
  - stage: Test
    displayName: 'Quality Assurance'
    jobs:
      # Testes Unitários
      - job: UnitTests
        displayName: 'Unit Tests'
        steps:
          - task: DotNetCoreCLI@2
            inputs:
              command: 'test'
              projects: '**/*UnitTests.csproj'
              arguments: '--configuration Release --logger trx --collect:"XPlat Code Coverage"'

          - task: PublishTestResults@2
            inputs:
              testResultsFormat: 'VSTest'
              testResultsFiles: '**/*.trx'

      # Testes de Integração
      - job: IntegrationTests
        displayName: 'Integration Tests'
        dependsOn: UnitTests
        steps:
          - task: DotNetCoreCLI@2
            inputs:
              command: 'test'
              projects: '**/*IntegrationTests.csproj'
              arguments: '--configuration Release'

      # Análise de Código (SonarQube)
      - job: CodeAnalysis
        displayName: 'Code Analysis'
        steps:
          - task: SonarQubePrepare@5
            inputs:
              SonarQube: 'SonarQube-Connection'
              scannerMode: 'MSBuild'
              projectKey: 'meu-projeto'

          - task: DotNetCoreCLI@2
            inputs:
              command: 'build'

          - task: SonarQubeAnalyze@5

          - task: SonarQubePublish@5
            inputs:
              pollingTimeoutSec: '300'
```

## 📊 Variáveis e Secrets

### Pipeline Variables

```yaml
variables:
  # Variáveis simples
  buildConfiguration: 'Release'
  
  # Variável de grupo (definida no Azure DevOps)
  - group: 'Production-Variables'
  
  # Variável condicional
  - name: environment
    ${{ if eq(variables['Build.SourceBranchName'], 'main') }}:
      value: 'production'
    ${{ else }}:
      value: 'development'
```

### Usar Secrets

```yaml
steps:
  - task: AzureKeyVault@2
    inputs:
      azureSubscription: 'Azure-Subscription'
      KeyVaultName: 'meu-keyvault'
      SecretsFilter: '*'

  - script: |
      echo "Using secret from Key Vault"
      # $(secret-name) automaticamente disponível
    env:
      CONNECTION_STRING: $(DatabaseConnectionString)
```

## 🎯 Estratégias de Release

### Blue-Green Deployment

```yaml
- stage: DeployBlueGreen
  jobs:
    - job: DeployGreen
      steps:
        # Deploy para slot "green"
        - task: AzureWebApp@1
          inputs:
            appName: 'minha-api'
            slotName: 'green'
            package: '$(Pipeline.Workspace)/**/*.zip'

        # Testes de smoke
        - script: |
            curl -f https://minha-api-green.azurewebsites.net/health
          displayName: 'Smoke Test Green Slot'

        # Swap slots (green -> production)
        - task: AzureAppServiceManage@0
          inputs:
            azureSubscription: 'Azure-Subscription'
            Action: 'Swap Slots'
            WebAppName: 'minha-api'
            SourceSlot: 'green'
```

## 📝 Perguntas Comuns em Entrevistas

1. **O que é CI/CD?**
2. **Diferença entre Build e Release Pipeline?**
3. **O que são artifacts?**
4. **Como gerenciar secrets em pipeline?**
5. **O que é blue-green deployment?**
6. **Como fazer rollback automático?**
7. **Como integrar testes automatizados no pipeline?**

## 🔗 Próximos Passos

Continue para: **10-Metodologias-Ageis/** ou **11-Interview-Prep/**
