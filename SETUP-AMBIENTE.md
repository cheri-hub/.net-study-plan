# ⚙️ Configuração do Ambiente de Desenvolvimento

## 🎯 Ferramentas Necessárias

### Essenciais (PRECISA ter)

#### 1. Visual Studio Code ou Visual Studio 2022
```powershell
# Instalar VS Code via winget
winget install Microsoft.VisualStudioCode

# OU instalar Visual Studio Community
winget install Microsoft.VisualStudio.2022.Community
```

#### 2. .NET SDK 8.0
```powershell
# Instalar .NET SDK
winget install Microsoft.DotNet.SDK.8

# Verificar instalação
dotnet --version
# Deve mostrar: 8.0.x
```

#### 3. SQL Server (Express Edition é suficiente)
```powershell
# Instalar SQL Server Express
winget install Microsoft.SQLServer.2022.Express

# SQL Server Management Studio (SSMS)
winget install Microsoft.SQLServerManagementStudio
```

#### 4. Git
```powershell
# Instalar Git
winget install Git.Git

# Configurar
git config --global user.name "Seu Nome"
git config --global user.email "seu@email.com"

# Verificar
git --version
```

### Opcionais (Bom ter)

#### Postman (Testar APIs)
```powershell
winget install Postman.Postman
```

#### Docker Desktop (Para módulo Docker)
```powershell
winget install Docker.DockerDesktop
```

#### Node.js (Se for usar JavaScript)
```powershell
winget install OpenJS.NodeJS.LTS
```

---

## 🔧 Configuração do VS Code

### Extensões Recomendadas

Abra VS Code (`code .`) e instale:

```
1. C# (Microsoft) - ms-dotnettools.csharp
2. C# Dev Kit - ms-dotnettools.csdevkit
3. SQL Server (mssql) - ms-mssql.mssql
4. GitLens - eamodio.gitlens
5. Markdown All in One - yzhang.markdown-all-in-one
6. Docker - ms-azuretools.vscode-docker
7. Azure Pipelines - ms-azure-devops.azure-pipelines
```

### Instalação Rápida (PowerShell)
```powershell
# Instalar todas de uma vez
code --install-extension ms-dotnettools.csharp
code --install-extension ms-dotnettools.csdevkit
code --install-extension ms-mssql.mssql
code --install-extension eamodio.gitlens
code --install-extension yzhang.markdown-all-in-one
code --install-extension ms-azuretools.vscode-docker
code --install-extension ms-azure-devops.azure-pipelines
```

### Configurações Recomendadas

Arquivo: `.vscode/settings.json`
```json
{
  "editor.fontSize": 14,
  "editor.tabSize": 4,
  "editor.formatOnSave": true,
  "files.autoSave": "afterDelay",
  "files.autoSaveDelay": 1000,
  "terminal.integrated.defaultProfile.windows": "PowerShell",
  "markdown.preview.fontSize": 14
}
```

---

## 💾 Configuração do SQL Server

### Habilitar TCP/IP

1. Abrir **SQL Server Configuration Manager**
2. SQL Server Network Configuration → Protocols
3. Habilitar **TCP/IP**
4. Reiniciar serviço SQL Server

### String de Conexão

```
Server=localhost;Database=LojaExemplo;Trusted_Connection=True;
```

OU com usuário:
```
Server=localhost;Database=LojaExemplo;User Id=sa;Password=SuaSenha123!;
```

### Criar Banco de Exemplo

```powershell
# Abrir SSMS ou executar via sqlcmd
cd "05-SQL-Server"
sqlcmd -S localhost -i Setup.sql
```

---

## 🚀 Testando a Instalação

### Teste 1: .NET SDK
```powershell
# Criar projeto teste
dotnet new console -n TesteInstalacao
cd TesteInstalacao
dotnet run

# Deve mostrar: "Hello, World!"
```

### Teste 2: SQL Server
```powershell
# Testar conexão
sqlcmd -S localhost -Q "SELECT @@VERSION"

# Deve mostrar versão do SQL Server
```

### Teste 3: Git
```powershell
# Criar repo teste
mkdir teste-git
cd teste-git
git init
echo "teste" > teste.txt
git add .
git commit -m "teste"

# Deve criar commit com sucesso
```

### Teste 4: VS Code
```powershell
# Abrir VS Code
code .

# Deve abrir VS Code no diretório atual
```

---

## 📝 Configuração do Workspace

### 1. Clone/Baixe este Workspace

```powershell
# Se estiver no Git
git clone <url-do-repo>

# OU copie a pasta manualmente para
cd c:\repo\.net
```

### 2. Abra no VS Code

```powershell
cd c:\repo\.net
code .
```

### 3. Confie no Workspace

Quando VS Code perguntar "Do you trust the authors?", clique **Yes**

---

## 🎨 Personalização do Terminal

### PowerShell Profile

```powershell
# Editar profile
notepad $PROFILE

# Adicionar aliases úteis
Set-Alias -Name d -Value dotnet
Set-Alias -Name c -Value code
Set-Alias -Name g -Value git

# Salvar e recarregar
. $PROFILE
```

### Prompt Customizado

```powershell
# Instalar Oh My Posh (opcional)
winget install JanDeDobbeleer.OhMyPosh

# Configurar tema
oh-my-posh init pwsh --config "$env:POSH_THEMES_PATH\paradox.omp.json" | Invoke-Expression
```

---

## 🐳 Configuração Docker (Opcional)

### Instalar Docker Desktop

```powershell
winget install Docker.DockerDesktop
```

### Testar Instalação

```powershell
docker --version
docker run hello-world
```

### Configurar WSL 2 (se necessário)

```powershell
# Habilitar WSL
wsl --install

# Definir WSL 2 como padrão
wsl --set-default-version 2
```

---

## 🔐 Configuração de Senhas e Secrets

### Git Credentials

```powershell
# Salvar credenciais do Git
git config --global credential.helper wincred
```

### SQL Server SA Password

Se usar autenticação SQL:
```powershell
# Criar variável de ambiente (não commitar!)
$env:SA_PASSWORD = "SuaSenhaSegura123!"
```

### .gitignore

Arquivo `.gitignore` já criado para você! Não commite:
- Senhas
- Connection strings com credenciais
- Arquivos pessoais (MINHAS-NOTAS.md)

---

## ⚡ Atalhos do Teclado

### VS Code

| Ação | Atalho |
|------|--------|
| Terminal | `` Ctrl + ` `` |
| Command Palette | `Ctrl + Shift + P` |
| Quick Open | `Ctrl + P` |
| Buscar | `Ctrl + F` |
| Buscar global | `Ctrl + Shift + F` |
| Comentar linha | `Ctrl + /` |
| Salvar tudo | `Ctrl + K, S` |

### Windows

| Ação | Atalho |
|------|--------|
| Novo terminal | `Win + X, I` |
| Copiar caminho | `Shift + Click direito` |
| CMD admin | `Win + X, A` |

---

## 🆘 Troubleshooting

### Problema: .NET não reconhecido

```powershell
# Adicionar ao PATH manualmente
$env:Path += ";C:\Program Files\dotnet"

# OU reinicie o terminal
```

### Problema: SQL Server não conecta

```powershell
# Verificar se está rodando
Get-Service MSSQLSERVER

# Iniciar se estiver parado
Start-Service MSSQLSERVER

# Verificar porta
netstat -an | findstr 1433
```

### Problema: Git pede senha sempre

```powershell
# Usar credential helper
git config --global credential.helper wincred
```

### Problema: VS Code não abre

```powershell
# Verificar instalação
code --version

# Reinstalar se necessário
winget uninstall Microsoft.VisualStudioCode
winget install Microsoft.VisualStudioCode
```

---

## 📦 Comandos Úteis de Manutenção

### Atualizar Ferramentas

```powershell
# Atualizar winget
winget upgrade --all

# Atualizar .NET workloads
dotnet workload update

# Atualizar VS Code extensions
code --list-extensions | ForEach-Object { code --install-extension $_ }
```

### Limpar Cache

```powershell
# Limpar NuGet cache
dotnet nuget locals all --clear

# Limpar npm cache (se usar Node)
npm cache clean --force

# Limpar VS Code cache
Remove-Item "$env:APPDATA\Code\Cache" -Recurse -Force
```

---

## 🎯 Checklist de Instalação

Marque conforme instala:

### Essenciais
- [ ] Visual Studio Code OU Visual Studio 2022
- [ ] .NET SDK 8.0 (`dotnet --version` funciona)
- [ ] SQL Server Express
- [ ] SQL Server Management Studio (SSMS)
- [ ] Git (`git --version` funciona)

### Extensões VS Code
- [ ] C# (Microsoft)
- [ ] C# Dev Kit
- [ ] SQL Server (mssql)
- [ ] GitLens
- [ ] Markdown All in One

### Opcionais
- [ ] Postman
- [ ] Docker Desktop
- [ ] Node.js

### Configuração
- [ ] Git configurado (user.name e user.email)
- [ ] SQL Server rodando
- [ ] Workspace aberto no VS Code
- [ ] Todos os testes passaram

---

## 📞 Verificação Final

Execute este script para verificar tudo:

```powershell
# Script de verificação
Write-Host "=== Verificando Instalações ===" -ForegroundColor Cyan

# .NET
Write-Host "`n.NET SDK:" -ForegroundColor Yellow
dotnet --version

# Git
Write-Host "`nGit:" -ForegroundColor Yellow
git --version

# SQL Server
Write-Host "`nSQL Server:" -ForegroundColor Yellow
Get-Service MSSQLSERVER | Select-Object Name, Status

# VS Code
Write-Host "`nVS Code:" -ForegroundColor Yellow
code --version

Write-Host "`n=== Verificação Concluída! ===" -ForegroundColor Green
```

---

## 🎉 Pronto!

Se todos os testes passaram, você está **100% pronto** para começar seus estudos!

### Próximo Passo:
```powershell
# Abrir o workspace
cd c:\repo\.net
code .

# Começar pelo RESUMO
code RESUMO.md
```

---

<div align="center">

**⚙️ Ambiente Configurado com Sucesso! 🎉**

*Agora é só começar a estudar!*

**Boa sorte! 🚀**

</div>
