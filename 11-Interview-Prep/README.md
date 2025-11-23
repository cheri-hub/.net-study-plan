# 🎯 Preparação para Entrevista Técnica .NET

## 📋 Checklist de Preparação

### ✅ Conhecimentos Essenciais (Requisitos)

- [ ] **C# Fundamentals**
  - [ ] Tipos de dados, variáveis e operadores
  - [ ] Estruturas de controle (if, switch, loops)
  - [ ] Coleções (List, Dictionary, Array)
  - [ ] LINQ (Where, Select, OrderBy, GroupBy)
  - [ ] Async/Await e programação assíncrona
  - [ ] Delegates, Events e Lambdas

- [ ] **POO e SOLID**
  - [ ] 4 Pilares: Encapsulamento, Herança, Polimorfismo, Abstração
  - [ ] Single Responsibility Principle (SRP)
  - [ ] Open/Closed Principle (OCP)
  - [ ] Liskov Substitution Principle (LSP)
  - [ ] Interface Segregation Principle (ISP)
  - [ ] Dependency Inversion Principle (DIP)

- [ ] **ASP.NET**
  - [ ] Web Forms: Controles, ViewState, PostBack
  - [ ] CSS: Seletores, Box Model, Flexbox/Grid
  - [ ] JavaScript: DOM, Events, Ajax

- [ ] **WebAPI / RESTful**
  - [ ] Verbos HTTP (GET, POST, PUT, DELETE)
  - [ ] Controllers e Routing
  - [ ] DTOs e validação
  - [ ] Códigos de status HTTP
  - [ ] Autenticação e autorização

- [ ] **SQL Server**
  - [ ] DML: SELECT, INSERT, UPDATE, DELETE
  - [ ] TCL: BEGIN TRANSACTION, COMMIT, ROLLBACK
  - [ ] JOINs: INNER, LEFT, RIGHT
  - [ ] Funções de agregação: COUNT, SUM, AVG
  - [ ] GROUP BY e HAVING
  - [ ] Subconsultas

- [ ] **Git**
  - [ ] Comandos básicos: add, commit, push, pull
  - [ ] Branches: criar, trocar, merge
  - [ ] Resolver conflitos
  - [ ] Workflows (Feature Branch, Gitflow)

- [ ] **Engenharia de Software**
  - [ ] Documentação de requisitos
  - [ ] Estimativas (Planning Poker, Story Points)
  - [ ] Testes: Unitários, Integração, E2E

### ⭐ Conhecimentos Diferenciais (Extras)

- [ ] **Docker**
  - [ ] Conceitos de containerização
  - [ ] Dockerfile para .NET
  - [ ] Docker Compose

- [ ] **Kubernetes**
  - [ ] Pods, Deployments, Services
  - [ ] Comandos kubectl básicos

- [ ] **CI/CD Azure DevOps**
  - [ ] Pipelines YAML
  - [ ] Build e Release
  - [ ] Artifacts

- [ ] **Metodologias Ágeis**
  - [ ] SCRUM: Sprint, Daily, Retrospectiva
  - [ ] Kanban: Fluxo contínuo, WIP limits

## 💬 Perguntas Técnicas Comuns

### C# e .NET

**1. Qual a diferença entre tipos por valor e por referência?**
<details>
<summary>Ver resposta</summary>

**Tipos por Valor:**
- Armazenados na stack
- Copiados por valor
- Exemplos: int, double, bool, struct
- Quando atribui, cria nova cópia

**Tipos por Referência:**
- Armazenados na heap
- Copiados por referência
- Exemplos: class, string, array, interface
- Quando atribui, ambos apontam para mesmo objeto

```csharp
// Valor
int a = 10;
int b = a;  // b é uma cópia
b = 20;     // a continua 10

// Referência
var lista1 = new List<int> { 1, 2, 3 };
var lista2 = lista1;  // mesma referência
lista2.Add(4);        // lista1 também tem 4 agora
```
</details>

**2. O que é LINQ e quais suas vantagens?**
<details>
<summary>Ver resposta</summary>

**LINQ** (Language Integrated Query) permite consultas sobre coleções de dados diretamente em C#.

**Vantagens:**
- Sintaxe declarativa e legível
- Type-safe (erros em tempo de compilação)
- Funciona com várias fontes (memória, BD, XML)
- IntelliSense no Visual Studio

```csharp
var numeros = new[] { 1, 2, 3, 4, 5 };

// Com LINQ
var pares = numeros.Where(n => n % 2 == 0);

// Sem LINQ
var pares = new List<int>();
foreach (var n in numeros)
    if (n % 2 == 0)
        pares.Add(n);
```
</details>

**3. Explique async/await**
<details>
<summary>Ver resposta</summary>

Permite operações assíncronas sem bloquear a thread.

```csharp
// Método assíncrono
public async Task<string> BuscarDadosAsync()
{
    // Libera thread durante a espera
    await Task.Delay(1000);
    return "Dados";
}

// Chamada
var dados = await BuscarDadosAsync();
```

**Benefícios:**
- Interface responsiva (não trava)
- Melhor uso de recursos
- Escalabilidade em servidores
</details>

### POO e SOLID

**4. Explique os 4 pilares da POO**
<details>
<summary>Ver resposta</summary>

1. **Encapsulamento**: Esconder detalhes internos
   ```csharp
   private decimal _saldo;
   public decimal Saldo => _saldo;
   ```

2. **Herança**: Reutilizar código
   ```csharp
   class Gerente : Funcionario { }
   ```

3. **Polimorfismo**: Diferentes comportamentos
   ```csharp
   override void CalcularSalario() { }
   ```

4. **Abstração**: Focar no essencial
   ```csharp
   interface INotificador { void Notificar(); }
   ```
</details>

**5. O que é Dependency Injection?**
<details>
<summary>Ver resposta</summary>

Padrão onde dependências são fornecidas externamente, não criadas internamente.

```csharp
// ❌ Ruim: Cria dependência internamente
public class PedidoService
{
    private Repository _repo = new Repository();
}

// ✅ Bom: Recebe dependência
public class PedidoService
{
    private readonly IRepository _repo;
    
    public PedidoService(IRepository repo)
    {
        _repo = repo;
    }
}
```

**Benefícios:**
- Facilita testes (mock)
- Baixo acoplamento
- Flexibilidade
</details>

### SQL Server

**6. Diferença entre INNER JOIN e LEFT JOIN?**
<details>
<summary>Ver resposta</summary>

**INNER JOIN**: Retorna apenas registros com correspondência em ambas as tabelas
```sql
SELECT c.Nome, p.Total
FROM Clientes c
INNER JOIN Pedidos p ON c.Id = p.ClienteId;
-- Retorna apenas clientes QUE FIZERAM pedidos
```

**LEFT JOIN**: Retorna todos da esquerda, mesmo sem correspondência
```sql
SELECT c.Nome, COUNT(p.Id) AS TotalPedidos
FROM Clientes c
LEFT JOIN Pedidos p ON c.Id = p.ClienteId
GROUP BY c.Nome;
-- Retorna TODOS os clientes, mesmo sem pedidos
```
</details>

**7. O que são transações e por que usá-las?**
<details>
<summary>Ver resposta</summary>

Transações garantem que várias operações sejam executadas como uma unidade atômica.

```sql
BEGIN TRANSACTION;

    UPDATE ContaBancaria SET Saldo = Saldo - 100 WHERE Id = 1;
    UPDATE ContaBancaria SET Saldo = Saldo + 100 WHERE Id = 2;

COMMIT;  -- Confirma ambas ou...
ROLLBACK; -- Desfaz ambas se houver erro
```

**Propriedades ACID:**
- **A**tomicity: Tudo ou nada
- **C**onsistency: Estado válido
- **I**solation: Transações isoladas
- **D**urability: Mudanças permanentes
</details>

### WebAPI

**8. O que é REST?**
<details>
<summary>Ver resposta</summary>

**REST** (Representational State Transfer) é um estilo arquitetural para APIs.

**Princípios:**
- Stateless (sem estado)
- Client-Server
- Cacheable
- Uniform Interface

**Verbos HTTP:**
- GET: Buscar
- POST: Criar
- PUT: Atualizar completo
- PATCH: Atualizar parcial
- DELETE: Remover

**Exemplo:**
```
GET    /api/produtos      → Lista todos
GET    /api/produtos/1    → Busca por ID
POST   /api/produtos      → Cria novo
PUT    /api/produtos/1    → Atualiza
DELETE /api/produtos/1    → Remove
```
</details>

**9. Por que usar DTOs?**
<details>
<summary>Ver resposta</summary>

**DTO** (Data Transfer Object) separa modelo de domínio da API.

**Benefícios:**
- Segurança: Não expõe dados internos
- Flexibilidade: API diferente do banco
- Validação: Controle específico
- Performance: Reduz dados trafegados

```csharp
// Entidade (banco)
public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public decimal Preco { get; set; }
    public DateTime DataCriacao { get; set; }
    public string UsuarioCriacao { get; set; }
}

// DTO (API)
public class ProdutoDTO
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public decimal Preco { get; set; }
}
```
</details>

### Git

**10. Como resolver conflitos no Git?**
<details>
<summary>Ver resposta</summary>

```bash
# 1. Tentar merge
git merge feature-branch
# CONFLICT!

# 2. Ver arquivos em conflito
git status

# 3. Abrir arquivo
# <<<<<<< HEAD
# código atual
# =======
# código da branch
# >>>>>>> feature-branch

# 4. Editar manualmente, escolher versão

# 5. Adicionar e commitar
git add arquivo.txt
git commit -m "resolve: conflito no arquivo"
```
</details>

## 🧠 Desafios de Código

### Desafio 1: FizzBuzz
```csharp
// Imprima números de 1 a 100
// Múltiplos de 3: "Fizz"
// Múltiplos de 5: "Buzz"
// Múltiplos de ambos: "FizzBuzz"

void FizzBuzz()
{
    for (int i = 1; i <= 100; i++)
    {
        if (i % 15 == 0) Console.WriteLine("FizzBuzz");
        else if (i % 3 == 0) Console.WriteLine("Fizz");
        else if (i % 5 == 0) Console.WriteLine("Buzz");
        else Console.WriteLine(i);
    }
}
```

### Desafio 2: Palíndromo
```csharp
bool EhPalindromo(string texto)
{
    var limpo = texto.Replace(" ", "").ToLower();
    return limpo == new string(limpo.Reverse().ToArray());
}

// Teste
EhPalindromo("Ame a ema");  // true
```

### Desafio 3: Fibonacci
```csharp
IEnumerable<int> Fibonacci(int n)
{
    int a = 0, b = 1;
    for (int i = 0; i < n; i++)
    {
        yield return a;
        (a, b) = (b, a + b);
    }
}

// Teste
var fib = Fibonacci(10);  // 0, 1, 1, 2, 3, 5, 8, 13, 21, 34
```

## 📚 Tópicos para Revisar Antes da Entrevista

### 1 Dia Antes
- [ ] Revisar SOLID
- [ ] Praticar SQL JOINs
- [ ] Revisar comandos Git
- [ ] Ler sobre a empresa

### 1 Hora Antes
- [ ] Revisar seus projetos
- [ ] Preparar exemplos reais
- [ ] Revisar perguntas comportamentais

## 💡 Dicas para a Entrevista

### Técnicas
1. **Pense em voz alta**: Explique seu raciocínio
2. **Faça perguntas**: Clarifique requisitos
3. **Comece simples**: Solução básica primeiro
4. **Otimize depois**: Melhore se houver tempo
5. **Teste seu código**: Pense em edge cases

### Comportamentais
1. **Use STAR**: Situation, Task, Action, Result
2. **Seja honesto**: Se não sabe, diga mas mostre interesse
3. **Mostre aprendizado**: Como superou desafios
4. **Faça perguntas**: Sobre time, projetos, tecnologias

## 📝 Perguntas para Fazer ao Entrevistador

1. Qual a stack de tecnologias usada?
2. Como é o processo de desenvolvimento? (Metodologia ágil?)
3. Como é o time? Quantos desenvolvedores?
4. Quais os principais desafios técnicos atuais?
5. Há oportunidade de aprendizado e crescimento?
6. Como é o processo de code review?
7. Próximos passos do processo seletivo?

## 🎯 Simulação de Entrevista

### Cenário: Sistema de E-commerce

**Pergunta**: "Como você arquitetaria um sistema de carrinho de compras?"

<details>
<summary>Ver abordagem</summary>

**1. Clarificar requisitos:**
- Quantos usuários simultâneos?
- Dados devem persistir entre sessões?
- Integrações com pagamento?

**2. Propor arquitetura:**
```
Frontend (Web/Mobile)
    ↓
API Gateway
    ↓
Microserviços:
  - Cart Service
  - Product Service
  - Payment Service
    ↓
Databases:
  - Redis (cache de carrinho)
  - SQL Server (produtos, pedidos)
```

**3. Implementação básica:**
```csharp
public class CarrinhoService
{
    private readonly IDistributedCache _cache;
    
    public async Task AdicionarItemAsync(string userId, Produto produto)
    {
        var carrinho = await ObterCarrinhoAsync(userId);
        carrinho.Itens.Add(new ItemCarrinho 
        { 
            ProdutoId = produto.Id, 
            Quantidade = 1 
        });
        await SalvarCarrinhoAsync(userId, carrinho);
    }
}
```

**4. Considerações:**
- Escalabilidade: Cache distribuído (Redis)
- Segurança: Autenticação JWT
- Performance: CDN para imagens
- Observabilidade: Logs e métricas
</details>

---

## ✅ Checklist Final

**1 dia antes:**
- [ ] Revisar todos os READMEs deste workspace
- [ ] Executar os exemplos de código
- [ ] Resolver pelo menos 5 exercícios
- [ ] Preparar perguntas para o entrevistador

**No dia:**
- [ ] Testar equipamento (câmera, microfone)
- [ ] Ter água por perto
- [ ] Papel e caneta para anotações
- [ ] Estar em lugar tranquilo

**Durante a entrevista:**
- [ ] Respirar fundo e manter a calma
- [ ] Ouvir atentamente as perguntas
- [ ] Pedir esclarecimentos se necessário
- [ ] Mostrar entusiasmo e interesse

---

## 🚀 Boa Sorte!

Você está preparado! Confie no seu conhecimento e mostre sua paixão por tecnologia.

**Lembre-se:**
- Seja você mesmo
- Mostre vontade de aprender
- Compartilhe suas experiências
- Faça boas perguntas

**Sucesso na sua entrevista! 💪**
