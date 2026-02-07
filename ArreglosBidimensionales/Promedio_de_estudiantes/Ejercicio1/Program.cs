using System;

class Program
{
    static void Main()
    {
        double[,] notas = new double[4, 3];

        // Ingreso de notas
        for (int i = 0; i < 4; i++)
        {
            Console.WriteLine($"Estudiante {i + 1}:");
            for (int j = 0; j < 3; j++)
            {
                Console.Write($"  Nota de la asignatura {j + 1}: ");
                notas[i, j] = double.Parse(Console.ReadLine());
            }
        }

        Console.WriteLine("\n--- Promedio de cada estudiante ---");
        for (int i = 0; i < 4; i++)
        {
            double suma = 0;
            for (int j = 0; j < 3; j++)
            {
                suma += notas[i, j];
            }
            double promedio = suma / 3;
            Console.WriteLine($"Estudiante {i + 1}: {promedio:F2}");
        }

        Console.WriteLine("\n--- Promedio de cada asignatura ---");
        for (int j = 0; j < 3; j++)
        {
            double suma = 0;
            for (int i = 0; i < 4; i++)
            {
                suma += notas[i, j];
            }
            double promedio = suma / 4;
            Console.WriteLine($"Asignatura {j + 1}: {promedio:F2}");
        }

        Console.ReadKey();
        //Yohansel Mieses 2024-1830
    }
}