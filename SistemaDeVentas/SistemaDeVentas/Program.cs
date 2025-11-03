
using System;

class Program
{
    static void Main()
    {
        // Declaración de la matriz 3x4 (3 vendedores x 4 semanas)
        double[,] ventas = new double[3, 4];

        Console.WriteLine("=== SISTEMA DE REGISTRO DE VENTAS ===\n");

        // Solicitar las ventas por teclado
        for (int vendedor = 0; vendedor < 3; vendedor++)
        {
            Console.WriteLine($"\n--- VENDEDOR {vendedor + 1} ---");
            for (int semana = 0; semana < 4; semana++)
            {
                Console.Write($"Ingrese ventas de la semana {semana + 1}: $");

                // Validación de entrada
                while (!double.TryParse(Console.ReadLine(), out ventas[vendedor, semana]) ||
                       ventas[vendedor, semana] < 0)
                {
                    Console.Write("Error. Ingrese un valor válido (mayor o igual a 0): $");
                }
            }
        }

        // Mostrar la matriz completa
        Console.WriteLine("\n\n=== MATRIZ DE VENTAS COMPLETA ===");
        Console.WriteLine("\n{0,-15} {1,12} {2,12} {3,12} {4,12}",
            "Vendedor", "Semana 1", "Semana 2", "Semana 3", "Semana 4");
        Console.WriteLine(new string('-', 63));

        for (int vendedor = 0; vendedor < 3; vendedor++)
        {
            Console.Write($"Vendedor {vendedor + 1}    ");
            for (int semana = 0; semana < 4; semana++)
            {
                Console.Write($"{ventas[vendedor, semana],12:F2}");
            }
            Console.WriteLine();
        }

        // Calcular y mostrar ventas totales
        Console.WriteLine("\n\n=== RESUMEN DE VENTAS ===\n");

        double ventaTotalGeneral = 0;

        for (int vendedor = 0; vendedor < 3; vendedor++)
        {
            double ventaTotalVendedor = 0;

            for (int semana = 0; semana < 4; semana++)
            {
                ventaTotalVendedor += ventas[vendedor, semana];
            }

            ventaTotalGeneral += ventaTotalVendedor;
            Console.WriteLine($"Ventas del Vendedor {vendedor + 1}: {ventaTotalVendedor:F2}");
        }

        Console.WriteLine($"\nVenta total general: {ventaTotalGeneral:F2}");

        // Información adicional
        Console.WriteLine("\n\n=== ANÁLISIS ADICIONAL ===");

        // Mejor vendedor
        double mejorVenta = 0;
        int mejorVendedor = 0;

        for (int vendedor = 0; vendedor < 3; vendedor++)
        {
            double totalVendedor = 0;
            for (int semana = 0; semana < 4; semana++)
            {
                totalVendedor += ventas[vendedor, semana];
            }

            if (totalVendedor > mejorVenta)
            {
                mejorVenta = totalVendedor;
                mejorVendedor = vendedor + 1;
            }
        }

        Console.WriteLine($"Mejor vendedor: Vendedor {mejorVendedor} con ${mejorVenta:F2}");

        // Promedio por semana
        Console.WriteLine("\nPromedio de ventas por semana:");
        for (int semana = 0; semana < 4; semana++)
        {
            double totalSemana = 0;
            for (int vendedor = 0; vendedor < 3; vendedor++)
            {
                totalSemana += ventas[vendedor, semana];
            }
            double promedioSemana = totalSemana / 3;
            Console.WriteLine($"  Semana {semana + 1}: ${promedioSemana:F2}");
        }

        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}