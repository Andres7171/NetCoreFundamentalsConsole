using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreFundamentals
{
    internal class Class05Colecciones
    {
        public static void GenerarColeccionNumeros()
        {
            List<int> numeros = new List<int>();
            //Generamos 10 numeros aleatorios entre 1 y 100
            Random random = new Random();
            for (int i = 0; i < 10; i++)
            {
                int numero = random.Next(1, 101);
                numeros.Add(numero);
            }
            //Visualizamos los numeros generados
            Console.WriteLine("Numeros generados:");
            foreach (int numero in numeros)
            {
                Console.WriteLine(numero);
            }
            //Visualizar suma de los numeros
            int suma = 0;
            foreach (int numero in numeros)
            {
                suma += numero;
            }
            Console.WriteLine("Suma de los numeros: " + suma);

            //Visualizr maximo y minimo
            int maximo = numeros[0];
            int minimo = numeros[0];
            foreach (int numero in numeros)
            {
                if (numero > maximo)
                {
                    maximo = numero;
                }
                if (numero < minimo)
                {
                    minimo = numero;
                }
            }
            Console.WriteLine("Maximo: " + maximo);
            Console.WriteLine("Minimo: " + minimo);
        }

    }
}
