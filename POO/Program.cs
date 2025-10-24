using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA INTEGRAL DE GESTIÓN ===");
            Console.WriteLine("Seleccione la actividad a ejecutar:");
            Console.WriteLine("1. Cálculo de préstamo estudiantil");
            Console.WriteLine("2. Generador de colilla de pago");
            Console.WriteLine("3. Programa agenda de personas");
            Console.WriteLine("4. Administración de biblioteca");
            Console.WriteLine("5. Matrícula universitaria");
            Console.WriteLine("6. Sistema de ventas COMPUTRONIC");
            Console.WriteLine("7. Estadísticas de seguros de tránsito");
            Console.WriteLine("8. Bonificaciones Tik Tok");
            Console.WriteLine("9. Distribución de alcohol");
            Console.Write("Ingrese su opción (1-9): ");
            int opcion = int.Parse(Console.ReadLine());
            switch (opcion)
            {
                case 1:
                    Console.WriteLine("=== CALCULADORA DE PRÉSTAMO A 5 AÑOS ===");
                    Console.WriteLine("Tasa de interés: 5% anual fijo");
                    Console.WriteLine();

                    // Solicitar el monto del préstamo
                    Console.Write("Ingrese el monto del préstamo: ");
                    double montoPrincipal = Convert.ToDouble(Console.ReadLine());

                    // Parámetros del préstamo
                    double tasaInteresAnual = 0.05; // 5%
                    int plazoAnios = 5;

                    // Calcular información solicitada
                    // 1. Intereses pagados en un año
                    double interesesUnAño = montoPrincipal * tasaInteresAnual;

                    // 2. Intereses pagados en el tercer trimestre del año
                    double interesesTercerTrimestre = (montoPrincipal * tasaInteresAnual) / 4;

                    // 3. Intereses pagados en el primer mes
                    double interesesPrimerMes = (montoPrincipal * tasaInteresAnual) / 12;

                    // 4. Total a pagar (principal + intereses totales)
                    double interesesTotales = montoPrincipal * tasaInteresAnual * plazoAnios;
                    double totalPagar = montoPrincipal + interesesTotales;

                    // Mostrar resultados
                    Console.WriteLine("\n=== RESULTADOS DEL CÁLCULO ===");
                    Console.WriteLine($"Monto del préstamo: {montoPrincipal:C}");
                    Console.WriteLine($"Tasa de interés anual: {tasaInteresAnual * 100}%");
                    Console.WriteLine($"Plazo: {plazoAnios} años");
                    Console.WriteLine("----------------------------------------");

                    Console.WriteLine($"\n1. Intereses pagados en un año: {interesesUnAño:C}");
                    Console.WriteLine($"2. Intereses pagados en el tercer trimestre: {interesesTercerTrimestre:C}");
                    Console.WriteLine($"3. Intereses pagados en el primer mes: {interesesPrimerMes:C}");
                    Console.WriteLine($"4. Total a pagar (principal + intereses): {totalPagar:C}");
                    Console.WriteLine($"   - Principal: {montoPrincipal:C}");
                    Console.WriteLine($"   - Intereses totales: {interesesTotales:C}");

                    // Información adicional
                    Console.WriteLine("\n=== DESGLOSE ANUAL ===");
                    for (int año = 1; año <= plazoAnios; año++)
                    {
                        double interesesAño = montoPrincipal * tasaInteresAnual;
                        Console.WriteLine($"Año {año}: Intereses = {interesesAño:C}");
                    }
                    break;
                case 2:
                    Console.WriteLine("=== COLILLA DE PAGO ===");
                    Console.WriteLine();

                    // Solicitar información del usuario
                    Console.Write("Ingrese el salario del empleado: ");
                    double salario = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Ingrese el valor de ahorro mensual programado: ");
                    double ahorroMensual = Convert.ToDouble(Console.ReadLine());

                    // Calcular deducciones
                    double deduccionEPS = salario * 0.125; // 12.5%
                    double deduccionPension = salario * 0.16; // 16%

                    // Calcular total a recibir
                    double totalDeducciones = deduccionEPS + deduccionPension + ahorroMensual;
                    double totalRecibir = salario - totalDeducciones;

                    // Mostrar colilla de pago
                    Console.WriteLine("\n=== COLILLA DE PAGO - DETALLE ===");
                    Console.WriteLine($"Salario del empleado: {salario:C}");
                    Console.WriteLine($"Ahorro mensual programado: {ahorroMensual:C}");
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine("DEDUCCIONES:");
                    Console.WriteLine($"- Aporte a Salud (EPS 12.5%): {deduccionEPS:C}");
                    Console.WriteLine($"- Aporte a Fondo de Pensiones (16%): {deduccionPension:C}");
                    Console.WriteLine($"- Ahorro programado: {ahorroMensual:C}");
                    Console.WriteLine($"TOTAL DEDUCCIONES: {totalDeducciones:C}");
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine($"TOTAL A RECIBIR: {totalRecibir:C}");
                    Console.WriteLine("========================================");

                    // Mostrar desglose porcentual
                    Console.WriteLine("\n=== DESGLOSE PORCENTUAL ===");
                    Console.WriteLine($"Salario base: 100% ({salario:C})");
                    Console.WriteLine($"EPS: 12.5% ({deduccionEPS:C})");
                    Console.WriteLine($"Pensión: 16% ({deduccionPension:C})");
                    Console.WriteLine($"Ahorro: {(ahorroMensual / salario) * 100:F2}% ({ahorroMensual:C})");
                    Console.WriteLine($"Neto a recibir: {(totalRecibir / salario) * 100:F2}% ({totalRecibir:C})");
                    break;
                case 3:
                    Persona gestionPersonas = new Persona();
                    gestionPersonas.MenuGestion();
                    break;
                case 4:
                    Libro biblioteca = new Libro();
                    biblioteca.MenuBiblioteca();

                    break;
                case 5:
                    MatriculaUniversidad matricula = new MatriculaUniversidad();
                    matricula.MenuMatricula();
                    break;
                case 6:
                    Computronic computronic = new Computronic();
                    computronic.MenuComputronic();
                    break;
                case 7:
                    Seguros seguros = new Seguros();
                    seguros.MenuSeguros();
                    break;
                case 8:
                    TikTok tikTok = new TikTok();
                    tikTok.MenuTikTok();
                    break;
                case 9:
                    DistribucionAlcohol distribucion = new DistribucionAlcohol();
                    distribucion.MenuDistribucion();
                    break;
            }
        }
    }
}