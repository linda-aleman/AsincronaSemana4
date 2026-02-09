using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsoDeArreglos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int estudiantes = 5;
            int cantidadNotas = 3;

            //Arreglo bidimensional para notas
            double[,] notas = new double[estudiantes, cantidadNotas];

            //Arreglo para promedios
            double[] promedios = new double[estudiantes];

            //Ingresar notas 
            for (int i = 0; i < estudiantes; i++)
            {
                Console.WriteLine($"\nEstudiantes {i + 1}");
                for (int j = 0; j < cantidadNotas; j++)
                {
                    Console.WriteLine($"Ingrese nota {j + 1}:");
                    notas[i, j] = Convert.ToDouble(Console.ReadLine());
                }
            }

            //Calcular promedios
            for (int i = 0; i < estudiantes; i++)
            {
                double suma = 0;
                for (int j = 0; j < cantidadNotas; j++)
                {
                    suma += notas[i, j];
                }

                promedios[i] = suma / cantidadNotas;
            }

            // Mostrar resultados
            Console.WriteLine("\n Resultados");

                for (int i = 0; i < estudiantes; i ++)
                {
                Console.WriteLine($"Estudiante {i + 1} notas: ");

                for (int J = 0; J < cantidadNotas; J++)
                    {
                    Console.WriteLine(notas[i, J] + "");
                    }
                    Console.WriteLine($"|promedio: {promedios[i]:F2}");
                }

            
        }
    }
}