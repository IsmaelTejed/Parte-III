using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("========== PARTE III - BÚSQUEDA EXTERNA ==========\n");

        
        // Ejercicio 1

        long[] cedulas = new long[1000];

        // Generar 1000 cédulas simuladas
        for (int i = 0; i < cedulas.Length; i++)
        {
            cedulas[i] = 100000000 + i;
        }

        Console.Write("Ingrese la cédula a buscar: ");
        long cedulaBuscada = long.Parse(Console.ReadLine());

        bool encontrada = false;

        for (int i = 0; i < cedulas.Length; i++)
        {
            if (cedulas[i] == cedulaBuscada)
            {
                Console.WriteLine("Cliente encontrado.");
                Console.WriteLine("Registro: " + i);
                encontrada = true;
                break;
            }
        }

        if (!encontrada)
            Console.WriteLine("Cliente no encontrado.");
    }
}