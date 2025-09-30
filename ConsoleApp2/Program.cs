using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random(); 
            int aleatorio =rnd.Next(1,10);//aleatorio=6
            int contador = 1;
            Console.Write("cuantos intentos deseas:");
            int intentos = int.Parse(Console.ReadLine());
            do
            {
                Console.WriteLine("ingrese numero:");
                int numeroingresado=int.Parse(Console.ReadLine());
                if (numeroingresado == aleatorio)
                {
                    Console.Beep(1000, 500);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.BackgroundColor = ConsoleColor.Red;//cambio el fondo de la consola
                    Console.WriteLine("ganaste!!!");
                    Console.ResetColor();//volver a los colores por defecto de la consola
                    Thread.Sleep(1000);//pausar la ejecucion un tiempo determinado en 1000 segundos
                    Console.Clear();//limpiar o borrar el texto de la consola
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.BackgroundColor = ConsoleColor.Blue;
                    Console.WriteLine("ganaste!!!");
                    Console.ResetColor();
                    break;//romper el proceso actual
                }
                else if (contador == intentos & numeroingresado != aleatorio)
                {
                    Console.WriteLine("se terminaron tus intentos, perdiste!");
                }
                else if(numeroingresado!=aleatorio)
                {
                    Console.WriteLine("vuelve a intentarlo");
                }
                if(numeroingresado  < aleatorio)
                    if(numeroingresado > aleatorio)
                    contador++;
            } while (contador<= intentos);
        }
    }
}
