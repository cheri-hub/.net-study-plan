# 📘 Fundamentos de C# e .NET

## 🎯 Objetivos de Aprendizado

- Dominar sintaxe básica de C#
- Entender tipos de dados e coleções
- Trabalhar com LINQ
- Compreender delegates, events e lambdas
- Async/Await e programação assíncrona

## 📚 Tópicos Cobertos

### 1. Tipos de Dados e Variáveis
```csharp
// Tipos por valor
int idade = 30;
double salario = 5000.50;
bool ativo = true;
char inicial = 'A';

// Tipos por referência
string nome = "João Silva";
object obj = new object();

// Nullable types
int? idadeOpcional = null;

// var (inferência de tipo)
var lista = new List<string>();
```

### 2. Estruturas de Controle
```csharp
// if-else
if (idade >= 18)
{
    Console.WriteLine("Maior de idade");
}
else
{
    Console.WriteLine("Menor de idade");
}

// switch
switch (diaSemana)
{
    case 1:
        Console.WriteLine("Segunda");
        break;
    case 2:
        Console.WriteLine("Terça");
        break;
    default:
        Console.WriteLine("Outro dia");
        break;
}

// Pattern matching (C# 8+)
string resultado = idade switch
{
    < 18 => "Menor",
    >= 18 and < 60 => "Adulto",
    >= 60 => "Idoso",
    _ => "Indefinido"
};
```

### 3. Loops
```csharp
// for
for (int i = 0; i < 10; i++)
{
    Console.WriteLine(i);
}

// foreach
foreach (var item in lista)
{
    Console.WriteLine(item);
}

// while
while (condicao)
{
    // código
}

// do-while
do
{
    // código
} while (condicao);
```

### 4. Coleções
```csharp
// Array
int[] numeros = new int[5];
string[] nomes = { "João", "Maria", "Pedro" };

// List<T>
List<string> lista = new List<string>();
lista.Add("item");
lista.Remove("item");
lista.Contains("item");

// Dictionary<TKey, TValue>
Dictionary<int, string> dicionario = new Dictionary<int, string>();
dicionario.Add(1, "Um");
dicionario[2] = "Dois";

// HashSet<T>
HashSet<int> conjunto = new HashSet<int> { 1, 2, 3 };
```

### 5. LINQ (Language Integrated Query)
```csharp
var numeros = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

// Where (filtro)
var pares = numeros.Where(n => n % 2 == 0);

// Select (projeção)
var dobrados = numeros.Select(n => n * 2);

// OrderBy
var ordenados = numeros.OrderBy(n => n);
var descendentes = numeros.OrderByDescending(n => n);

// First, FirstOrDefault
var primeiro = numeros.First();
var primeiroOuPadrao = numeros.FirstOrDefault(n => n > 100); // retorna 0

// Any, All
bool temPares = numeros.Any(n => n % 2 == 0);
bool todosMaioresQueZero = numeros.All(n => n > 0);

// Sum, Average, Count, Max, Min
int soma = numeros.Sum();
double media = numeros.Average();
int quantidade = numeros.Count();
int maximo = numeros.Max();
int minimo = numeros.Min();

// GroupBy
var produtos = new List<Produto>();
var porCategoria = produtos.GroupBy(p => p.Categoria);

// Join
var resultado = clientes
    .Join(pedidos,
          c => c.Id,
          p => p.ClienteId,
          (c, p) => new { c.Nome, p.Total });
```

### 6. Delegates e Events
```csharp
// Delegate
public delegate void MeuDelegate(string mensagem);

MeuDelegate del = MetodoExemplo;
del("Olá!");

// Func<T> (retorna valor)
Func<int, int, int> somar = (a, b) => a + b;
int resultado = somar(5, 3);

// Action<T> (não retorna valor)
Action<string> escrever = mensagem => Console.WriteLine(mensagem);
escrever("Teste");

// Predicate<T> (retorna bool)
Predicate<int> ehPar = numero => numero % 2 == 0;

// Events
public event EventHandler<EventArgs> MeuEvento;
protected virtual void OnMeuEvento()
{
    MeuEvento?.Invoke(this, EventArgs.Empty);
}
```

### 7. Async/Await
```csharp
// Método assíncrono
public async Task<string> BuscarDadosAsync()
{
    await Task.Delay(1000); // Simula operação assíncrona
    return "Dados carregados";
}

// Chamando método assíncrono
public async Task ExecutarAsync()
{
    string resultado = await BuscarDadosAsync();
    Console.WriteLine(resultado);
}

// Múltiplas tarefas em paralelo
public async Task ExecutarVariasAsync()
{
    var tarefa1 = BuscarDados1Async();
    var tarefa2 = BuscarDados2Async();
    var tarefa3 = BuscarDados3Async();
    
    await Task.WhenAll(tarefa1, tarefa2, tarefa3);
}
```

## 🏋️ Exercícios Práticos

Veja os arquivos:
- `Exercises.cs` - Exercícios para praticar
- `Solutions.cs` - Soluções comentadas
- `Program.cs` - Exemplos executáveis

## 📝 Perguntas Comuns em Entrevistas

1. **Qual a diferença entre tipos por valor e por referência?**
   - Valor: Armazenados na stack, copiados por valor (int, double, struct)
   - Referência: Armazenados na heap, copiados por referência (class, string, array)

2. **O que é boxing e unboxing?**
   - Boxing: Conversão de tipo valor para object
   - Unboxing: Conversão de object para tipo valor

3. **Diferença entre string e StringBuilder?**
   - string: Imutável, cada modificação cria novo objeto
   - StringBuilder: Mutável, mais eficiente para múltiplas concatenações

4. **O que é LINQ?**
   - Language Integrated Query - consultas sobre coleções de dados

5. **Diferença entre IEnumerable e IQueryable?**
   - IEnumerable: Execução em memória (LINQ to Objects)
   - IQueryable: Execução no servidor de dados (LINQ to SQL/EF)

## 🔗 Próximos Passos

Continue para: **02-POO-SOLID/** para aprender Programação Orientada a Objetos
