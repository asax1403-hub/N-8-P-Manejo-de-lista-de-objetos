using ConsoleApp9.Clase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    internal class Program
    {
        /// <summary>
        /// ASA 
        /// 12/03/2026
        /// este es mi programa principal donde se muetra las listas
        /// de estuddiantes , y la cantidad de estudiantes , el promedio de edades y el promedio general de calificaciones
        /// y la busqueda del estudiante por nombre
        /// </summary>

        static void Main(string[] args)
        {
            List<Estudiante> estudiantes = new List<Estudiante>();
            estudiantes.Add(new Estudiante("Ana Lopez", 20, "Ing. Sistemas", 9.2));
            estudiantes.Add(new Estudiante("Carlos Perez", 17, "Diseño", 8.4));
            estudiantes.Add(new Estudiante("Maria Gomez", 22, "Ing. Sistemas", 9.0));
            estudiantes.Add(new Estudiante("Luis Martinez", 18, "Arquitectura", 8.7));
            estudiantes.Add(new Estudiante("Sofia Ramirez", 16, "Medicina", 9.5));
            Console.WriteLine("Todos los estudiantes");
            foreach (Estudiante x in estudiantes)
            {
                x.MostrarInfo();
            }
            Console.WriteLine("Estudiantes mayores de edad");
            foreach (Estudiante x in estudiantes)
            {
                if (x.EsMayorDeEdad())
                {
                    x.MostrarInfo();
                }
            }
            Console.WriteLine("Cantidad total de estudiantes: " + estudiantes.Count);
            double promedioEdades = estudiantes.Average(e => e.Edad);
            Console.WriteLine("Promedio de edades: " + promedioEdades);
            double promedioCalificaciones = estudiantes.Average(e => e.Promedio);
            Console.WriteLine("Promedio general de calificaciones: " + promedioCalificaciones);
            string nombreBuscado = "Luis Martinez";
            Estudiante encontrado = estudiantes.Find(e => e.Nombre == nombreBuscado);

            Console.WriteLine("Busqueda de estudiante");
            if (encontrado != null)
            {
                encontrado.MostrarInfo();
            }
            else
            {
                Console.WriteLine("Estudiante no encontrado.");
            }
        }
    }
 }

