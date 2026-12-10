using NetCoreFundamentals;
using TextCopy;
using LibreriasNetCore;
/*
Console.WriteLine("Hello, World!");
Class1Prueba.MensajePrueba();
Console.WriteLine("Dame tu nombre");
string nombre = Console.ReadLine();
string respuesta=Class1Prueba.MensajeBienvenida(nombre);
Console.WriteLine(respuesta);

Console.WriteLine("Dame numero 1");
int num1 = int.Parse(Console.ReadLine());
Console.WriteLine("Dame numero 2");
int num2 = int.Parse(Console.ReadLine());
int suma = Class1Prueba.SumarNumeros(num1, num2);
Console.WriteLine("La suma es:" + suma);

int numero = 5;
string mensaje= "Hola miercoles";

//numero = Convert.ToInt32(mensaje);
mensaje = numero.ToString();
float numeroDecimal = 4.5f;
numero = (int)numeroDecimal;

if(numero >= 0)
{
    Console.WriteLine("El numero es positivo");
}else if (numero<=0)
{
    Console.WriteLine("El numero es negativo");
}
else
{
    Console.WriteLine("El numero es cero");
}

for(int i=0; i<10; i++)
{
    Console.WriteLine(i);
}

Console.WriteLine("Dime el dia que naciste");
int diaNacimiento = int.Parse(Console.ReadLine());
Console.WriteLine("Dime el mes que naciste");
int mesNacimiento = int.Parse(Console.ReadLine());
Console.WriteLine("Dime el año que naciste");
int anyoNacimiento = int.Parse(Console.ReadLine());
Class02Prueba.GetDiaSemana(diaNacimiento, mesNacimiento, anyoNacimiento);


Class03ClasesNetCore.ExecClaseDateTime();
Class03ClasesNetCore.ExecClassChar();   
Class03ClasesNetCore.ExecClassString(); 


Console.WriteLine("Dame una cadena de texto");  
string texto = Console.ReadLine();
string resultado = Class04ReverseString.ReverseString(texto);   
Console.WriteLine("Cadena invertida: " + resultado);


Console.WriteLine("Dame una cadena de texto");
string texto = ClipboardService.GetText();
string resultado = Class04ReverseString.ReverseStringBuilder(texto);
Console.WriteLine("Cadena invertida: " + resultado);

Class05Colecciones.GenerarColeccionNumeros();
*/

Persona persona = new Persona();
persona.Nombre = "Juan";
persona.Apellidos = "Perez";
persona.Edad = 30;
persona.Pais = Paises.Alemania;
persona.Genero = (TipoGenero)88;

Console.WriteLine("Nombre: " + persona.Nombre);
Console.WriteLine("Apellidos: " + persona.Apellidos);
Console.WriteLine("Edad: " + persona.Edad);
Console.WriteLine("Pais: " + persona.Pais);
Console.WriteLine("Genero: " + persona.Genero);

Console.WriteLine("Nombre completo: " + persona.GetNombreCompleto());
Console.WriteLine("Nombre completo (orden inverso): " + persona.GetNombeCompleto(true));
Console.WriteLine("Nombre completo (en mayusculas): " + persona.GetNombreCompleto(1));      

Console.WriteLine("Fin de programa");