/* PSEUDOCODE (step-by-step plan)
1. Create a small example program that shows different ways to provide a Func<int,bool> "condicao".
2. Prepare a sample list of integers.
3. Instantiate the existing Exercises class and call SomarComCondicao with:
   - a simple lambda (n => n > 5)
   - a lambda for even numbers (n => n % 2 == 0)
   - a named method (IsPrime)
   - a Func<int,bool> variable (threshold-based)
4. Print each result with an explanatory message so it's clear what each condition does.
5. Implement a helper IsPrime method for the prime-number condition.
*/

using System;
using System.Collections.Generic;

namespace CSharpFundamentals.Exercises
{
    public static class Examples
    {
        // Example entry point for demonstration in Visual Studio
        public static void Main()
        {
            var numeros = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            var exercises = new Exercises();

            // Example 1: lambda expression - numbers greater than 5
            int somaMaiorQue5 = exercises.SomarComCondicao(numeros, n => n > 5);
            Console.WriteLine($"Soma (n > 5): {somaMaiorQue5}"); // Expected 40

            // Example 2: lambda expression - even numbers
            int somaPares = exercises.SomarComCondicao(numeros, n => n % 2 == 0);
            Console.WriteLine($"Soma (pares): {somaPares}"); // Expected 30

            // Example 3: named method passed as Func<int,bool> - prime numbers
            int somaPrimos = exercises.SomarComCondicao(numeros, IsPrime);
            Console.WriteLine($"Soma (primos): {somaPrimos}"); // Expected 2+3+5+7 = 17

            // Example 4: Func variable (closure captures threshold)
            int threshold = 4;
            Func<int, bool> maiorQueThreshold = x => x > threshold;
            int somaMaiorQueThreshold = exercises.SomarComCondicao(numeros, maiorQueThreshold);
            Console.WriteLine($"Soma (n > {threshold}): {somaMaiorQueThreshold}"); // Expected 5+6+7+8+9+10 = 45

            // Example 5: combining conditions (even AND > 3)
            int somaParesMaiorQue3 = exercises.SomarComCondicao(numeros, n => n % 2 == 0 && n > 3);
            Console.WriteLine($"Soma (pares e > 3): {somaParesMaiorQue3}"); // Expected 4+6+8+10 = 28
        }

        // Helper named method used as a Func<int,bool>
        private static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;
            int limit = (int)Math.Sqrt(n);
            for (int i = 3; i <= limit; i += 2)
            {
                if (n % i == 0) return false;
            }
            return true;
        }
    }
}