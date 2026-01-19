using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alumnos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int alumnos;
            double cal1, cal2, cal3, promedio;
            double mayor = 0, menor = 10;
            double sumainter = 0;
            int continter = 0;
            double promediointer = 0;

            Console.Write("Ingrese el numero de alumnos: ");
            alumnos = int.Parse(Console.ReadLine());

            for (int i = 1; i <= alumnos; i++)
            {
                Console.WriteLine("\nAlumno " + i);

                Console.Write("Calificacion 1: ");
                cal1 = double.Parse(Console.ReadLine());

                Console.Write("Calificacion 2: ");
                cal2 = double.Parse(Console.ReadLine());

                Console.Write("Calificacion 3: ");
                cal3 = double.Parse(Console.ReadLine());

                promedio = (cal1 + cal2 + cal3) / 3;

                Console.WriteLine("Calificacion final: " + promedio);

                if (promedio > mayor)
                    mayor = promedio;

                if (promedio < menor)
                    menor = promedio;

                if (promedio >= 6 && promedio < 9)
                {
                    sumainter += promedio;
                    continter++;
                }
            }

            if (continter > 0)
                promediointer = sumainter / continter;

            Console.WriteLine("\n=== Calificaciones ===");
            Console.WriteLine("Calificacion mayor: " + mayor);
            Console.WriteLine("Calificacion menor: " + menor);

            if (continter > 0)
                Console.WriteLine("Promedio de calificaciones intermedias: " + promediointer);
            else
                Console.WriteLine("No hubo calificaciones intermedias");
        }
    }
}
