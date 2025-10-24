using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class TikTok
    {
        public string NombreEmpleado;
        public int DiaNacimiento;
        public int MesNacimiento;
        public int AnoNacimiento;
        public double Bono;
        public List<TikTok> Empleados;

        public TikTok()
        {
            Empleados = new List<TikTok>();
        }

        public TikTok(string nombre, int dia, int mes, int ano)
        {
            NombreEmpleado = nombre;
            DiaNacimiento = dia;
            MesNacimiento = mes;
            AnoNacimiento = ano;
            Bono = CalcularBono(ano);
        }

        public void MenuTikTok()
        {
            int opcionTikTok;

            do
            {
                Console.WriteLine("\n=== SISTEMA TIK TOK - BONIFICACIONES ===");
                Console.WriteLine("1. Registrar empleados");
                Console.WriteLine("2. Mostrar reportes de bonificaciones");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");

                opcionTikTok = int.Parse(Console.ReadLine());

                switch (opcionTikTok)
                {
                    case 1:
                        RegistrarEmpleados();
                        break;
                    case 2:
                        MostrarReportes();
                        break;
                    case 3:
                        Console.WriteLine("Saliendo del sistema Tik Tok...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcionTikTok != 3);
        }

        public void RegistrarEmpleados()
        {
            Console.Write("Ingrese la cantidad de empleados a registrar: ");
            int cantidad = int.Parse(Console.ReadLine());

            int anoActual = 2023; // Año actual de referencia

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\n--- Empleado {i + 1} ---");

                Console.Write("Ingrese el nombre del empleado: ");
                string nombre = Console.ReadLine();

                Console.Write("Ingrese el día de nacimiento (1-31): ");
                int dia = int.Parse(Console.ReadLine());

                Console.Write("Ingrese el mes de nacimiento (1-12): ");
                int mes = int.Parse(Console.ReadLine());

                Console.Write("Ingrese el año de nacimiento: ");
                int ano = int.Parse(Console.ReadLine());

                // Validar fecha
                if (!EsFechaValida(dia, mes, ano))
                {
                    Console.WriteLine("Fecha de nacimiento inválida. Intente nuevamente.");
                    i--;
                    continue;
                }

                TikTok nuevoEmpleado = new TikTok(nombre, dia, mes, ano);
                Empleados.Add(nuevoEmpleado);

                int edad = CalcularEdad(ano, anoActual);
                Console.WriteLine($"Empleado {nombre} registrado - Edad: {edad} años - Bono: ${nuevoEmpleado.Bono:N0}");
            }
        }

        public void MostrarReportes()
        {
            if (Empleados.Count == 0)
            {
                Console.WriteLine("No hay empleados registrados.");
                return;
            }

            Console.WriteLine("\n=== REPORTES TIK TOK ===");

            int anoActual = 2023;
            double totalBonos = 0;
            int totalEmpleadosAptos = 0;
            int sumaEdades = 0;

            // Diccionario para contar empleados por mes
            Dictionary<int, int> empleadosPorMes = new Dictionary<int, int>();
            Dictionary<int, double> bonosPorMes = new Dictionary<int, double>();

            // Inicializar diccionarios
            for (int mes = 1; mes <= 12; mes++)
            {
                empleadosPorMes[mes] = 0;
                bonosPorMes[mes] = 0;
            }

            // Procesar empleados
            foreach (var empleado in Empleados)
            {
                int edad = CalcularEdad(empleado.AnoNacimiento, anoActual);

                // Solo considerar empleados entre 18 y 50 años
                if (edad >= 18 && edad < 50)
                {
                    totalEmpleadosAptos++;
                    sumaEdades += edad;
                    totalBonos += empleado.Bono;

                    // Contar por mes
                    empleadosPorMes[empleado.MesNacimiento]++;
                    bonosPorMes[empleado.MesNacimiento] += empleado.Bono;
                }
            }

            // a. Promedio de edades
            Console.WriteLine("\na. PROMEDIO DE EDADES:");
            if (totalEmpleadosAptos > 0)
            {
                double promedioEdades = (double)sumaEdades / totalEmpleadosAptos;
                Console.WriteLine($"   {promedioEdades:F1} años ({totalEmpleadosAptos} empleados aptos)");
            }
            else
            {
                Console.WriteLine("   No hay empleados aptos para bonificación");
            }

            // b. Lista desglosada por meses
            Console.WriteLine("\nb. LISTA DESGLOSADA POR MESES:");
            Console.WriteLine("==============================================");
            Console.WriteLine("| Mes           | Empleados TikTok | Dinero en Bonos |");
            Console.WriteLine("==============================================");

            string[] nombresMeses = {
                "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
                "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
            };

            for (int mes = 1; mes <= 12; mes++)
            {
                int empleadosMes = empleadosPorMes[mes];
                double bonoMes = bonosPorMes[mes];

                if (empleadosMes > 0)
                {
                    string empleadosTexto = $"{empleadosMes} empleado{(empleadosMes > 1 ? "s" : "")}";
                    string bonoTexto = bonoMes > 0 ? $"${bonoMes:N0}" : "$0";

                    Console.WriteLine($"| {nombresMeses[mes - 1],-12} | {empleadosMes,-16} | {bonoTexto,-14} |");
                }
            }
            Console.WriteLine("==============================================");

            // c. Total de dinero por concepto de bonificación
            Console.WriteLine("\nc. TOTAL DE DINERO POR CONCEPTO DE BONIFICACIÓN:");
            Console.WriteLine($"   ${totalBonos:N0}");

            // Información adicional
            Console.WriteLine("\n=== INFORMACIÓN ADICIONAL ===");
            Console.WriteLine($"Total empleados registrados: {Empleados.Count}");
            Console.WriteLine($"Empleados aptos para bonificación (18-49 años): {totalEmpleadosAptos}");
            Console.WriteLine($"Empleados no aptos: {Empleados.Count - totalEmpleadosAptos}");

            // Distribución por rangos de edad
            Console.WriteLine("\nDISTRIBUCIÓN POR RANGOS DE EDAD:");
            int edad18a25 = 0, edad26a35 = 0, edad36a49 = 0;

            foreach (var empleado in Empleados)
            {
                int edad = CalcularEdad(empleado.AnoNacimiento, anoActual);
                if (edad >= 18 && edad <= 25) edad18a25++;
                else if (edad >= 26 && edad <= 35) edad26a35++;
                else if (edad >= 36 && edad <= 49) edad36a49++;
            }

            Console.WriteLine($"   18-25 años: {edad18a25} empleados");
            Console.WriteLine($"   26-35 años: {edad26a35} empleados");
            Console.WriteLine($"   36-49 años: {edad36a49} empleados");

            // Empleados con mayor bono
            Console.WriteLine("\nTOP 3 EMPLEADOS CON MAYOR BONO:");
            var empleadosAptos = new List<TikTok>();
            foreach (var empleado in Empleados)
            {
                int edad = CalcularEdad(empleado.AnoNacimiento, anoActual);
                if (edad >= 18 && edad < 50)
                {
                    empleadosAptos.Add(empleado);
                }
            }

            empleadosAptos.Sort((x, y) => y.Bono.CompareTo(x.Bono));

            for (int i = 0; i < Math.Min(3, empleadosAptos.Count); i++)
            {
                var empleado = empleadosAptos[i];
                int edad = CalcularEdad(empleado.AnoNacimiento, anoActual);
                Console.WriteLine($"   {i + 1}. {empleado.NombreEmpleado} - {edad} años - Bono: ${empleado.Bono:N0}");
            }
        }

        public double CalcularBono(int anoNacimiento)
        {
            int anoActual = 2023;
            int edad = anoActual - anoNacimiento;

            // Solo empleados entre 18 y 49 años reciben bono
            if (edad >= 18 && edad < 50)
            {
                return 150000;
            }
            return 0;
        }

        public int CalcularEdad(int anoNacimiento, int anoActual)
        {
            return anoActual - anoNacimiento;
        }

        public bool EsFechaValida(int dia, int mes, int ano)
        {
            if (mes < 1 || mes > 12) return false;
            if (dia < 1 || dia > 31) return false;

            // Validar días según mes
            if (mes == 2) // Febrero
            {
                if (dia > 29) return false;
                if (dia == 29 && !EsBisiesto(ano)) return false;
            }
            else if (mes == 4 || mes == 6 || mes == 9 || mes == 11) // Meses con 30 días
            {
                if (dia > 30) return false;
            }

            // Validar año (no puede ser mayor al actual)
            if (ano > 2023) return false;
            if (ano < 1900) return false;

            return true;
        }

        public bool EsBisiesto(int ano)
        {
            return (ano % 4 == 0 && ano % 100 != 0) || (ano % 400 == 0);
        }

        public void MostrarInfoEmpleado(int anoActual)
        {
            int edad = CalcularEdad(AnoNacimiento, anoActual);
            string apto = (edad >= 18 && edad < 50) ? "SÍ" : "NO";
            Console.WriteLine($"{NombreEmpleado} - {DiaNacimiento}/{MesNacimiento}/{AnoNacimiento} - Edad: {edad} - Bono: ${Bono:N0} - Apto: {apto}");
        }
    }
}

