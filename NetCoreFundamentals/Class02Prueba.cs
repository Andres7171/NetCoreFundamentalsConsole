using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreFundamentals
{
    internal class Class02Prueba
    {

        public static void GetDiaSemana(int dia,int mes ,int anyo)
        {
            string[] dias = { "Sabado", "Domingo", "Lunes", "Martes", "Miercoles", "Jueves", "Viernes" };
            int mesN = ((mes + 1) * 3) / 5;
            int anyoN = anyo / 4;
            int anyoN2 = anyo / 100;
            int anyoN3 = anyo / 400;
            int suma=dia+(mes * 2) + anyo + mesN + anyoN - anyoN2 + anyoN3 + 2;
            int division = suma / 7;
            int resta= suma - (division * 7);
            Console.WriteLine(dias[resta]);
        }

    }
}
