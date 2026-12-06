
using System;
using System.Collections.Generic;

class Program
{
    // BUSQUEDA SECUENCIAL
    static int Secuencial(int[] datos, int clave, out int comparaciones)
    {
        comparaciones = 0;

        for (int i = 0; i < datos.Length; i++)
        {
            comparaciones++;

            if (datos[i] == clave)
                return i;
        }

        return -1;
    }

    // BUSQUEDA BINARIA
    static int Binaria(int[] datos, int clave, out int comparaciones)
    {
        int inicio = 0;
        int fin = datos.Length - 1;
        comparaciones = 0;

        while (inicio <= fin)
        {
            int medio = (inicio + fin) / 2;
            comparaciones++;

            if (datos[medio] == clave)
                return medio;

            if (clave < datos[medio])
                fin = medio - 1;
            else
                inicio = medio + 1;
        }

        return -1;
    }

    // FUNCION HASH
    static int FuncionHash(int clave, int tamaño)
    {
        return clave % tamaño;
    }

    // BUSQUEDA HASH CON MANEJO DE COLISIONES
    static int BuscarHash(List<int>[] tabla, int clave, out int comparaciones)
    {
        int posicion = FuncionHash(clave, tabla.Length);
        comparaciones = 0;

        // Recorre la lista de la posicion correspondiente
        foreach (int valor in tabla[posicion])
        {
            comparaciones++;

            if (valor == clave)
                return posicion;
        }

        return -1;
    }

    static void Main()
    {
        Random random = new Random();

        // Generar 12 claves unicas aleatorias
        HashSet<int> conjunto = new HashSet<int>();

        while (conjunto.Count < 12)
        {
            conjunto.Add(random.Next(100, 1000));
        }

        int[] datos = new int[conjunto.Count];
        conjunto.CopyTo(datos);

        // Copia ordenada para la busqueda binaria
        int[] ordenados = (int[])datos.Clone();
        Array.Sort(ordenados);

        // Crear tabla hash de 5 posiciones
        List<int>[] tabla = new List<int>[5];

        for (int i = 0; i < tabla.Length; i++)
            tabla[i] = new List<int>();

        // Construir la tabla hash
        foreach (int clave in datos)
        {
            int posicion = FuncionHash(clave, tabla.Length);
            tabla[posicion].Add(clave);
        }

        Console.WriteLine("=== REGISTROS DE ALUMBRADO ===");
        Console.WriteLine("Claves generadas:");

        foreach (int clave in datos)
            Console.Write(clave + " ");

        Console.WriteLine("\n\nTabla hash:");

        for (int i = 0; i < tabla.Length; i++)
        {
            Console.Write(i + ": ");

            foreach (int valor in tabla[i])
                Console.Write(valor + " ");

            Console.WriteLine();
        }

        // Probar una clave presente y otra ausente
        int[] consultas = { datos[0], -1 };

        foreach (int clave in consultas)
        {
            Console.WriteLine("\nBuscando folio: " + clave);

            int resultado;
            int comparaciones;

            // Busqueda secuencial
            resultado = Secuencial(datos, clave, out comparaciones);
            Console.WriteLine("Secuencial: " +
                (resultado != -1 ? "Encontrado" : "No encontrado") +
                " | Comparaciones: " + comparaciones);

            // Busqueda binaria
            resultado = Binaria(ordenados, clave, out comparaciones);
            Console.WriteLine("Binaria: " +
                (resultado != -1 ? "Encontrado" : "No encontrado") +
                " | Comparaciones: " + comparaciones);

            // Busqueda hash
            resultado = BuscarHash(tabla, clave, out comparaciones);
            Console.WriteLine("Hash: " +
                (resultado != -1 ? "Encontrado" : "No encontrado") +
                " | Comparaciones: " + comparaciones);
        }

        Console.WriteLine("\nProceso terminado.");
    }
}

