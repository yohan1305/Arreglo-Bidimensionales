using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese numero de filas: ");
        int filas = int.Parse(Console.ReadLine());

        Console.Write("Ingrese numero de columnas: ");
        int columnas = int.Parse(Console.ReadLine());

        int[,] matriz = new int[filas, columnas];

        // Ingreso de valores
        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                Console.Write($"Valor en posición [{i},{j}]: ");
                matriz[i, j] = int.Parse(Console.ReadLine());
            }
        }

        Console.WriteLine("\n--- Matriz completa ---");
        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                Console.Write(matriz[i, j] + "\t");
            }
            Console.WriteLine();
        }

        // Buscar maximo y mínimo
        int max = matriz[0, 0], min = matriz[0, 0];
        int filaMax = 0, colMax = 0, filaMin = 0, colMin = 0;

        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                if (matriz[i, j] > max)
                {
                    max = matriz[i, j];
                    filaMax = i;
                    colMax = j;
                }
                if (matriz[i, j] < min)
                {
                    min = matriz[i, j];
                    filaMin = i;
                    colMin = j;
                }
            }
        }

        Console.WriteLine($"\nValor maximo: {max} en posición [{filaMax},{colMax}]");
        Console.WriteLine($"Valor minimo: {min} en posición [{filaMin},{colMin}]");

        Console.ReadKey();
    }
}