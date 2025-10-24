using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Computronic
    {
        public string NombreEmpleado;
        public double VentaRealizada;
        public double Bonificacion;
        public List<Computronic> Empleados;

        public Computronic()
        {
            Empleados = new List<Computronic>();
        }

        public Computronic(string nombre, double venta)
        {
            NombreEmpleado = nombre;
            VentaRealizada = venta;
            Bonificacion = CalcularBonificacion(venta);
        }

        public void MenuComputronic()
        {
            int opcionComputronic;

            do
            {
                Console.WriteLine("\n=== SISTEMA COMPUTRONIC ===");
                Console.WriteLine("1. Registrar ventas de empleados");
                Console.WriteLine("2. Mostrar reportes de ventas");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");

                opcionComputronic = int.Parse(Console.ReadLine());

                switch (opcionComputronic)
                {
                    case 1:
                        RegistrarVentas();
                        break;
                    case 2:
                        MostrarReportes();
                        break;
                    case 3:
                        Console.WriteLine("Saliendo del sistema COMPUTRONIC...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcionComputronic != 3);
        }

        public void RegistrarVentas()
        {
            Console.Write("Ingrese la cantidad de empleados: ");
            int cantidadEmpleados = int.Parse(Console.ReadLine());

            for (int i = 0; i < cantidadEmpleados; i++)
            {
                Console.WriteLine($"\n--- Empleado {i + 1} ---");
                Console.Write("Ingrese el nombre del empleado: ");
                string nombre = Console.ReadLine();

                Console.Write("Ingrese el monto total de ventas realizadas: $");
                double venta = double.Parse(Console.ReadLine());

                // Validar que sea positivo
                if (venta < 0)
                {
                    Console.WriteLine("Error: El monto debe ser positivo. Intente nuevamente.");
                    i--; // Repetir este empleado
                    continue;
                }

                Computronic nuevoEmpleado = new Computronic(nombre, venta);
                Empleados.Add(nuevoEmpleado);
                Console.WriteLine($"Empleado {nombre} registrado con ventas de ${venta:N0}");
            }
        }

        public void MostrarReportes()
        {
            if (Empleados.Count == 0)
            {
                Console.WriteLine("No hay empleados registrados.");
                return;
            }

            Console.WriteLine("\n=== REPORTES COMPUTRONIC ===");

            // Reporte por empleado
            Console.WriteLine("\nDETALLE POR EMPLEADO:");
            Console.WriteLine("==================================================================");
            Console.WriteLine("| Empleado          | Ventas       | Bonificación | Total a Pagar |");
            Console.WriteLine("==================================================================");

            foreach (var empleado in Empleados)
            {
                double totalPagar = 500000 + empleado.Bonificacion;
                Console.WriteLine($"| {empleado.NombreEmpleado,-17} | ${empleado.VentaRealizada,11:N0} | ${empleado.Bonificacion,11:N0} | ${totalPagar,12:N0} |");
            }
            Console.WriteLine("==================================================================");

            // Estadísticas de ventas por categoría
            Console.WriteLine("\nESTADÍSTICAS DE VENTAS POR CATEGORÍA:");
            int ventasCat1 = 0, ventasCat2 = 0, ventasCat3 = 0;
            double totalVentasCat1 = 0, totalVentasCat2 = 0, totalVentasCat3 = 0;

            foreach (var empleado in Empleados)
            {
                if (empleado.VentaRealizada <= 300000)
                {
                    ventasCat1++;
                    totalVentasCat1 += empleado.VentaRealizada;
                }
                else if (empleado.VentaRealizada > 300000 && empleado.VentaRealizada < 800000)
                {
                    ventasCat2++;
                    totalVentasCat2 += empleado.VentaRealizada;
                }
                else if (empleado.VentaRealizada >= 800000)
                {
                    ventasCat3++;
                    totalVentasCat3 += empleado.VentaRealizada;
                }
            }

            Console.WriteLine($"Ventas <= $300.000: {ventasCat1} empleados - Total: ${totalVentasCat1:N0}");
            Console.WriteLine($"Ventas entre $300.001 y $799.999: {ventasCat2} empleados - Total: ${totalVentasCat2:N0}");
            Console.WriteLine($"Ventas >= $800.000: {ventasCat3} empleados - Total: ${totalVentasCat3:N0}");

            // Totales generales
            Console.WriteLine("\nTOTALES GENERALES:");
            double totalVentasEmpresa = 0;
            double totalBonificaciones = 0;
            double totalPagosEmpleados = 0;

            foreach (var empleado in Empleados)
            {
                totalVentasEmpresa += empleado.VentaRealizada;
                totalBonificaciones += empleado.Bonificacion;
                totalPagosEmpleados += 500000 + empleado.Bonificacion;
            }

            Console.WriteLine($"Total ventas empresa: ${totalVentasEmpresa:N0}");
            Console.WriteLine($"Total bonificaciones: ${totalBonificaciones:N0}");
            Console.WriteLine($"Total pagos a empleados: ${totalPagosEmpleados:N0}");
            Console.WriteLine($"Cantidad total de empleados: {Empleados.Count}");

            // Distribución de bonificaciones
            Console.WriteLine("\nDISTRIBUCIÓN DE BONIFICACIONES:");
            int bonifCat1 = 0, bonifCat2 = 0, bonifCat3 = 0;
            double totalBonifCat1 = 0, totalBonifCat2 = 0, totalBonifCat3 = 0;

            foreach (var empleado in Empleados)
            {
                if (empleado.VentaRealizada >= 400000 && empleado.VentaRealizada <= 800000)
                {
                    if (empleado.VentaRealizada >= 400000 && empleado.VentaRealizada <= 800000)
                    {
                        if (empleado.VentaRealizada == 400000)
                        {
                            bonifCat1++;
                            totalBonifCat1 += empleado.Bonificacion;
                        }
                        else if (empleado.VentaRealizada > 400000 && empleado.VentaRealizada <= 800000)
                        {
                            bonifCat2++;
                            totalBonifCat2 += empleado.Bonificacion;
                        }
                    }
                }
                else if (empleado.VentaRealizada > 800000)
                {
                    bonifCat3++;
                    totalBonifCat3 += empleado.Bonificacion;
                }
            }

            Console.WriteLine($"Bonificación 3% (Ventas = $400.000): {bonifCat1} empleados - Total: ${totalBonifCat1:N0}");
            Console.WriteLine($"Bonificación 5% (Ventas $400.001-$800.000): {bonifCat2} empleados - Total: ${totalBonifCat2:N0}");
            Console.WriteLine($"Bonificación 10% (Ventas > $800.000): {bonifCat3} empleados - Total: ${totalBonifCat3:N0}");
        }

        public double CalcularBonificacion(double venta)
        {
            if (venta >= 400000 && venta <= 800000)
            {
                if (venta == 400000)
                    return venta * 0.03; // 3%
                else if (venta > 400000 && venta <= 800000)
                    return venta * 0.05; // 5%
            }
            else if (venta > 800000)
            {
                return venta * 0.10; // 10%
            }
            return 0; // No hay bonificación para ventas menores a 400,000
        }

        public void MostrarInfoEmpleado()
        {
            double totalPagar = 500000 + Bonificacion;
            Console.WriteLine($"{NombreEmpleado} - Ventas: ${VentaRealizada:N0} - Bonificación: ${Bonificacion:N0} - Total: ${totalPagar:N0}");
        }
    }
}
    
