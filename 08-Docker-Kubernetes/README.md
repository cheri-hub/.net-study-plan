# 🐳 Docker e Kubernetes - Diferenciais

## 🎯 Objetivos

- Entender containerização com Docker
- Criar imagens Docker para aplicações .NET
- Trabalhar com Docker Compose
- Conceitos básicos de Kubernetes
- Deploy de aplicações .NET em containers

## 📚 Docker Básico

### O que é Docker?

Docker é uma plataforma de containerização que permite empacotar aplicações e suas dependências em containers isolados.

**Benefícios:**
- Portabilidade entre ambientes
- Isolamento de dependências
- Facilita CI/CD
- Escalabilidade

### Comandos Essenciais

```bash
# Ver versão
docker --version

# Listar imagens
docker images

# Listar containers rodando
docker ps

# Listar todos os containers
docker ps -a

# Baixar imagem
docker pull mcr.microsoft.com/dotnet/aspnet:8.0

# Rodar container
docker run -d -p 8080:80 --name minha-app minha-imagem

# Parar container
docker stop minha-app

# Iniciar container
docker start minha-app

# Remover container
docker rm minha-app

# Remover imagem
docker rmi minha-imagem

# Ver logs
docker logs minha-app
docker logs -f minha-app  # Follow

# Executar comando no container
docker exec -it minha-app bash

# Limpar recursos não usados
docker system prune
```

## 🏗️ Dockerfile para .NET

### Exemplo Básico - API .NET

```dockerfile
# Dockerfile
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar arquivos de projeto e restaurar dependências
COPY ["MeuProjeto/MeuProjeto.csproj", "MeuProjeto/"]
RUN dotnet restore "MeuProjeto/MeuProjeto.csproj"

# Copiar todo o código e compilar
COPY . .
WORKDIR "/src/MeuProjeto"
RUN dotnet build "MeuProjeto.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "MeuProjeto.csproj" -c Release -o /app/publish

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Copiar arquivos publicados
COPY --from=publish /app/publish .

# Definir entrypoint
ENTRYPOINT ["dotnet", "MeuProjeto.dll"]
```

### Construir e Rodar

```bash
# Construir imagem
docker build -t minha-api:1.0 .

# Rodar container
docker run -d -p 5000:80 --name minha-api minha-api:1.0

# Testar
curl http://localhost:5000/api/produtos
```

### .dockerignore

```
# .dockerignore
**/bin
**/obj
**/out
**/.vs
**/.vscode
**/*.user
**/node_modules
```

## 🎼 Docker Compose

### docker-compose.yml Completo

```yaml
version: '3.8'

services:
  # API .NET
  api:
    build:
      context: .
      dockerfile: Dockerfile
    ports:
      - "5000:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Server=db;Database=MeuDB;User=sa;Password=SuaSenha123!
    depends_on:
      - db
    networks:
      - app-network

  # SQL Server
  db:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=SuaSenha123!
      - MSSQL_PID=Express
    ports:
      - "1433:1433"
    volumes:
      - sqldata:/var/opt/mssql
    networks:
      - app-network

  # Redis (Cache)
  redis:
    image: redis:7-alpine
    ports:
      - "6379:6379"
    networks:
      - app-network

volumes:
  sqldata:

networks:
  app-network:
    driver: bridge
```

### Usar Docker Compose

```bash
# Iniciar todos os serviços
docker-compose up -d

# Ver logs
docker-compose logs -f

# Parar serviços
docker-compose down

# Reconstruir e iniciar
docker-compose up -d --build

# Ver status
docker-compose ps
```

## ☸️ Kubernetes Básico

### Conceitos Fundamentais

- **Pod**: Menor unidade, contém um ou mais containers
- **Deployment**: Gerencia réplicas de Pods
- **Service**: Expõe Pods na rede
- **Namespace**: Isolamento lógico
- **ConfigMap**: Configurações
- **Secret**: Dados sensíveis

### Deployment YAML

```yaml
# deployment.yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: minha-api
  labels:
    app: minha-api
spec:
  replicas: 3
  selector:
    matchLabels:
      app: minha-api
  template:
    metadata:
      labels:
        app: minha-api
    spec:
      containers:
      - name: api
        image: minha-api:1.0
        ports:
        - containerPort: 80
        env:
        - name: ASPNETCORE_ENVIRONMENT
          value: "Production"
        resources:
          limits:
            cpu: "500m"
            memory: "512Mi"
          requests:
            cpu: "250m"
            memory: "256Mi"
```

### Service YAML

```yaml
# service.yaml
apiVersion: v1
kind: Service
metadata:
  name: minha-api-service
spec:
  type: LoadBalancer
  selector:
    app: minha-api
  ports:
  - protocol: TCP
    port: 80
    targetPort: 80
```

### ConfigMap

```yaml
# configmap.yaml
apiVersion: v1
kind: ConfigMap
metadata:
  name: app-config
data:
  appsettings.json: |
    {
      "Logging": {
        "LogLevel": {
          "Default": "Information"
        }
      }
    }
```

### Secret

```yaml
# secret.yaml
apiVersion: v1
kind: Secret
metadata:
  name: app-secrets
type: Opaque
data:
  ConnectionString: U2VydmVyPWRiO0RhdGFiYXNlPU1ldURCO1VzZXI9c2E7UGFzc3dvcmQ9U3VhU2VuaGExMjMh
```

### Comandos Kubectl

```bash
# Ver recursos
kubectl get pods
kubectl get deployments
kubectl get services

# Aplicar configurações
kubectl apply -f deployment.yaml
kubectl apply -f service.yaml

# Ver detalhes
kubectl describe pod nome-do-pod
kubectl describe deployment minha-api

# Ver logs
kubectl logs nome-do-pod
kubectl logs -f nome-do-pod  # Follow

# Executar comando no pod
kubectl exec -it nome-do-pod -- bash

# Escalar deployment
kubectl scale deployment minha-api --replicas=5

# Deletar recursos
kubectl delete deployment minha-api
kubectl delete service minha-api-service

# Ver todos os recursos
kubectl get all

# Namespace
kubectl get pods -n meu-namespace
kubectl create namespace meu-namespace
```

## 🚀 Exemplo Completo - API .NET Dockerizada

### Estrutura do Projeto

```
MeuProjeto/
├── Dockerfile
├── docker-compose.yml
├── .dockerignore
├── MeuProjeto.sln
└── MeuProjeto.Api/
    ├── MeuProjeto.Api.csproj
    ├── Program.cs
    └── Controllers/
```

### Dockerfile Multi-stage Otimizado

```dockerfile
# Dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Cache de dependências
COPY ["MeuProjeto.Api/*.csproj", "MeuProjeto.Api/"]
RUN dotnet restore "MeuProjeto.Api/MeuProjeto.Api.csproj"

# Build
COPY . .
WORKDIR "/src/MeuProjeto.Api"
RUN dotnet build -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Criar usuário não-root (segurança)
RUN adduser --disabled-password --gecos '' appuser
USER appuser

EXPOSE 80
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MeuProjeto.Api.dll"]
```

## 📝 Perguntas Comuns em Entrevistas

1. **O que é Docker e por que usar?**
2. **Diferença entre imagem e container?**
3. **O que é multi-stage build?**
4. **Para que serve docker-compose?**
5. **Diferença entre Docker e Kubernetes?**
6. **O que é um Pod no Kubernetes?**
7. **Como fazer deploy de uma aplicação .NET em Kubernetes?**
8. **Como gerenciar configurações sensíveis em containers?**

## 🎯 Exercícios Práticos

1. Criar Dockerfile para uma API .NET
2. Usar docker-compose para rodar API + SQL Server
3. Criar deployment Kubernetes básico
4. Implementar health checks
5. Configurar volumes persistentes

## 🔗 Próximos Passos

Continue para: **09-CI-CD-Azure/** para aprender sobre pipelines!
