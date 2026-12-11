using System;

//organiza o programa

class Programa

{

    //Começa a executar o programa

    static void Main()

    {

        //Declara as variaveis

        int n, soma = 0;

        //Pede o numero

        Console.Write("N: ");

        n = int.Parse(Console.ReadLine());

        //Calcula a soma

        for (int i = 1; i <= n; i++)

        {

            soma = soma + i;

        }

        //Mostra o resultado

        Console.WriteLine($"Soma de 1 ate {n}: {soma}");
    }
}