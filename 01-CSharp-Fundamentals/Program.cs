using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CSharpFundamentals
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Exemplos de C# Fundamentals ===\n");

            // 1. Trabalhando com Coleções e LINQ
            ExemploLinq();

            // 2. Delegates e Lambdas
            ExemploDelegates();

            // 3. Async/Await
            await ExemploAsync();

            // 4. Pattern Matching
            ExemploPatternMatching();

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }

        static void ExemploLinq()
        {
            Console.WriteLine("--- Exemplo LINQ ---");

            var produtos = new List<Produto>
            {
                new Produto { Id = 1, Nome = "Notebook", Preco = 3500, Categoria = "Eletrônicos" },
                new Produto { Id = 2, Nome = "Mouse", Preco = 50, Categoria = "Eletrônicos" },
                new Produto { Id = 3, Nome = "Teclado", Preco = 150, Categoria = "Eletrônicos" },
                new Produto { Id = 4, Nome = "Cadeira", Preco = 800, Categoria = "Móveis" },
                new Produto { Id = 5, Nome = "Mesa", Preco = 1200, Categoria = "Móveis" }
            };

            // Filtrar produtos caros
            var produtosCaros = produtos
                .Where(p => p.Preco > 500)
                .OrderByDescending(p => p.Preco)
                .Select(p => new { p.Nome, p.Preco });

            Console.WriteLine("Produtos acima de R$ 500:");
            foreach (var p in produtosCaros)
            {
                Console.WriteLine($"  {p.Nome}: R$ {p.Preco}");
            }

            // Agrupar por categoria
            var porCategoria = produtos
                .GroupBy(p => p.Categoria)
                .Select(g => new
                {
                    Categoria = g.Key,
                    Quantidade = g.Count(),
                    Total = g.Sum(p => p.Preco)
                });

            Console.WriteLine("\nAgrupamento por categoria:");
            foreach (var grupo in porCategoria)
            {
                Console.WriteLine($"  {grupo.Categoria}: {grupo.Quantidade} produtos, Total: R$ {grupo.Total}");
            }

            Console.WriteLine();
        }

        static void ExemploDelegates()
        {
            Console.WriteLine("--- Exemplo Delegates ---");

            // Func<T>
            Func<int, int, int> somar = (a, b) => a + b;
            Console.WriteLine($"5 + 3 = {somar(5, 3)}");

            // Action<T>
            Action<string> imprimir = mensagem => Console.WriteLine($"Mensagem: {mensagem}");
            imprimir("Olá, C#!");

            // Predicate<T>
            Predicate<int> ehPar = numero => numero % 2 == 0;
            Console.WriteLine($"4 é par? {ehPar(4)}");
            Console.WriteLine($"7 é par? {ehPar(7)}");

            // List com predicado
            var numeros = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            var pares = numeros.FindAll(ehPar);
            Console.WriteLine($"Números pares: {string.Join(", ", pares)}");

            Console.WriteLine();
        }

        static async Task ExemploAsync()
        {
            Console.WriteLine("--- Exemplo Async/Await ---");

            Console.WriteLine("Iniciando operações assíncronas...");

            // Executar tarefas em paralelo
            var tarefa1 = SimularOperacaoAsync("Tarefa 1", 1000);
            var tarefa2 = SimularOperacaoAsync("Tarefa 2", 1500);
            var tarefa3 = SimularOperacaoAsync("Tarefa 3", 500);

            var resultados = await Task.WhenAll(tarefa1, tarefa2, tarefa3);

            Console.WriteLine("Resultados:");
            foreach (var resultado in resultados)
            {
                Console.WriteLine($"  {resultado}");
            }

            Console.WriteLine();
        }

        static async Task<string> SimularOperacaoAsync(string nome, int delay)
        {
            await Task.Delay(delay);
            return $"{nome} concluída após {delay}ms";
        }

        static void ExemploPatternMatching()
        {
            Console.WriteLine("--- Exemplo Pattern Matching ---");

            TestarObjeto(42);
            TestarObjeto("Texto");
            TestarObjeto(new List<int> { 1, 2, 3 });
            TestarObjeto(null);

            // Switch expression (C# 8+)
            Console.WriteLine("\nClassificação de idades:");
            ClassificarIdade(10);
            ClassificarIdade(25);
            ClassificarIdade(65);

            Console.WriteLine();
        }

        static void TestarObjeto(object obj)
        {
            string resultado = obj switch
            {
                int i => $"Inteiro: {i}",
                string s when s.Length > 5 => $"String longa: {s}",
                string s => $"String curta: {s}",
                List<int> lista => $"Lista com {lista.Count} elementos",
                null => "Objeto nulo",
                _ => "Tipo desconhecido"
            };

            Console.WriteLine(resultado);
        }

        static void ClassificarIdade(int idade)
        {
            string classificacao = idade switch
            {
                < 13 => "Criança",
                >= 13 and < 18 => "Adolescente",
                >= 18 and < 60 => "Adulto",
                >= 60 => "Idoso",
                _ => "Idade inválida"
            };

            Console.WriteLine($"Idade {idade}: {classificacao}");
        }
    }

    class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public string Categoria { get; set; }
    }
}
