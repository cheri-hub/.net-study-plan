# 🎯 Exercícios Práticos de Git

## Como usar este guia

Execute os comandos na sequência para praticar Git em cenários reais.

## 📝 Exercício 1: Básico - Primeiro Repositório

```bash
# 1. Criar pasta e inicializar repositório
mkdir meu-primeiro-repo
cd meu-primeiro-repo
git init

# 2. Configurar usuário (se ainda não configurou)
git config user.name "Seu Nome"
git config user.email "seu@email.com"

# 3. Criar primeiro arquivo
echo "# Meu Primeiro Repositório" > README.md
git status

# 4. Adicionar ao stage e commitar
git add README.md
git commit -m "feat: adiciona README inicial"

# 5. Ver histórico
git log
git log --oneline
```

**✅ Checkpoint:** Você criou seu primeiro repositório e commit!

---

## 📝 Exercício 2: Trabalhando com Branches

```bash
# 1. Ver branches atuais
git branch

# 2. Criar e mudar para nova branch
git checkout -b feature/login

# 3. Criar arquivo de funcionalidade
echo "Login page" > login.html
git add login.html
git commit -m "feat: adiciona página de login"

# 4. Criar mais arquivos
echo "function login() { }" > login.js
git add login.js
git commit -m "feat: adiciona lógica de login"

# 5. Voltar para main
git checkout main

# 6. Ver que o arquivo não existe na main
ls

# 7. Ver diferenças entre branches
git diff main feature/login

# 8. Fazer merge da feature na main
git merge feature/login

# 9. Verificar que agora os arquivos existem
ls

# 10. Deletar branch feature
git branch -d feature/login
```

**✅ Checkpoint:** Você trabalhou com branches e merge!

---

## 📝 Exercício 3: Simulando Conflito e Resolução

```bash
# 1. Criar arquivo compartilhado
echo "Versão original" > arquivo-comum.txt
git add arquivo-comum.txt
git commit -m "feat: adiciona arquivo comum"

# 2. Criar branch 1
git checkout -b branch-1
echo "Alteração da branch 1" > arquivo-comum.txt
git add arquivo-comum.txt
git commit -m "feat: altera arquivo na branch 1"

# 3. Voltar para main e criar branch 2
git checkout main
git checkout -b branch-2
echo "Alteração da branch 2" > arquivo-comum.txt
git add arquivo-comum.txt
git commit -m "feat: altera arquivo na branch 2"

# 4. Fazer merge da branch-1 na main (sem conflito)
git checkout main
git merge branch-1

# 5. Tentar merge da branch-2 (vai dar conflito!)
git merge branch-2
# CONFLITO!

# 6. Ver status
git status

# 7. Abrir arquivo e resolver conflito
# Edite arquivo-comum.txt manualmente
# Escolha qual versão manter ou combine ambas

# 8. Após resolver, adicionar e commitar
git add arquivo-comum.txt
git commit -m "resolve: conflito no arquivo-comum.txt"

# 9. Limpar branches
git branch -d branch-1
git branch -d branch-2
```

**✅ Checkpoint:** Você resolveu seu primeiro conflito!

---

## 📝 Exercício 4: Usando Stash

```bash
# 1. Fazer alterações sem commitar
echo "Trabalho em progresso" > wip.txt
git add wip.txt

# 2. Precisar mudar de branch urgentemente
git status
# Ops! Tenho alterações não commitadas

# 3. Guardar alterações no stash
git stash save "WIP: novo arquivo"

# 4. Verificar que está limpo
git status

# 5. Mudar de branch (ou fazer outra coisa)
git checkout -b hotfix
echo "Correção urgente" > fix.txt
git add fix.txt
git commit -m "fix: correção urgente"

# 6. Voltar para branch original
git checkout main

# 7. Restaurar trabalho do stash
git stash list
git stash pop

# 8. Verificar que o arquivo voltou
git status
```

**✅ Checkpoint:** Você usou stash para guardar trabalho temporário!

---

## 📝 Exercício 5: Desfazendo Alterações

```bash
# 1. Criar commits
echo "Conteúdo 1" > arquivo1.txt
git add arquivo1.txt
git commit -m "feat: adiciona arquivo1"

echo "Conteúdo 2" > arquivo2.txt
git add arquivo2.txt
git commit -m "feat: adiciona arquivo2"

echo "Conteúdo 3" > arquivo3.txt
git add arquivo3.txt
git commit -m "feat: adiciona arquivo3"

# 2. Ver histórico
git log --oneline

# 3. Desfazer último commit (mantém alterações)
git reset --soft HEAD~1
git status
# arquivo3.txt está no stage

# 4. Re-commitar com mensagem melhor
git commit -m "feat: adiciona arquivo3 com documentação"

# 5. Fazer alteração errada
echo "Conteúdo errado" > arquivo1.txt
git status

# 6. Descartar alteração
git restore arquivo1.txt
# ou: git checkout -- arquivo1.txt

# 7. Verificar que voltou ao normal
cat arquivo1.txt
```

**✅ Checkpoint:** Você aprendeu a desfazer alterações!

---

## 📝 Exercício 6: Gitflow Simulado

```bash
# 1. Criar estrutura Gitflow
git checkout -b develop
git push -u origin develop  # Se tiver remoto

# 2. Criar feature
git checkout develop
git checkout -b feature/carrinho-compras
echo "Carrinho de compras" > carrinho.html
git add carrinho.html
git commit -m "feat: adiciona carrinho de compras"

# 3. Finalizar feature
git checkout develop
git merge feature/carrinho-compras
git branch -d feature/carrinho-compras

# 4. Criar release
git checkout -b release/1.0.0
echo "v1.0.0" > VERSION
git add VERSION
git commit -m "chore: versão 1.0.0"

# 5. Finalizar release
git checkout main
git merge release/1.0.0
git tag v1.0.0
git checkout develop
git merge release/1.0.0
git branch -d release/1.0.0

# 6. Simular hotfix
git checkout main
git checkout -b hotfix/bug-critico
echo "Correção aplicada" > fix.txt
git add fix.txt
git commit -m "fix: corrige bug crítico"

# 7. Finalizar hotfix
git checkout main
git merge hotfix/bug-critico
git tag v1.0.1
git checkout develop
git merge hotfix/bug-critico
git branch -d hotfix/bug-critico
```

**✅ Checkpoint:** Você aplicou o workflow Gitflow!

---

## 📝 Exercício 7: Trabalhando com Remoto (GitHub)

```bash
# 1. Criar repositório no GitHub
# (Faça isso na interface web do GitHub)

# 2. Adicionar remoto ao repositório local
git remote add origin https://github.com/seu-usuario/seu-repo.git

# 3. Verificar remoto
git remote -v

# 4. Enviar para remoto
git push -u origin main

# 5. Criar e enviar branch
git checkout -b feature/nova-funcionalidade
echo "Nova funcionalidade" > feature.txt
git add feature.txt
git commit -m "feat: nova funcionalidade"
git push -u origin feature/nova-funcionalidade

# 6. Simular trabalho colaborativo
# (Faça alteração no GitHub pela web)

# 7. Baixar alterações
git checkout main
git pull origin main

# 8. Atualizar branch feature com main
git checkout feature/nova-funcionalidade
git merge main
```

**✅ Checkpoint:** Você trabalhou com repositório remoto!

---

## 🎯 Desafios Avançados

### Desafio 1: Rebase Interativo
```bash
# Fazer vários commits pequenos
git commit -m "feat: parte 1"
git commit -m "feat: parte 2"
git commit -m "feat: parte 3"

# Combinar em um único commit
git rebase -i HEAD~3
# Escolha 'squash' para os commits 2 e 3
```

### Desafio 2: Cherry-pick
```bash
# Pegar commit específico de outra branch
git log feature-branch --oneline
git cherry-pick abc123
```

### Desafio 3: Bisect (Encontrar bug)
```bash
# Iniciar bisect
git bisect start
git bisect bad          # Commit atual está com bug
git bisect good v1.0.0  # Esta versão estava boa

# Git vai testando commits
# Para cada commit, teste e marque:
git bisect good   # ou
git bisect bad

# Quando encontrar, resetar
git bisect reset
```

---

## 📊 Resumo de Comandos por Categoria

### Básicos
- `git init`, `git clone`
- `git add`, `git commit`
- `git status`, `git log`

### Branches
- `git branch`, `git checkout`, `git switch`
- `git merge`, `git rebase`

### Remotos
- `git remote`, `git push`, `git pull`, `git fetch`

### Desfazer
- `git reset`, `git restore`, `git revert`

### Temporário
- `git stash`

### Avançados
- `git cherry-pick`, `git bisect`, `git rebase -i`

---

**🎉 Parabéns!** Você completou todos os exercícios práticos de Git!

Continue praticando no seu dia a dia e consulte este guia sempre que precisar.
