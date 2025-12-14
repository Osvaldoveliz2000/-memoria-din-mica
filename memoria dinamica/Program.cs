using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numeros = new List<int>();

        Console.WriteLine("Ingrese números.Enter para terminar.");

        while (true)
        {
            Console.Write("Número: ");
            string entrada = Console.ReadLine();

            if (string.IsNullOrEmpty(entrada))
                break;

            numeros.Add(int.Parse(entrada));
        }

        Console.WriteLine("\nNúmeros ingresados:");

        foreach (int n in numeros)
        {
            Console.WriteLine(n);
        }

        Console.WriteLine($"\nCantidad de elementos: {numeros.Count}");
        Console.ReadKey();
    }
}
