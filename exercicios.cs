using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Exercícios de lógica em C#");

        // Soma de dois números
        int a = 5;
        int b = 3;
        Console.WriteLine("Soma: " + (a + b));

        // Verificar se número é par
        int numero = 10;

        if(numero % 2 == 0)
        {
            Console.WriteLine("Número par");
        }
        else
        {
            Console.WriteLine("Número ímpar");
        }

        // Contador
        for(int i = 1; i <= 5; i++)
        {
            Console.WriteLine("Contador: " + i);
        }
    }
}
