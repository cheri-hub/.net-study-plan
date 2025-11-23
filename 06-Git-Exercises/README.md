# 📦 Git - Controle de Versão

## 🎯 Objetivos

- Dominar comandos básicos do Git
- Entender branches e merge
- Resolver conflitos
- Trabalhar com repositórios remotos
- Boas práticas de commits

## 📚 Comandos Essenciais

### Configuração Inicial

```bash
# Configurar nome e email
git config --global user.name "Seu Nome"
git config --global user.email "seu@email.com"

# Ver configurações
git config --list

# Configurar editor padrão
git config --global core.editor "code --wait"
```

### Iniciar Repositório

```bash
# Criar novo repositório
git init

# Clonar repositório existente
git clone https://github.com/usuario/repositorio.git

# Ver status
git status

# Ver histórico
git log
git log --oneline
git log --graph --oneline --all
```

### Comandos Básicos

```bash
# Adicionar arquivos ao stage
git add arquivo.txt
git add .                    # Adiciona todos
git add *.cs                 # Adiciona por padrão

# Remover do stage
git reset arquivo.txt
git reset                    # Remove todos

# Commit
git commit -m "Mensagem do commit"
git commit -am "Add e commit juntos"  # Apenas arquivos já rastreados

# Desfazer último commit (mantém alterações)
git reset --soft HEAD~1

# Desfazer último commit (descarta alterações)
git reset --hard HEAD~1

# Ver diferenças
git diff                     # Mudanças não staged
git diff --staged            # Mudanças staged
git diff HEAD                # Todas as mudanças
```

### Branches

```bash
# Listar branches
git branch
git branch -a                # Inclui remotos

# Criar branch
git branch nome-da-branch

# Mudar de branch
git checkout nome-da-branch
git switch nome-da-branch    # Comando mais novo

# Criar e mudar de branch
git checkout -b nova-branch
git switch -c nova-branch

# Deletar branch
git branch -d nome-da-branch
git branch -D nome-da-branch  # Forçar deleção

# Renomear branch
git branch -m novo-nome
```

### Merge e Rebase

```bash
# Merge (na branch de destino)
git checkout main
git merge feature-branch

# Abortar merge em conflito
git merge --abort

# Rebase
git checkout feature-branch
git rebase main

# Continuar rebase após resolver conflitos
git add .
git rebase --continue

# Abortar rebase
git rebase --abort
```

### Repositórios Remotos

```bash
# Adicionar remoto
git remote add origin https://github.com/usuario/repo.git

# Ver remotos
git remote -v

# Enviar para remoto
git push origin main
git push -u origin main      # Define upstream

# Baixar do remoto
git pull origin main
git fetch origin             # Apenas baixa, não faz merge

# Clonar branch específico
git clone -b nome-branch url
```

### Stash (Guardar alterações temporariamente)

```bash
# Guardar alterações
git stash
git stash save "Descrição"

# Listar stashes
git stash list

# Aplicar stash
git stash apply              # Mantém o stash
git stash pop                # Remove o stash

# Remover stash
git stash drop stash@{0}
git stash clear              # Remove todos
```

### Tags

```bash
# Criar tag
git tag v1.0.0
git tag -a v1.0.0 -m "Versão 1.0.0"

# Listar tags
git tag

# Enviar tags
git push origin v1.0.0
git push origin --tags       # Todas as tags

# Deletar tag
git tag -d v1.0.0
git push origin --delete v1.0.0
```

## 🌿 Workflows Comuns

### Feature Branch Workflow

```bash
# 1. Atualizar main
git checkout main
git pull origin main

# 2. Criar feature branch
git checkout -b feature/nova-funcionalidade

# 3. Desenvolver e commitar
git add .
git commit -m "feat: adiciona nova funcionalidade"

# 4. Enviar para remoto
git push -u origin feature/nova-funcionalidade

# 5. Criar Pull Request no GitHub/GitLab

# 6. Após aprovação, merge na main
git checkout main
git merge feature/nova-funcionalidade
git push origin main

# 7. Deletar branch
git branch -d feature/nova-funcionalidade
git push origin --delete feature/nova-funcionalidade
```

### Gitflow Workflow

```bash
# Branches principais: main, develop

# Feature
git checkout develop
git checkout -b feature/login
# ... desenvolver ...
git checkout develop
git merge feature/login
git branch -d feature/login

# Release
git checkout develop
git checkout -b release/1.0.0
# ... ajustes finais ...
git checkout main
git merge release/1.0.0
git tag v1.0.0
git checkout develop
git merge release/1.0.0
git branch -d release/1.0.0

# Hotfix
git checkout main
git checkout -b hotfix/bug-critico
# ... corrigir bug ...
git checkout main
git merge hotfix/bug-critico
git tag v1.0.1
git checkout develop
git merge hotfix/bug-critico
git branch -d hotfix/bug-critico
```

## 🔧 Resolver Conflitos

```bash
# 1. Tentar merge/rebase
git merge feature-branch
# CONFLICT (content): Merge conflict in arquivo.txt

# 2. Ver arquivos em conflito
git status

# 3. Abrir arquivo e resolver manualmente
# <<<<<<< HEAD
# código da branch atual
# =======
# código da branch que está sendo merged
# >>>>>>> feature-branch

# 4. Após resolver
git add arquivo.txt
git commit -m "resolve: conflito no arquivo.txt"
```

## ✅ Boas Práticas

### Mensagens de Commit

```bash
# Padrão Conventional Commits
feat: adiciona nova funcionalidade
fix: corrige bug no login
docs: atualiza README
style: formata código
refactor: refatora função X
test: adiciona testes
chore: atualiza dependências

# Exemplos completos
git commit -m "feat: adiciona autenticação JWT"
git commit -m "fix: corrige erro de validação no formulário"
git commit -m "docs: adiciona documentação da API"
```

### .gitignore

```gitignore
# Visual Studio
.vs/
*.user
*.suo
bin/
obj/

# .NET
*.dll
*.exe
*.pdb

# Pacotes
packages/
node_modules/

# Arquivos de configuração sensíveis
appsettings.Development.json
*.env
```

## 🎯 Cenários Práticos

### Cenário 1: Desfazer alterações
```bash
# Descartar mudanças não commitadas
git checkout -- arquivo.txt
git restore arquivo.txt

# Desfazer último commit mas manter alterações
git reset --soft HEAD~1

# Voltar para um commit específico
git reset --hard abc123
```

### Cenário 2: Atualizar branch com main
```bash
# Opção 1: Merge
git checkout feature-branch
git merge main

# Opção 2: Rebase (histórico mais limpo)
git checkout feature-branch
git rebase main
```

### Cenário 3: Cherry-pick (pegar commit específico)
```bash
git checkout main
git cherry-pick abc123
```

## 📝 Exercícios

Veja `Exercises.md` para exercícios práticos de Git!

## 📖 Comandos de Referência Rápida

```bash
# Ver últimas alterações
git log -p -2

# Ver quem modificou cada linha
git blame arquivo.txt

# Buscar no histórico
git log --grep="palavra-chave"

# Ver alterações em commit específico
git show abc123

# Comparar branches
git diff main..feature-branch

# Listar arquivos em commit
git diff-tree --no-commit-id --name-only -r abc123
```

## 🔗 Próximos Passos

Continue para: **07-Engenharia-Software/** ou **11-Interview-Prep/**
