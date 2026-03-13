using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9.Clase
{
    internal class Estudiante
    {
        /// <summary>
        /// ASA
        /// 12/03/2026
        /// Aqui se hace la clase estudiantes con sus caracteristicas
        /// </summary>
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Carrera { get; set; }
        public double Promedio { get; set; }
        public Estudiante(string nombre, int edad, string carrera, double promedio)
        {
            Nombre = nombre;
            Edad = edad;
            Carrera = carrera;
            Promedio = promedio;
        }
        public void MostrarInfo()
        {
            Console.WriteLine($"Nombre: {Nombre} | Edad: {Edad} | Carrera: {Carrera} | Promedio: {Promedio}");
        }
        public bool EsMayorDeEdad()
        {
            return Edad >= 18;
        }
    }
}
