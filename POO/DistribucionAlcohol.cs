using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class DistribucionAlcohol
    {

        public int CapacidadCamion;
        public int CargaActual;
        public int NumeroCamion;
        public List<DistribucionAlcohol> Camiones;

        public DistribucionAlcohol()
        {
            Camiones = new List<DistribucionAlcohol>();
        }

        public DistribucionAlcohol(int capacidad, int numeroCamion)
        {
            CapacidadCamion = capacidad;
            CargaActual = 0;
            NumeroCamion = numeroCamion;
        }

        public void MenuDistribucion()
        {
            int opcionDistribucion;

            do
            {
                Console.WriteLine("\n=== CENTRAL DE DISTRIBUCIÓN DE ALCOHOL ===");
                Console.WriteLine("1. Iniciar carga de camiones");
                Console.WriteLine("2. Ver resumen del día");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");

                opcionDistribucion = int.Parse(Console.ReadLine());

                switch (opcionDistribucion)
                {
                    case 1:
                        IniciarCargaCamiones();
                        break;
                    case 2:
                        MostrarResumenDia();
                        break;
                    case 3:
                        Console.WriteLine("Saliendo del sistema de distribución...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcionDistribucion != 3);
        }

        public void IniciarCargaCamiones()
        {
            Console.WriteLine("\n=== INICIO DE CARGA DIARIA ===");
            Console.WriteLine("Meta: Cargar 20 camiones");
            Console.WriteLine("Rango de tanques: 3,000 - 9,000 litros");
            Console.WriteLine("Capacidad camiones: 18,000 - 28,000 litros");

            Random random = new Random();

            for (int camionNum = 1; camionNum <= 20; camionNum++)
            {
                Console.WriteLine($"\n--- CAMIÓN {camionNum} ---");

                // Generar capacidad aleatoria del camión entre 18,000 y 28,000 litros
                int capacidadCamion = random.Next(18000, 28001);
                DistribucionAlcohol camion = new DistribucionAlcohol(capacidadCamion, camionNum);

                Console.WriteLine($"Capacidad del camión: {capacidadCamion:N0} litros");

                bool camionCompleto = false;

                while (!camionCompleto && camion.CargaActual < camion.CapacidadCamion)
                {
                    // Generar tanque aleatorio entre 3,000 y 9,000 litros
                    int tanqueAlcohol = random.Next(3000, 9001);

                    Console.WriteLine($"\nLlega tanque de: {tanqueAlcohol:N0} litros");
                    Console.WriteLine($"Carga actual: {camion.CargaActual:N0} litros");
                    Console.WriteLine($"Capacidad disponible: {camion.CapacidadCamion - camion.CargaActual:N0} litros");

                    // Verificar si el tanque cabe en el camión
                    if (camion.CargaActual + tanqueAlcohol <= camion.CapacidadCamion)
                    {
                        camion.CargaActual += tanqueAlcohol;
                        Console.WriteLine($"✅ Tanque cargado. Nueva carga: {camion.CargaActual:N0} litros");

                        // Verificar si con el próximo tanque se excedería la capacidad
                        int proximoTanque = random.Next(3000, 9001);
                        if (camion.CargaActual + proximoTanque > camion.CapacidadCamion)
                        {
                            Console.WriteLine($"⚠️  Próximo tanque ({proximoTanque:N0}L) excedería capacidad. ¡DESPACHAR CAMIÓN!");
                            camionCompleto = true;
                        }
                    }
                    else
                    {
                        Console.WriteLine($"❌ Tanque NO cabe. ¡DESPACHAR CAMIÓN!");
                        camionCompleto = true;
                    }

                    // Si está muy cerca del límite, despachar
                    if (camion.CapacidadCamion - camion.CargaActual < 3000)
                    {
                        Console.WriteLine($"⚠️  Capacidad casi llena. ¡DESPACHAR CAMIÓN!");
                        camionCompleto = true;
                    }

                    // Pausa para simular proceso real
                    if (!camionCompleto)
                    {
                        Console.WriteLine("Presione Enter para continuar cargando...");
                        Console.ReadLine();
                    }
                }

                Camiones.Add(camion);
                Console.WriteLine($"\n🎯 CAMIÓN {camionNum} DESPACHADO");
                Console.WriteLine($"Capacidad: {camion.CapacidadCamion:N0} litros");
                Console.WriteLine($"Carga final: {camion.CargaActual:N0} litros");
                Console.WriteLine($"Espacio no utilizado: {camion.CapacidadCamion - camion.CargaActual:N0} litros");
                Console.WriteLine($"Porcentaje de uso: {(double)camion.CargaActual / camion.CapacidadCamion * 100:F1}%");

                if (camionNum < 20)
                {
                    Console.WriteLine("\nPreparando próximo camión...");
                    Console.WriteLine("Presione Enter para continuar...");
                    Console.ReadLine();
                }
            }

            Console.WriteLine("\n✅ CARGA DIARIA COMPLETADA - 20 camiones despachados");
        }

        public void MostrarResumenDia()
        {
            if (Camiones.Count == 0)
            {
                Console.WriteLine("No hay camiones cargados hoy.");
                return;
            }

            Console.WriteLine("\n=== RESUMEN DE CARGA DIARIA ===");
            Console.WriteLine($"Total camiones cargados: {Camiones.Count}");

            // Estadísticas
            int totalLitrosCargados = 0;
            int totalCapacidad = 0;
            int camionesOptimizados = 0;
            int camionesSubOptimizados = 0;

            Console.WriteLine("\nDETALLE POR CAMIÓN:");
            Console.WriteLine("==================================================================");
            Console.WriteLine("| Camión | Capacidad | Carga Final | Espacio Libre | % Uso      |");
            Console.WriteLine("==================================================================");

            foreach (var camion in Camiones)
            {
                totalLitrosCargados += camion.CargaActual;
                totalCapacidad += camion.CapacidadCamion;

                double porcentajeUso = (double)camion.CargaActual / camion.CapacidadCamion * 100;

                if (porcentajeUso >= 90) camionesOptimizados++;
                else if (porcentajeUso < 70) camionesSubOptimizados++;

                Console.WriteLine($"| {camion.NumeroCamion,6} | {camion.CapacidadCamion,9:N0} | {camion.CargaActual,11:N0} | {camion.CapacidadCamion - camion.CargaActual,12:N0} | {porcentajeUso,7:F1}% |");
            }
            Console.WriteLine("==================================================================");

            // Resumen general
            Console.WriteLine("\nESTADÍSTICAS GENERALES:");
            Console.WriteLine($"Total litros transportados: {totalLitrosCargados:N0} L");
            Console.WriteLine($"Capacidad total disponible: {totalCapacidad:N0} L");
            Console.WriteLine($"Capacidad utilizada: {(double)totalLitrosCargados / totalCapacidad * 100:F1}%");
            Console.WriteLine($"Espacio no utilizado: {totalCapacidad - totalLitrosCargados:N0} L");

            Console.WriteLine($"\nEFICIENCIA DE CARGA:");
            Console.WriteLine($"Camiones optimizados (>90% uso): {camionesOptimizados}");
            Console.WriteLine($"Camiones sub-optimizados (<70% uso): {camionesSubOptimizados}");
            Console.WriteLine($"Camiones con carga media: {Camiones.Count - camionesOptimizados - camionesSubOptimizados}");

            // Mejor y peor camión
            var mejorCamion = Camiones[0];
            var peorCamion = Camiones[0];

            foreach (var camion in Camiones)
            {
                double eficienciaCamion = (double)camion.CargaActual / camion.CapacidadCamion;
                double eficienciaMejor = (double)mejorCamion.CargaActual / mejorCamion.CapacidadCamion;
                double eficienciaPeor = (double)peorCamion.CargaActual / peorCamion.CapacidadCamion;

                if (eficienciaCamion > eficienciaMejor) mejorCamion = camion;
                if (eficienciaCamion < eficienciaPeor) peorCamion = camion;
            }

            Console.WriteLine($"\nMEJOR CAMIÓN (mayor eficiencia):");
            Console.WriteLine($"  Camión #{mejorCamion.NumeroCamion} - {(double)mejorCamion.CargaActual / mejorCamion.CapacidadCamion * 100:F1}% uso");
            Console.WriteLine($"  Capacidad: {mejorCamion.CapacidadCamion:N0}L - Carga: {mejorCamion.CargaActual:N0}L");

            Console.WriteLine($"\nPEOR CAMIÓN (menor eficiencia):");
            Console.WriteLine($"  Camión #{peorCamion.NumeroCamion} - {(double)peorCamion.CargaActual / peorCamion.CapacidadCamion * 100:F1}% uso");
            Console.WriteLine($"  Capacidad: {peorCamion.CapacidadCamion:N0}L - Carga: {peorCamion.CargaActual:N0}L");
        }

        public void MostrarInfoCamion()
        {
            double porcentajeUso = (double)CargaActual / CapacidadCamion * 100;
            Console.WriteLine($"Camión #{NumeroCamion} - Cap: {CapacidadCamion:N0}L - Carga: {CargaActual:N0}L - Uso: {porcentajeUso:F1}%");
        }
    }
}
