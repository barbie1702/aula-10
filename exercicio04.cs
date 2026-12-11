using System;

class Program
{
    static void Main()
    {
        int opcao;

        do
        {
            // 1. Mostrar o menu
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1 - Converter Celsius para Fahrenheit");
            Console.WriteLine("2 - Tabuada");
            Console.WriteLine("3 - Maior de dois números");
            Console.WriteLine("0 - Sair");

            Console.Write("Opção: ");
            opcao = Convert.ToInt32(Console.ReadLine());

            // 2. Escolher a opção
            switch (opcao)
            {
                case 1:
                    Console.Write("Temperatura em Celsius: ");
                    double celsius = Convert.ToDouble(Console.ReadLine());

                    double fahrenheit = celsius * 1.8 + 32;

                    Console.WriteLine($"{celsius:F0} C = {fahrenheit:F0} F");
                    break;

                case 2:
                    Console.Write("Digite um número: ");
                    int numero = Convert.ToInt32(Console.ReadLine());

                    for (int i = 1; i <= 10; i++)
                    {
                        Console.WriteLine($"{numero} x {i} = {numero * i}");
                    }
                    break;

                case 3:
                    Console.Write("Primeiro número: ");
                    double num1 = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Segundo número: ");
                    double num2 = Convert.ToDouble(Console.ReadLine());

                    if (num1 > num2)
                    {
                        Console.WriteLine($"O maior é {num1}");
                    }
                    else if (num2 > num1)
                    {
                        Console.WriteLine($"O maior é {num2}");
                    }
                    else
                    {
                        Console.WriteLine("Os dois são iguais");
                    }
                    break;

                case 0:
                    Console.WriteLine("Até logo!");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 0);
    }

}