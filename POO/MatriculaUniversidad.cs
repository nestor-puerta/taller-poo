using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class MatriculaUniversidad
    {
        public string ProgramaAcademico;
        public string FormaPago;
        public int CantidadEstudiantes;
        public List<MatriculaUniversidad> Estudiantes;

        public MatriculaUniversidad()
        {
            Estudiantes = new List<MatriculaUniversidad>();
        }

        public MatriculaUniversidad(string programa, string formaPago)
        {
            ProgramaAcademico = programa;
            FormaPago = formaPago;
        }

        public void MenuMatricula()
        {
            int opcionMatricula;

            do
            {
                Console.WriteLine("\n=== SISTEMA DE MATRÍCULA UNIVERSITARIA ===");
                Console.WriteLine("1. Matricular estudiantes");
                Console.WriteLine("2. Mostrar reportes");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");

                opcionMatricula = int.Parse(Console.ReadLine());

                switch (opcionMatricula)
                {
                    case 1:
                        MatricularEstudiantes();
                        break;
                    case 2:
                        MostrarReportes();
                        break;
                    case 3:
                        Console.WriteLine("Saliendo del sistema de matrícula...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcionMatricula != 3);
        }

        public void MatricularEstudiantes()
        {
            Console.Write("Ingrese la cantidad de estudiantes a matricular: ");
            int cantidad = int.Parse(Console.ReadLine());

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\n--- Estudiante {i + 1} ---");

                Console.WriteLine("Programas académicos disponibles:");
                Console.WriteLine("1. Ingeniería de sistemas (20 créditos, 18% descuento efectivo)");
                Console.WriteLine("2. Psicología (16 créditos, 12% descuento efectivo)");
                Console.WriteLine("3. Economía (18 créditos, 10% descuento efectivo)");
                Console.WriteLine("4. Comunicación Social (18 créditos, 5% descuento efectivo)");
                Console.WriteLine("5. Administración de Empresas (20 créditos, 15% descuento efectivo)");
                Console.Write("Seleccione el programa académico (1-5): ");
                int programa = int.Parse(Console.ReadLine());

                Console.WriteLine("Formas de pago:");
                Console.WriteLine("1. Efectivo (con descuento)");
                Console.WriteLine("2. Pago en línea (sin descuento)");
                Console.Write("Seleccione la forma de pago (1-2): ");
                int pago = int.Parse(Console.ReadLine());

                string programaSeleccionado = "";
                string formaPagoSeleccionada = pago == 1 ? "Efectivo" : "Pago en línea";

                switch (programa)
                {
                    case 1:
                        programaSeleccionado = "Ingeniería de sistemas";
                        break;
                    case 2:
                        programaSeleccionado = "Psicología";
                        break;
                    case 3:
                        programaSeleccionado = "Economía";
                        break;
                    case 4:
                        programaSeleccionado = "Comunicación Social";
                        break;
                    case 5:
                        programaSeleccionado = "Administración de Empresas";
                        break;
                    default:
                        Console.WriteLine("Programa inválido, se asignará Ingeniería de sistemas.");
                        programaSeleccionado = "Ingeniería de sistemas";
                        break;
                }

                MatriculaUniversidad nuevoEstudiante = new MatriculaUniversidad(programaSeleccionado, formaPagoSeleccionada);
                Estudiantes.Add(nuevoEstudiante);
                Console.WriteLine($"Estudiante matriculado en {programaSeleccionado} - Pago: {formaPagoSeleccionada}");
            }
        }

        public void MostrarReportes()
        {
            if (Estudiantes.Count == 0)
            {
                Console.WriteLine("No hay estudiantes matriculados.");
                return;
            }

            // a. Cantidad de estudiantes por programa
            Console.WriteLine("\na. CANTIDAD DE ESTUDIANTES INSCRITOS POR PROGRAMA:");
            var programas = new Dictionary<string, int>
            {
                {"Ingeniería de sistemas", 0},
                {"Psicología", 0},
                {"Economía", 0},
                {"Comunicación Social", 0},
                {"Administración de Empresas", 0}
            };

            foreach (var estudiante in Estudiantes)
            {
                programas[estudiante.ProgramaAcademico]++;
            }

            foreach (var programa in programas)
            {
                Console.WriteLine($"   {programa.Key}: {programa.Value} estudiantes");
            }

            // b. Total de créditos inscritos
            Console.WriteLine("\nb. TOTAL DE CRÉDITOS INSCRITOS:");
            int totalCreditos = 0;
            foreach (var estudiante in Estudiantes)
            {
                totalCreditos += ObtenerCreditosPrograma(estudiante.ProgramaAcademico);
            }
            Console.WriteLine($"   Total créditos: {totalCreditos}");

            // c. Valor total sin descuento
            Console.WriteLine("\nc. VALOR TOTAL SIN DESCUENTO:");
            double valorSinDescuento = totalCreditos * 200000;
            Console.WriteLine($"   ${valorSinDescuento:N0}");

            // d. Valor total de descuentos
            Console.WriteLine("\nd. VALOR TOTAL DE DESCUENTOS:");
            double totalDescuentos = 0;
            foreach (var estudiante in Estudiantes)
            {
                if (estudiante.FormaPago == "Efectivo")
                {
                    int creditos = ObtenerCreditosPrograma(estudiante.ProgramaAcademico);
                    double descuentoPorcentaje = ObtenerDescuentoPrograma(estudiante.ProgramaAcademico);
                    double valorEstudiante = creditos * 200000;
                    totalDescuentos += valorEstudiante * descuentoPorcentaje;
                }
            }
            Console.WriteLine($"   ${totalDescuentos:N0}");

            // e. Valor neto de las inscripciones
            Console.WriteLine("\ne. VALOR NETO DE LAS INSCRIPCIONES:");
            double valorNeto = valorSinDescuento - totalDescuentos;
            Console.WriteLine($"   ${valorNeto:N0}");

            // Resumen adicional
            Console.WriteLine("\n=== RESUMEN ADICIONAL ===");
            int estudiantesEfectivo = 0;
            int estudiantesLinea = 0;

            foreach (var estudiante in Estudiantes)
            {
                if (estudiante.FormaPago == "Efectivo")
                    estudiantesEfectivo++;
                else
                    estudiantesLinea++;
            }

            Console.WriteLine($"Total estudiantes: {Estudiantes.Count}");
            Console.WriteLine($"Estudiantes que pagaron en efectivo: {estudiantesEfectivo}");
            Console.WriteLine($"Estudiantes que pagaron en línea: {estudiantesLinea}");
        }

        public int ObtenerCreditosPrograma(string programa)
        {
            switch (programa)
            {
                case "Ingeniería de sistemas": return 20;
                case "Psicología": return 16;
                case "Economía": return 18;
                case "Comunicación Social": return 18;
                case "Administración de Empresas": return 20;
                default: return 0;
            }
        }

        public double ObtenerDescuentoPrograma(string programa)
        {
            switch (programa)
            {
                case "Ingeniería de sistemas": return 0.18;
                case "Psicología": return 0.12;
                case "Economía": return 0.10;
                case "Comunicación Social": return 0.05;
                case "Administración de Empresas": return 0.15;
                default: return 0;
            }
        }

        public void MostrarInfoEstudiante()
        {
            Console.WriteLine($"{ProgramaAcademico} - {FormaPago}");
        }
    }
}
    