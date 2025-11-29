using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el valor inicial (m): ");
        int m = Convert.ToInt32(Console.ReadLine());

        Console.Write("Ingrese el valor final (n): ");
        int n = Convert.ToInt32(Console.ReadLine());

        if (m <= n)
        {
            Console.WriteLine("La lista de números es:");
            for (int i = m; i <= n; i++)
            {
                Console.Write(i + " ");
            }
        }
        else
        {
            Console.WriteLine("El valor inicial debe ser menor o igual al valor final.");
        }
    }
}
