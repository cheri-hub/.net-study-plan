# 🚀 Guia Rápido - Como Usar Este Workspace

## 📂 Estrutura do Workspace

```
c:\repo\.net\
├── README.md                          ← Comece aqui!
├── PLANO-DE-ESTUDOS.md               ← Seu roteiro de 2 semanas
├── COMANDOS-UTEIS.md                 ← Este arquivo
│
├── 01-CSharp-Fundamentals/           ← C# e LINQ
│   ├── README.md
│   ├── Program.cs                    ← Executável
│   ├── Exercises.cs
│   └── Solutions.cs
│
├── 02-POO-SOLID/                     ← Programação Orientada a Objetos
│   ├── README.md
│   └── Program.cs                    ← Executável
│
├── 03-AspNet-WebForms/               ← Web Forms (revisão rápida)
│   └── README.md
│
├── 04-WebAPI-RESTful/                ← APIs REST
│   ├── README.md
│   ├── Program.cs                    ← Executável (precisa compilar)
│   └── Controllers/
│       └── ProdutosController.cs
│
├── 05-SQL-Server/                    ← Banco de dados
│   ├── README.md
│   ├── Setup.sql                     ← Execute primeiro
│   └── Exercises.sql
│
├── 06-Git-Exercises/                 ← Controle de versão
│   ├── README.md
│   └── Exercises.md                  ← Exercícios práticos
│
├── 07-Engenharia-Software/           ← Requisitos e testes
│   └── README.md
│
├── 08-Docker-Kubernetes/             ← Containerização
│   └── README.md
│
├── 09-CI-CD-Azure/                   ← DevOps
│   └── README.md
│
├── 10-Metodologias-Ageis/            ← SCRUM e Kanban
│   └── README.md
│
└── 11-Interview-Prep/                ← Preparação final
    └── README.md
```

## 🎯 Por Onde Começar?

### 1️⃣ Primeiro Contato (Agora)
```powershell
# Ler o README principal
code README.md

# Ler o plano de estudos
code PLANO-DE-ESTUDOS.md
```

### 2️⃣ Começar a Estudar

#### Opção 1: Seguir o Plano de Estudos
```powershell
# Dia 1: C# Fundamentals
cd "01-CSharp-Fundamentals"
code .
```

#### Opção 2: Ir Direto para Pontos Fracos
```powershell
# Se precisa revisar SQL
cd "05-SQL-Server"
code .

# Se precisa revisar POO
cd "02-POO-SOLID"
code .
```

## 🏃 Executando os Exemplos

### C# Fundamentals

```powershell
cd "01-CSharp-Fundamentals"

# Criar projeto console (se necessário)
dotnet new console -n CSharpFundamentals

# Copiar Program.cs para o projeto
# Então executar:
dotnet run
```

### POO e SOLID

```powershell
cd "02-POO-SOLID"

# Criar projeto e executar
dotnet new console -n POO_SOLID
# Copiar Program.cs
dotnet run
```

### WebAPI RESTful

```powershell
cd "04-WebAPI-RESTful"

# Criar projeto WebAPI
dotnet new webapi -n WebAPIRESTful

# Copiar arquivos Controllers/ProdutosController.cs e Program.cs

# Executar
dotnet run

# Acesse no navegador:
# https://localhost:5001
```

### SQL Server

```powershell
# Opção 1: SQL Server Management Studio (SSMS)
# - Abra o SSMS
# - Conecte ao servidor
# - Abra Setup.sql
# - Execute (F5)

# Opção 2: sqlcmd (linha de comando)
sqlcmd -S localhost -U sa -P SuaSenha
# Copie e cole os comandos do Setup.sql
```

## 📝 Dicas para Estudar Cada Módulo

### Lendo os READMEs

```powershell
# Abrir no VS Code com preview de Markdown
code README.md

# Ou abrir no navegador
# No VS Code: Ctrl+Shift+V (preview)
# Ou: Ctrl+K V (preview lado a lado)
```

### Fazendo Anotações

```powershell
# Criar arquivo de notas pessoais
New-Item "MINHAS-NOTAS.md" -ItemType File
code MINHAS-NOTAS.md
```

### Testando Código

```powershell
# C# Script rápido (sem criar projeto)
# Instale dotnet-script:
dotnet tool install -g dotnet-script

# Então pode executar arquivos .csx
dotnet script meu-teste.csx
```

## 🔍 Buscando Conteúdo

### PowerShell

```powershell
# Buscar palavra em todos os arquivos
Get-ChildItem -Recurse -Filter "*.md" | Select-String "LINQ"

# Listar todos os READMEs
Get-ChildItem -Recurse -Filter "README.md"

# Contar linhas de código
Get-ChildItem -Recurse -Include *.cs | Get-Content | Measure-Object -Line
```

## 📚 Recursos Externos Recomendados

### Documentação Oficial
```powershell
# Abrir links (no navegador padrão)
start https://learn.microsoft.com/dotnet
start https://learn.microsoft.com/dotnet/csharp
start https://learn.microsoft.com/aspnet/core
```

### Praticar Online

- **C# Online**: https://dotnetfiddle.net
- **SQL Online**: https://sqliteonline.com
- **Git Exercises**: https://learngitbranching.js.org

## 🎓 Modo de Estudo Recomendado

### Sessão de Estudo Típica (2 horas)

```powershell
# 1. Abrir módulo do dia (15 min)
cd "01-CSharp-Fundamentals"
code README.md

# 2. Ler e fazer anotações (30 min)
# - Leia o README
# - Anote conceitos importantes
# - Marque dúvidas

# 3. Ver exemplos (30 min)
code Program.cs
# Execute e experimente modificar

# 4. Fazer exercícios (30 min)
code Exercises.cs
# Tente resolver sem olhar soluções

# 5. Revisar soluções (15 min)
code Solutions.cs
# Compare com suas soluções
```

## 🧪 Testando Seu Conhecimento

### Auto-avaliação

```markdown
Após cada módulo, responda:

1. Consigo explicar os conceitos principais? (Sim/Não)
2. Consegui fazer os exercícios sozinho? (Sim/Não)
3. Tenho dúvidas específicas? (Liste-as)
4. Preciso revisar novamente? (Sim/Não)

Se 2+ respostas negativas: revisar antes de continuar
```

## 📱 Usando em Diferentes Contextos

### No Computador
```powershell
# VS Code (recomendado)
code .

# Visual Studio (se preferir IDE completa)
# Criar solution e adicionar projetos
```

### No Celular/Tablet
```markdown
- Use GitHub para ver os READMEs
- App de Markdown reader
- OneNote/Notion para anotações sincronizadas
```

## 🆘 Troubleshooting

### "Comando não encontrado"

```powershell
# Instalar .NET SDK (se não tiver)
winget install Microsoft.DotNet.SDK.8

# Verificar instalação
dotnet --version
```

### "Erro ao executar código"

```powershell
# Limpar e rebuildar
dotnet clean
dotnet build

# Ver erros detalhados
dotnet build --verbosity detailed
```

### "SQL Server não conecta"

```powershell
# Verificar se está rodando
Get-Service MSSQLSERVER

# Iniciar serviço
Start-Service MSSQLSERVER
```

## 💡 Dicas Finais

### Organização

```powershell
# Criar pasta para seus exercícios
New-Item "meus-exercicios" -ItemType Directory
cd meus-exercicios

# Git para suas anotações
git init
git add .
git commit -m "Minhas anotações de estudo"
```

### Revisão

```markdown
Revise regularmente:
- Fim de cada dia: 15 min revisão
- Fim de semana: 1 hora revisão da semana
- Antes da entrevista: 30 min cada tópico principal
```

### Atalhos Úteis VS Code

- `Ctrl + P`: Buscar arquivo
- `Ctrl + Shift + F`: Buscar em todos os arquivos
- `Ctrl + K Ctrl + 0`: Fechar todas as seções
- `Ctrl + K Ctrl + J`: Abrir todas as seções
- `Ctrl + Shift + V`: Preview Markdown

---

## 📞 Precisa de Ajuda?

### Recursos
- Documentação oficial Microsoft Learn
- Stack Overflow (português ou inglês)
- GitHub Issues (projetos relacionados)
- Comunidades: Discord, Reddit r/dotnet

---

**Pronto para começar? Execute:**

```powershell
# Ver estrutura completa
tree /F

# Abrir workspace no VS Code
code .

# Começar pelo README principal
code README.md
```

**Boa sorte nos estudos! 🚀📚**
