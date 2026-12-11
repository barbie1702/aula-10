using System;

class Program
{
    static void Main()
    {
        // 1. Entrada de dados
        Console.Write("Peso (kg): ");
        double peso = Convert.ToDouble(Console.ReadLine());

        Console.Write("Altura (m): ");
        double altura = Convert.ToDouble(Console.ReadLine());

        // 2. Processamento
        double imc = peso / (altura * altura);

        string classificacao;

        if (imc < 18.5)
        {
            classificacao = "Abaixo do peso";
        }
        else if (imc < 25)
        {
            classificacao = "Peso normal";
        }
        else if (imc < 30)
        {
            classificacao = "Sobrepeso";
        }
        else
        {
            classificacao = "Obesidade";
        }

        // 3. Saída
        Console.WriteLine($"IMC {imc:F1} - {classificacao}");
    }
}