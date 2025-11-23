# 🏛️ POO e Princípios SOLID

## 🎯 Objetivos

- Dominar os 4 pilares da POO
- Compreender e aplicar cada princípio SOLID
- Reconhecer code smells e anti-patterns
- Saber quando aplicar cada princípio

## 📚 Os 4 Pilares da POO

### 1. **Encapsulamento**
Esconder detalhes internos e expor apenas o necessário

```csharp
public class ContaBancaria
{
    // Dados privados (encapsulados)
    private decimal _saldo;
    private string _numeroConta;

    // Propriedade pública com validação
    public decimal Saldo 
    { 
        get { return _saldo; }
        private set { _saldo = value; } // Setter privado
    }

    public void Depositar(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("Valor deve ser positivo");
            
        _saldo += valor;
    }

    public void Sacar(decimal valor)
    {
        if (valor > _saldo)
            throw new InvalidOperationException("Saldo insuficiente");
            
        _saldo -= valor;
    }
}
```

### 2. **Herança**
Reutilizar código através de hierarquias de classes

```csharp
public class Pessoa
{
    public string Nome { get; set; }
    public DateTime DataNascimento { get; set; }

    public int CalcularIdade()
    {
        return DateTime.Now.Year - DataNascimento.Year;
    }
}

public class Funcionario : Pessoa
{
    public string Matricula { get; set; }
    public decimal Salario { get; set; }

    public decimal CalcularSalarioAnual()
    {
        return Salario * 12;
    }
}

public class Gerente : Funcionario
{
    public decimal Bonus { get; set; }

    public new decimal CalcularSalarioAnual()
    {
        return (Salario * 12) + Bonus;
    }
}
```

### 3. **Polimorfismo**
Diferentes comportamentos com a mesma interface

```csharp
public abstract class Pagamento
{
    public abstract void ProcessarPagamento(decimal valor);
}

public class PagamentoCartao : Pagamento
{
    public override void ProcessarPagamento(decimal valor)
    {
        Console.WriteLine($"Processando cartão: R$ {valor}");
        // Lógica específica de cartão
    }
}

public class PagamentoBoleto : Pagamento
{
    public override void ProcessarPagamento(decimal valor)
    {
        Console.WriteLine($"Gerando boleto: R$ {valor}");
        // Lógica específica de boleto
    }
}

public class PagamentoPix : Pagamento
{
    public override void ProcessarPagamento(decimal valor)
    {
        Console.WriteLine($"Processando PIX: R$ {valor}");
        // Lógica específica de PIX
    }
}

// Uso polimórfico
void RealizarPagamento(Pagamento pagamento, decimal valor)
{
    pagamento.ProcessarPagamento(valor); // Comportamento varia por tipo
}
```

### 4. **Abstração**
Focar no essencial, esconder complexidade

```csharp
public interface INotificador
{
    void Notificar(string mensagem);
}

public class NotificadorEmail : INotificador
{
    public void Notificar(string mensagem)
    {
        // Complexidade de SMTP, autenticação, etc. escondida
        Console.WriteLine($"Email enviado: {mensagem}");
    }
}

public class NotificadorSMS : INotificador
{
    public void Notificar(string mensagem)
    {
        // Complexidade de API SMS escondida
        Console.WriteLine($"SMS enviado: {mensagem}");
    }
}
```

## 🎨 Princípios SOLID

### **S** - Single Responsibility Principle (SRP)
*Uma classe deve ter apenas uma razão para mudar*

❌ **Ruim:**
```csharp
public class Usuario
{
    public void Salvar()
    {
        // Valida dados
        // Conecta ao banco
        // Salva no banco
        // Envia email de confirmação
        // Registra log
    }
}
```

✅ **Bom:**
```csharp
public class Usuario
{
    public string Nome { get; set; }
    public string Email { get; set; }
}

public class UsuarioRepository
{
    public void Salvar(Usuario usuario)
    {
        // Apenas persiste dados
    }
}

public class UsuarioValidator
{
    public bool Validar(Usuario usuario)
    {
        // Apenas valida
        return !string.IsNullOrEmpty(usuario.Nome);
    }
}

public class EmailService
{
    public void EnviarEmailConfirmacao(Usuario usuario)
    {
        // Apenas envia email
    }
}
```

### **O** - Open/Closed Principle (OCP)
*Aberto para extensão, fechado para modificação*

❌ **Ruim:**
```csharp
public class CalculadoraDesconto
{
    public decimal Calcular(string tipoCliente, decimal valor)
    {
        if (tipoCliente == "Regular")
            return valor * 0.95m;
        else if (tipoCliente == "VIP")
            return valor * 0.90m;
        else if (tipoCliente == "Premium")
            return valor * 0.85m;
        
        return valor;
    }
}
```

✅ **Bom:**
```csharp
public interface ICalculadoraDesconto
{
    decimal Calcular(decimal valor);
}

public class DescontoRegular : ICalculadoraDesconto
{
    public decimal Calcular(decimal valor) => valor * 0.95m;
}

public class DescontoVIP : ICalculadoraDesconto
{
    public decimal Calcular(decimal valor) => valor * 0.90m;
}

public class DescontoPremium : ICalculadoraDesconto
{
    public decimal Calcular(decimal valor) => valor * 0.85m;
}

// Adicionar novo desconto não requer modificar código existente
```

### **L** - Liskov Substitution Principle (LSP)
*Subtipos devem ser substituíveis por seus tipos base*

❌ **Ruim:**
```csharp
public class Retangulo
{
    public virtual int Largura { get; set; }
    public virtual int Altura { get; set; }
}

public class Quadrado : Retangulo
{
    public override int Largura
    {
        set { base.Largura = base.Altura = value; }
    }
    
    public override int Altura
    {
        set { base.Largura = base.Altura = value; }
    }
}

// Quebra LSP:
void TestarArea(Retangulo r)
{
    r.Largura = 5;
    r.Altura = 4;
    Assert.Equal(20, r.Largura * r.Altura); // Falha para Quadrado!
}
```

✅ **Bom:**
```csharp
public abstract class Forma
{
    public abstract int CalcularArea();
}

public class Retangulo : Forma
{
    public int Largura { get; set; }
    public int Altura { get; set; }
    
    public override int CalcularArea() => Largura * Altura;
}

public class Quadrado : Forma
{
    public int Lado { get; set; }
    
    public override int CalcularArea() => Lado * Lado;
}
```

### **I** - Interface Segregation Principle (ISP)
*Clientes não devem depender de interfaces que não usam*

❌ **Ruim:**
```csharp
public interface IWorker
{
    void Work();
    void Eat();
    void Sleep();
}

public class Robot : IWorker
{
    public void Work() { /* OK */ }
    public void Eat() { /* Robô não come! */ }
    public void Sleep() { /* Robô não dorme! */ }
}
```

✅ **Bom:**
```csharp
public interface IWorkable
{
    void Work();
}

public interface IFeedable
{
    void Eat();
}

public interface ISleepable
{
    void Sleep();
}

public class Human : IWorkable, IFeedable, ISleepable
{
    public void Work() { }
    public void Eat() { }
    public void Sleep() { }
}

public class Robot : IWorkable
{
    public void Work() { }
}
```

### **D** - Dependency Inversion Principle (DIP)
*Dependa de abstrações, não de implementações concretas*

❌ **Ruim:**
```csharp
public class PedidoService
{
    private SqlServerRepository _repository = new SqlServerRepository();
    
    public void ProcessarPedido(Pedido pedido)
    {
        _repository.Salvar(pedido);
    }
}
```

✅ **Bom:**
```csharp
public interface IRepository<T>
{
    void Salvar(T entidade);
    T BuscarPorId(int id);
}

public class PedidoService
{
    private readonly IRepository<Pedido> _repository;
    
    // Injeção de dependência
    public PedidoService(IRepository<Pedido> repository)
    {
        _repository = repository;
    }
    
    public void ProcessarPedido(Pedido pedido)
    {
        _repository.Salvar(pedido);
    }
}

// Pode usar qualquer implementação
var service1 = new PedidoService(new SqlServerRepository<Pedido>());
var service2 = new PedidoService(new MongoRepository<Pedido>());
var service3 = new PedidoService(new InMemoryRepository<Pedido>());
```

## 🎯 Design Patterns Comuns

### Singleton
```csharp
public sealed class Configuracao
{
    private static Configuracao _instancia;
    private static readonly object _lock = new object();
    
    private Configuracao() { }
    
    public static Configuracao Instancia
    {
        get
        {
            if (_instancia == null)
            {
                lock (_lock)
                {
                    if (_instancia == null)
                        _instancia = new Configuracao();
                }
            }
            return _instancia;
        }
    }
}
```

### Factory
```csharp
public interface INotificacao
{
    void Enviar(string mensagem);
}

public class NotificacaoFactory
{
    public static INotificacao Criar(string tipo)
    {
        return tipo switch
        {
            "email" => new NotificacaoEmail(),
            "sms" => new NotificacaoSMS(),
            "push" => new NotificacaoPush(),
            _ => throw new ArgumentException("Tipo inválido")
        };
    }
}
```

### Repository Pattern
```csharp
public interface IRepository<T> where T : class
{
    T BuscarPorId(int id);
    IEnumerable<T> BuscarTodos();
    void Adicionar(T entidade);
    void Atualizar(T entidade);
    void Remover(int id);
}
```

## 📝 Perguntas Comuns em Entrevistas

1. **Explique os 4 pilares da POO**
2. **O que é SOLID? Explique cada princípio**
3. **Diferença entre Abstração e Encapsulamento?**
4. **Quando usar classe abstrata vs interface?**
5. **O que é injeção de dependência?**
6. **Explique o padrão Repository**
7. **Diferença entre composição e herança?**

## 🔗 Próximos Passos

Continue para: **03-AspNet-WebForms/** ou **04-WebAPI-RESTful/**
