using System;
using System.Collections.Generic;
using System.Text;


namespace NetCoreFundamentals
{
    internal class Class03ClasesNetCore
    {

        public static void ExecClaseDateTime()
        {
            DateTime fecha = DateTime.Now;
            Console.WriteLine("Fecha actual: " + fecha);
            Console.WriteLine("Año: " + fecha.Year);       
            Console.WriteLine("Mes: " + fecha.Month);
            Console.WriteLine("Dia: " + fecha.Day);
            //Metodos clase fecha
            fecha = fecha.AddDays(31);
            Console.WriteLine("Fecha + 31 dias: " + fecha);
            Console.WriteLine("Fecha larga: " + fecha.ToLongDateString());
            Console.WriteLine("Es bisiesto: " + DateTime.IsLeapYear(fecha.Year)) ;
        }

        public static void ExecClassChar()
        {
            char letra = 'a';
            Console.WriteLine("Letra: " + letra);
            Console.WriteLine("Es letra: " + Char.IsLetter(letra));
            Console.WriteLine("Es digito: " + Char.IsDigit(letra));
            Console.WriteLine("Es simbolo: " + Char.IsSymbol(letra));
            Console.WriteLine("Es mayuscula: " + Char.IsUpper(letra));
            Console.WriteLine("Es minuscula: " + Char.IsLower(letra));
            Console.WriteLine("Es puntuacion: " + Char.IsPunctuation(letra)) ;
        }

        public static void ExecClassString()
        {
            string cadena = "Hola Mundo";
            Console.WriteLine("Cadena: " + cadena);
            Console.WriteLine("Longitud: " + cadena.Length);
            Console.WriteLine("Mayusculas: " + cadena.ToUpper());
            Console.WriteLine("Minusculas: " + cadena.ToLower());
            Console.WriteLine("Contiene 'Mundo': " + cadena.Contains("Mundo"));
            Console.WriteLine("Reemplaza 'Mundo' por 'C#': " + cadena.Replace("Mundo", "C#"));
            Console.WriteLine("Subcadena (0,4): " + cadena.Substring(0, 4));

            int posicion = cadena.IndexOf("Mundo");

            string substring = cadena.Substring(5, 5);
            Console.WriteLine("Subcadena (5,5): " + substring);

            //indexof busca un caracter o subcadena y devuelve la posicion de la primera poscion
            int pos = cadena.IndexOf("o");
            Console.WriteLine("La posicion de 'o': " + pos);
            pos = cadena.IndexOf("o",3);
            Console.WriteLine("La posicion de 'o' a partir de la posicion 3: " + pos);
        }

       
    }
}
