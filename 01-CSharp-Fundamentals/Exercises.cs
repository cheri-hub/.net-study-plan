using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpFundamentals.Exercises
{
    /// <summary>
    /// Exercícios práticos de C# Fundamentals
    /// Tente resolver sem olhar as soluções primeiro!
    /// </summary>
    public class Exercises
    {
        // EXERCÍCIO 1: LINQ Básico
        // Dada uma lista de números, retorne apenas os números ímpares maiores que 5
        public List<int> FiltrarNumerosImparesMaioresQue5(List<int> numeros)
        {
            // TODO: Implementar usando LINQ
            throw new NotImplementedException();
        }

        // EXERCÍCIO 2: LINQ Projeção
        // Dada uma lista de pessoas, retorne uma lista com apenas os nomes em maiúsculas
        public List<string> ObterNomesEmMaiusculas(List<Pessoa> pessoas)
        {
            // TODO: Implementar usando Select
            throw new NotImplementedException();
        }

        // EXERCÍCIO 3: LINQ Agregação
        // Calcule a média de idade das pessoas
        public double CalcularMediaIdade(List<Pessoa> pessoas)
        {
            // TODO: Implementar usando Average
            throw new NotImplementedException();
        }

        // EXERCÍCIO 4: LINQ Agrupamento
        // Agrupe pessoas por cidade e retorne um dicionário
        public Dictionary<string, List<Pessoa>> AgruparPorCidade(List<Pessoa> pessoas)
        {
            // TODO: Implementar usando GroupBy e ToDictionary
            throw new NotImplementedException();
        }

        // EXERCÍCIO 5: String Manipulation
        // Verifique se uma string é um palíndromo (ignora espaços e maiúsculas)
        public bool EhPalindromo(string texto)
        {
            // TODO: Implementar
            throw new NotImplementedException();
        }

        // EXERCÍCIO 6: Collections
        // Remova duplicatas de uma lista mantendo a ordem original
        public List<int> RemoverDuplicatas(List<int> numeros)
        {
            // TODO: Implementar (dica: use HashSet ou Distinct)
            throw new NotImplementedException();

            // HashSet
            // var vistos = new HashSet<int>();
            // var resultado = new List<int>();
            // foreach (var num in numeros)
            // {
            //     if (vistos.Add(num)) // Add retorna false se já existe
            //         resultado.Add(num);
            // }
            // return resultado;
        }

        // EXERCÍCIO 7: Pattern Matching
        // Classifique um objeto e retorne uma descrição
        public string ClassificarObjeto(object obj)
        {
            // TODO: Use switch expression com pattern matching
            // int -> "Número inteiro"
            // string -> "Texto com X caracteres"
            // List<T> -> "Lista com X elementos"
            // null -> "Objeto nulo"
            // outros -> "Tipo desconhecido"
            throw new NotImplementedException();
        }

        // EXERCÍCIO 8: Delegates
        // Crie um método que recebe uma lista de números e um Func<int, bool>
        // e retorna a soma dos números que satisfazem a condição
        public int SomarComCondicao(List<int> numeros, Func<int, bool> condicao)
        {
            // TODO: Implementar
            throw new NotImplementedException();
        }

        // EXERCÍCIO 9: LINQ Complexo
        // Dada uma lista de pedidos, retorne o total de vendas por cliente
        public Dictionary<string, decimal> TotalVendasPorCliente(List<Pedido> pedidos)
        {
            // TODO: Agrupar por NomeCliente e somar Total
            throw new NotImplementedException();
        }

        // EXERCÍCIO 10: Async/Await
        // Busque dados de múltiplas fontes em paralelo e retorne todos os resultados
        public async System.Threading.Tasks.Task<List<string>> BuscarDadosParaleloAsync(List<string> urls)
        {
            // TODO: Use Task.WhenAll para executar em paralelo
            // Simule a busca com Task.Delay(100)
            throw new NotImplementedException();
        }
    }

    // Classes auxiliares para os exercícios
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
