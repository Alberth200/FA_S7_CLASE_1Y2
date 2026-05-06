

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FA_S7_CLASE2_P1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ej6();
        }
        static void Ej1()
        {
            Console.WriteLine("Ingrese numero: ");
            int a = int.Parse(Console.ReadLine());
            int factorial = 1;
            int contador = 1;
            do
            {
                factorial = factorial * contador;
                contador++;
            } while (contador <= a);
            Console.WriteLine($"El factorial de {a} es: {factorial}");
            //barra vertical
        }
        static void Ej2()
        {
            int salir;
            do
            {
                Console.Clear();
                Console.WriteLine("1. Opción 1 \n2. Opción 2 \n3. Opción 3 \n0. Salir");
                salir = int.Parse(Console.ReadLine());
                Console.ReadKey();
            } while (salir != 0);
        }
        static void Ej3()
        {
            //Ingresa n numeros enteros y determinar su suma, producto y promedio
            Console.Write("Ingresa numero entero:");
            int a = int.Parse(Console.ReadLine());
            int b;
            int contador = 0;
            int suma = 0;
            int producto = 1;
            do
            {
                Console.Write("Ingresar numero: ");
                b = int.Parse(Console.ReadLine());
                suma = suma + b;
                producto = producto * b;
                contador++;
            } while (contador < a); //tabajar con double
            Console.WriteLine($"La suma es: {suma}");
            Console.WriteLine($"El producto es: {producto}");
            Console.WriteLine($"El promedio es: {suma / contador}");
        }
        static void Ej4()
        {
            //Determina el mayor numero de una lista de n elementos ingresados por teclado
            Console.Write("Ingresa numero mayor:");
            int a = int.Parse(Console.ReadLine());
            int b;
            int contador = 1;
            Console.Write("Ingresa numero: ");
            b=int.Parse(Console.ReadLine());
            int mayor = b;
            do
            {
                Console.Write("Ingresa numero: ");
                b= int.Parse(Console.ReadLine());
                if(mayor<b)
                {
                    mayor = b;
                }
                contador++;
            } while (mayor < a);
            Console.WriteLine(mayor);
        }
        static void Ej5() 
        {
            Console.Write("Ingresa n terminos de la serie de Fibonacci:");
            int n = int.Parse(Console.ReadLine());
            int contador =0;
            int primero = 0;
            int segundo = 0;
            do
            {
                Console.WriteLine(primero);
                int siguiente = primero + segundo;
                primero =segundo;
                segundo = siguiente;
                contador++;
            }while (contador < n);
        }
        static void Ej6() 
        {
            int opcion;
            do
            {
                Console.WriteLine("----Menu----");
                Console.WriteLine("{1}. Leer numeros A y B");
                Console.WriteLine("{2}. Suma");
                Console.WriteLine("{3}. Producto");
                Console.WriteLine("{4}. División");
                Console.WriteLine("{5}. Salir");
                Console.WriteLine("Ingresa opción");
                opcion = int.Parse(Console.ReadLine());
                int suma = 0;
                int producto;
                int division;
                int a = 0;
                int b = 0;

            } while (true);
            switch (opcion)
            {
                case 1:
                    Console.Write("Ingresa primer numero: ");
                    int a = int.Parse(Console.ReadLine());
                    Console.Write("Ingresa segundo numero:");
                    int b = int.Parse(Console.ReadLine());
                    break;

                case 2: suma = a + b;
                    Console.WriteLine($"{2}. Suma"); break;
                case 3: Console.WriteLine($"{3}. Producto"); break;
                case 4: Console.WriteLine($"{4}. División"); break;
                case 5: Console.WriteLine($"{5}. Salir"); break;
            }
        }
        static void Ej7() { }
    }
}
