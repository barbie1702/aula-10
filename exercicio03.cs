using System;

class Program
{
    static void Main()
    {
        // 1. Entrada de dados
        Console.Write("Meta: ");
        double meta = Convert.ToDouble(Console.ReadLine());

        Console.Write("Depósito mensal: ");
        double deposito = Convert.ToDouble(Console.ReadLine());

        // 2. Variáveis iniciais
        double saldo = 0;
        int meses = 0;

        // 3. Repetição com WHILE
        while (saldo < meta)
        {
            saldo = saldo + deposito;
            meses++;

            Console.WriteLine($"Mês {meses}: {saldo:F0}");
        }

        // 4. Resultado final
        Console.WriteLine($"Meta em {meses} meses, com {saldo:F0}");
    }
}