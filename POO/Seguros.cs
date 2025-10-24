using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Seguros
    {
        public int AnoNacimiento;
        public int Sexo;
        public int RegistroCarro;
        public List<Seguros> Conductores;

        public Seguros()
        {
            Conductores = new List<Seguros>();
        }

        public Seguros(int anoNacimiento, int sexo, int registroCarro)
        {
            AnoNacimiento = anoNacimiento;
            Sexo = sexo;
            RegistroCarro = registroCarro;
        }

        public void MenuSeguros()
        {
            int opcionSeguros;

            do
            {
                Console.WriteLine("\n=== OFICINA DE SEGUROS - ESTADÍSTICAS DE ACCIDENTES ===");
                Console.WriteLine("1. Registrar conductores involucrados en accidentes");
                Console.WriteLine("2. Mostrar estadísticas");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");

                opcionSeguros = int.Parse(Console.ReadLine());

                switch (opcionSeguros)
                {
                    case 1:
                        RegistrarConductores();
                        break;
                    case 2:
                        MostrarEstadisticas();
                        break;
                    case 3:
                        Console.WriteLine("Saliendo del sistema de seguros...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcionSeguros != 3);
        }

        public void RegistrarConductores()
        {
            Console.Write("Ingrese la cantidad de conductores a registrar: ");
            int cantidad = int.Parse(Console.ReadLine());

            int anoActual = 2023; // Asumiendo que el último año es 2023

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\n--- Conductor {i + 1} ---");

                Console.Write("Ingrese el año de nacimiento: ");
                int anoNacimiento = int.Parse(Console.ReadLine());

                // Validar año de nacimiento
                if (anoNacimiento < 1900 || anoNacimiento > anoActual)
                {
                    Console.WriteLine("Año de nacimiento inválido. Intente nuevamente.");
                    i--;
                    continue;
                }

                Console.WriteLine("Sexo:");
                Console.WriteLine("1. Femenino");
                Console.WriteLine("2. Masculino");
                Console.Write("Seleccione el sexo (1-2): ");
                int sexo = int.Parse(Console.ReadLine());

                // Validar sexo
                if (sexo != 1 && sexo != 2)
                {
                    Console.WriteLine("Sexo inválido. Intente nuevamente.");
                    i--;
                    continue;
                }

                Console.WriteLine("Registro del carro:");
                Console.WriteLine("1. Bogotá");
                Console.WriteLine("2. Otras ciudades");
                Console.Write("Seleccione el registro (1-2): ");
                int registro = int.Parse(Console.ReadLine());

                // Validar registro
                if (registro != 1 && registro != 2)
                {
                    Console.WriteLine("Registro inválido. Intente nuevamente.");
                    i--;
                    continue;
                }

                Seguros nuevoConductor = new Seguros(anoNacimiento, sexo, registro);
                Conductores.Add(nuevoConductor);

                string sexoTexto = sexo == 1 ? "Femenino" : "Masculino";
                string registroTexto = registro == 1 ? "Bogotá" : "Otras ciudades";
                Console.WriteLine($"Conductor registrado: Nacimiento {anoNacimiento}, {sexoTexto}, Registro {registroTexto}");
            }
        }

        public void MostrarEstadisticas()
        {
            if (Conductores.Count == 0)
            {
                Console.WriteLine("No hay conductores registrados.");
                return;
            }

            Console.WriteLine("\n=== ESTADÍSTICAS DE CONDUCTORES ===");

            int totalConductores = Conductores.Count;
            int anoActual = 2023;

            // Contadores para estadísticas
            int menores30 = 0;
            int masculinos = 0;
            int femeninos = 0;
            int masculinos12a30 = 0;
            int registrosFueraBogota = 0;

            foreach (var conductor in Conductores)
            {
                int edad = anoActual - conductor.AnoNacimiento;

                // a. Conductores menores de 30 años
                if (edad < 30)
                {
                    menores30++;
                }

                // b. Por sexo
                if (conductor.Sexo == 1) // Femenino
                {
                    femeninos++;
                }
                else if (conductor.Sexo == 2) // Masculino
                {
                    masculinos++;

                    // c. Masculinos entre 12 y 30 años
                    if (edad >= 12 && edad <= 30)
                    {
                        masculinos12a30++;
                    }
                }

                // d. Registros fuera de Bogotá
                if (conductor.RegistroCarro == 2)
                {
                    registrosFueraBogota++;
                }
            }

            // Calcular porcentajes
            double porcentajeMenores30 = (double)menores30 / totalConductores * 100;
            double porcentajeMasculinos = (double)masculinos / totalConductores * 100;
            double porcentajeFemeninos = (double)femeninos / totalConductores * 100;
            double porcentajeMasculinos12a30 = masculinos > 0 ? (double)masculinos12a30 / masculinos * 100 : 0;
            double porcentajeFueraBogota = (double)registrosFueraBogota / totalConductores * 100;

            // Mostrar resultados
            Console.WriteLine($"\na. PORCENTAJE DE CONDUCTORES MENORES DE 30 AÑOS:");
            Console.WriteLine($"   {menores30} de {totalConductores} conductores ({porcentajeMenores30:F2}%)");

            Console.WriteLine($"\nb. PORCENTAJE DE CONDUCTORES POR SEXO:");
            Console.WriteLine($"   Masculino: {masculinos} conductores ({porcentajeMasculinos:F2}%)");
            Console.WriteLine($"   Femenino: {femeninos} conductores ({porcentajeFemeninos:F2}%)");

            Console.WriteLine($"\nc. PORCENTAJE DE CONDUCTORES MASCULINOS ENTRE 12 Y 30 AÑOS:");
            if (masculinos > 0)
            {
                Console.WriteLine($"   {masculinos12a30} de {masculinos} conductores masculinos ({porcentajeMasculinos12a30:F2}%)");
            }
            else
            {
                Console.WriteLine($"   No hay conductores masculinos registrados");
            }

            Console.WriteLine($"\nd. PORCENTAJE DE CONDUCTORES CON CARROS REGISTRADOS FUERA DE BOGOTÁ:");
            Console.WriteLine($"   {registrosFueraBogota} de {totalConductores} conductores ({porcentajeFueraBogota:F2}%)");

            // Información adicional
            Console.WriteLine($"\n=== INFORMACIÓN ADICIONAL ===");
            Console.WriteLine($"Total de conductores registrados: {totalConductores}");
            Console.WriteLine($"Año de referencia para cálculos: {anoActual}");

            // Distribución por edades
            Console.WriteLine($"\nDISTRIBUCIÓN POR RANGOS DE EDAD:");
            int menores25 = 0, entre25y40 = 0, mayores40 = 0;

            foreach (var conductor in Conductores)
            {
                int edad = anoActual - conductor.AnoNacimiento;
                if (edad < 25) menores25++;
                else if (edad >= 25 && edad <= 40) entre25y40++;
                else mayores40++;
            }

            Console.WriteLine($"   Menores de 25 años: {menores25} ({(double)menores25 / totalConductores * 100:F2}%)");
            Console.WriteLine($"   Entre 25 y 40 años: {entre25y40} ({(double)entre25y40 / totalConductores * 100:F2}%)");
            Console.WriteLine($"   Mayores de 40 años: {mayores40} ({(double)mayores40 / totalConductores * 100:F2}%)");
        }

        public int CalcularEdad(int anoActual)
        {
            return anoActual - AnoNacimiento;
        }

        public void MostrarInfoConductor(int anoActual)
        {
            int edad = CalcularEdad(anoActual);
            string sexo = Sexo == 1 ? "Femenino" : "Masculino";
            string registro = RegistroCarro == 1 ? "Bogotá" : "Otras ciudades";
            Console.WriteLine($"Nacimiento: {AnoNacimiento} | Edad: {edad} | Sexo: {sexo} | Registro: {registro}");
        }
    }
}
    
