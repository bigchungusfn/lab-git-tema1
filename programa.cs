using System;

namespace ProyectoGit
{
    class Programa
    {
        static void Main(string[] args)
        {
            Console.Write("Ingresa tu nombre: ");
            string nombre = Console.ReadLine();

            Console.WriteLine($"¡Hola, {nombre}! Bienvenido a Git y GitHub.");
        }
    }
}
