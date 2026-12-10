using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace NetCoreFundamentals
{
    internal class Class04ReverseString
    {

        public static string ReverseString(string cadena)
        {
            Stopwatch krono = new Stopwatch();  
            krono.Start();
            int longitud = cadena.Length;
            for (int i = 0; i < longitud; i++)
            {
                //recuperamos ultimo caracter de la cadena
                char letra = cadena[longitud - 1];
                //eliminamos el ultimo caracter de la cadena
                cadena = cadena.Remove(longitud-1, 1);
                //insertamos el caracter al inicio de la cadena
                cadena = cadena.Insert(i, letra.ToString());
            }
            krono.Stop();
            Console.WriteLine("Tiempo de ejecución: " + krono.ElapsedMilliseconds + " ms");

            return cadena;
        }

        public static string ReverseStringBuilder(string cadena)
        {
            Stopwatch krono = new Stopwatch();
            StringBuilder sb = new StringBuilder(cadena);
            krono.Start();
            int longitud = cadena.Length;
            for (int i = 0; i < longitud; i++)
            {
                //recuperamos ultimo caracter de la cadena
                char letra = sb[longitud - 1];
                //eliminamos el ultimo caracter de la cadena
                sb = sb.Remove(longitud - 1, 1);
                //insertamos el caracter al inicio de la cadena
                sb = sb.Insert(i, letra.ToString());
            }
            krono.Stop();
            Console.WriteLine("Tiempo de ejecución: " + krono.ElapsedMilliseconds + " ms");

            return sb.ToString();
        }

    }
}
