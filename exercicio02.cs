using System;

class Program
{
    static void Main()
    {
        // 1. Entrada de dados
        Console.Write("Quantas notas? ");
        int N = Convert.ToInt32(Console.ReadLine());

        double total = 0;

        // 2. Processamento: ler e somar as notas
        for (int i = 1; i <= N; i++)
        {
            Console.Write($"Nota {i}: ");
            double nota = Convert.ToDouble(Console.ReadLine());

            total = total + nota;
        }

        // 3. Calcular a média
        double media = total / N;

        // 4. Verificar aprovação
        if (media >= 7)
        {
            Console.WriteLine($"Média {media:F0} - Aprovado");
        }
        else
        {
            Console.WriteLine($"Média {media:F0} - Reprovado");
        }
    }
}