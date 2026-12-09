using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreFundamentals
{
    internal class Class1Prueba
    {

        public static void MensajePrueba()
        {
            Console.WriteLine("Hola desde la clase 1");
        }

        public static string MensajeBienvenida(string nombre)
        {
            return "Bienvenido " + nombre;
        }

        public static int SumarNumeros(int numero1,int numero2)
        {
            return numero1 + numero2;
        }




    }
}
