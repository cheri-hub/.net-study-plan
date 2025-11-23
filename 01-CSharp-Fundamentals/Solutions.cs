using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CSharpFundamentals.Solutions
{
    /// <summary>
    /// Soluções dos exercícios com explicações detalhadas
    /// </summary>
    public class Solutions
    {
        // SOLUÇÃO 1: LINQ Básico
        public List<int> FiltrarNumerosImparesMaioresQue5(List<int> numeros)
        {
            // Where combina duas condições: ímpar E maior que 5
            return numeros.Where(n => n % 2 != 0 && n > 5).ToList();
            
            // Alternativa com sintaxe de query:
            // return (from n in numeros
            //         where n % 2 != 0 && n > 5
            //         select n).ToList();
        }

        // SOLUÇÃO 2: LINQ Projeção
        public List<string> ObterNomesEmMaiusculas(List<Pessoa> pessoas)
        {
            // Select projeta cada pessoa para seu nome em maiúsculas
            return pessoas.Select(p => p.Nome.ToUpper()).ToList();
        }

        // SOLUÇÃO 3: LINQ Agregação
        public double CalcularMediaIdade(List<Pessoa> pessoas)
        {
            // Average calcula a média diretamente
            return pessoas.Average(p => p.Idade);
            
            // Alternativa manual:
            // return pessoas.Sum(p => p.Idade) / (double)pessoas.Count;
        }

        // SOLUÇÃO 4: LINQ Agrupamento
        public Dictionary<string, List<Pessoa>> AgruparPorCidade(List<Pessoa> pessoas)
        {
            // GroupBy agrupa e ToDictionary converte para dicionário
            return pessoas
                .GroupBy(p => p.Cidade)
                .ToDictionary(g => g.Key, g => g.ToList());
            
            // Alternativa mais explícita:
            // var grupos = pessoas.GroupBy(p => p.Cidade);
            // var dicionario = new Dictionary<string, List<Pessoa>>();
            // foreach (var grupo in grupos)
            // {
            //     dicionario[grupo.Key] = grupo.ToList();
            // }
            // return dicionario;
        }

        // SOLUÇÃO 5: String Manipulation
        public bool EhPalindromo(string texto)
        {
            // Remove espaços e converte para minúsculas
            string limpo = texto.Replace(" ", "").ToLower();
            
            // Compara com a versão invertida
            string invertido = new string(limpo.Reverse().ToArray());
            
            return limpo == invertido;
            
            // Alternativa mais eficiente (sem criar string invertida):
            // for (int i = 0; i < limpo.Length / 2; i++)
            // {
            //     if (limpo[i] != limpo[limpo.Length - 1 - i])
            //         return false;
            // }
            // return true;
        }

        // SOLUÇÃO 6: Collections
        public List<int> RemoverDuplicatas(List<int> numeros)
        {
            // Opção 1: Distinct (mais simples)
            return numeros.Distinct().ToList();
            
            // Opção 2: HashSet mantendo ordem
            // var vistos = new HashSet<int>();
            // var resultado = new List<int>();
            // foreach (var num in numeros)
            // {
            //     if (vistos.Add(num)) // Add retorna false se já existe
            //         resultado.Add(num);
            // }
            // return resultado;
        }

        // SOLUÇÃO 7: Pattern Matching
        public string ClassificarObjeto(object obj)
        {
            // Switch expression com pattern matching (C# 8+)
            return obj switch
            {
                int i => "Número inteiro",
                string s => $"Texto com {s.Length} caracteres",
                List<int> lista => $"Lista com {lista.Count} elementos",
                ICollection<object> colecao => $"Coleção com {colecao.Count} elementos",
                null => "Objeto nulo",
                _ => "Tipo desconhecido"
            };
        }

        // SOLUÇÃO 8: Delegates
        public int SomarComCondicao(List<int> numeros, Func<int, bool> condicao)
        {
            // Filtra com Where e soma com Sum
            return numeros.Where(condicao).Sum();
            
            // Alternativa manual:
            // int soma = 0;
            // foreach (var num in numeros)
            // {
            //     if (condicao(num))
            //         soma += num;
            // }
            // return soma;
        }

        // SOLUÇÃO 9: LINQ Complexo
        public Dictionary<string, decimal> TotalVendasPorCliente(List<Pedido> pedidos)
        {
            return pedidos
                .GroupBy(p => p.NomeCliente)
                .ToDictionary(
                    g => g.Key,                    // Chave: nome do cliente
                    g => g.Sum(p => p.Total)       // Valor: soma dos totais
                );
            
            // Com sintaxe de query:
            // return (from p in pedidos
            //         group p by p.NomeCliente into g
            //         select new { Cliente = g.Key, Total = g.Sum(p => p.Total) })
            //         .ToDictionary(x => x.Cliente, x => x.Total);
        }

        // SOLUÇÃO 10: Async/Await
        public async Task<List<string>> BuscarDadosParaleloAsync(List<string> urls)
        {
            // Cria uma tarefa para cada URL
            var tarefas = urls.Select(url => BuscarDadoAsync(url));
            
            // Aguarda todas as tarefas em paralelo
            var resultados = await Task.WhenAll(tarefas);
            
            return resultados.ToList();
        }

        private async Task<string> BuscarDadoAsync(string url)
        {
            // Simula operação de rede
            await Task.Delay(100);
            return $"Dados de {url}";
        }

        // MÉTODO DE TESTE: Execute para validar as soluções
        public void ExecutarTestes()
        {
            Console.WriteLine("=== Testando Soluções ===\n");

            // Teste 1
            var numeros = new List<int> { 1, 3, 5, 6, 7, 8, 9, 10 };
            var impares = FiltrarNumerosImparesMaioresQue5(numeros);
            Console.WriteLine($"Teste 1: {string.Join(", ", impares)}"); // Esperado: 7, 9

            // Teste 2
            var pessoas = new List<Pessoa>
            {
                new Pessoa { Nome = "João", Idade = 25, Cidade = "São Paulo" },
                new Pessoa { Nome = "Maria", Idade = 30, Cidade = "Rio de Janeiro" },
                new Pessoa { Nome = "Pedro", Idade = 35, Cidade = "São Paulo" }
            };
            var nomes = ObterNomesEmMaiusculas(pessoas);
            Console.WriteLine($"Teste 2: {string.Join(", ", nomes)}"); // Esperado: JOÃO, MARIA, PEDRO

            // Teste 3
            var media = CalcularMediaIdade(pessoas);
            Console.WriteLine($"Teste 3: {media}"); // Esperado: 30

            // Teste 4
            var porCidade = AgruparPorCidade(pessoas);
            Console.WriteLine($"Teste 4: {porCidade.Count} cidades"); // Esperado: 2

            // Teste 5
            Console.WriteLine($"Teste 5: {EhPalindromo("Ame a ema")}"); // Esperado: True

            // Teste 6
            var comDuplicatas = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
            var semDuplicatas = RemoverDuplicatas(comDuplicatas);
            Console.WriteLine($"Teste 6: {string.Join(", ", semDuplicatas)}"); // Esperado: 1, 2, 3, 4, 5

            // Teste 7
            Console.WriteLine($"Teste 7: {ClassificarObjeto(42)}"); // Esperado: Número inteiro

            // Teste 8
            var soma = SomarComCondicao(numeros, n => n > 5);
            Console.WriteLine($"Teste 8: {soma}"); // Esperado: soma dos números > 5

            Console.WriteLine("\n✅ Todos os testes executados!");
        }
    }

    public class Pessoa
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public string Cidade { get; set; }
    }

    public class Pedido
    {
        public int Id { get; set; }
        public string NomeCliente { get; set; }
        public decimal Total { get; set; }
        public DateTime Data { get; set; }
    }
}
