using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaEstudiantes
{
    // Modelo principal
    public class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Curso { get; set; }
        public decimal Calificacion { get; set; }
        public DateTime FechaInscripcion { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Nombre} - {Edad} años - {Curso} - Nota: {Calificacion:F2}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE GESTIÓN DE ESTUDIANTES ===\n");

            // DATOS DE PRUEBA
            List<Estudiante> estudiantes = ObtenerEstudiantesPrueba();

            Console.WriteLine("📋 Estudiantes cargados:");
            foreach (var est in estudiantes)
            {
                Console.WriteLine(est);
            }

            Console.WriteLine("\n" + new string('-', 60));
            Console.WriteLine("AQUÍ VAS A RESOLVER LOS EJERCICIOS");
            Console.WriteLine(new string('-', 60) + "\n");

            // ============================================
            // ESPACIO PARA TUS EJERCICIOS
            // ============================================

            // Ejemplo de uso básico:
            // var mayoresDeEdad = estudiantes.Where(e => e.Edad >= 18).ToList();


            Console.WriteLine("\n✅ Programa finalizado. Presiona cualquier tecla...");
            Console.ReadKey();
        }

        // Método para generar datos de prueba
        static List<Estudiante> ObtenerEstudiantesPrueba()
        {
            return new List<Estudiante>
            {
                new Estudiante { Id = 1, Nombre = "Ana García", Edad = 20, Curso = "Backend .NET", Calificacion = 8.5m, FechaInscripcion = new DateTime(2023, 3, 15) },
                new Estudiante { Id = 2, Nombre = "Carlos Ruiz", Edad = 17, Curso = "Frontend React", Calificacion = 7.2m, FechaInscripcion = new DateTime(2023, 5, 20) },
                new Estudiante { Id = 3, Nombre = "María López", Edad = 22, Curso = "Backend .NET", Calificacion = 9.1m, FechaInscripcion = new DateTime(2023, 2, 10) },
                new Estudiante { Id = 4, Nombre = "Juan Pérez", Edad = 19, Curso = "DevOps", Calificacion = 6.8m, FechaInscripcion = new DateTime(2023, 4, 5) },
                new Estudiante { Id = 5, Nombre = "Sofía Martín", Edad = 21, Curso = "Backend .NET", Calificacion = 8.9m, FechaInscripcion = new DateTime(2023, 1, 18) },
                new Estudiante { Id = 6, Nombre = "Diego Torres", Edad = 18, Curso = "Frontend React", Calificacion = 7.5m, FechaInscripcion = new DateTime(2023, 6, 12) },
                new Estudiante { Id = 7, Nombre = "Laura Fernández", Edad = 23, Curso = "Backend .NET", Calificacion = 9.5m, FechaInscripcion = new DateTime(2023, 3, 8) },
                new Estudiante { Id = 8, Nombre = "Pedro Sánchez", Edad = 16, Curso = "Frontend React", Calificacion = 6.5m, FechaInscripcion = new DateTime(2023, 7, 22) },
                new Estudiante { Id = 9, Nombre = "Lucía Ramírez", Edad = 20, Curso = "DevOps", Calificacion = 8.2m, FechaInscripcion = new DateTime(2023, 2, 28) },
                new Estudiante { Id = 10, Nombre = "Miguel Ángel", Edad = 24, Curso = "Backend .NET", Calificacion = 7.8m, FechaInscripcion = new DateTime(2023, 5, 3) }
            };
        }
    }
}
