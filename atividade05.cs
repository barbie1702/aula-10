using System;

//organiza o programa

class Programa

{

    //Começa a executar o programa

    static void Main()

    {

        //Declara as variaveis

        double conta, total, pessoa;

        int pessoas;

        //Pede o valor da conta

        Console.Write("Valor da conta: ");

        conta = double.Parse(Console.ReadLine());

        //Pede o numero de pessoas

        Console.Write("Numero de pessoas: ");

        pessoas = int.Parse(Console.ReadLine());

        //Calcula o total com 10% de servico

        total = conta + conta * 10 / 100;

        //Calcula quanto cada pessoa paga

        pessoa = total / pessoas;

        //Mostra os resultados

        Console.WriteLine($"Total com 10%: {total:F2}");

        Console.WriteLine($"Cada pessoa paga: {pessoa:F2}");
    }
}