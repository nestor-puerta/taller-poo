using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Persona
    {
        // Propiedades
        public string Nombre;
        public int Edad;
        public char Genero;
        public string Telefono;
        public List<Persona> Agenda;

        public Persona()
        {
            Agenda = new List<Persona>();
        }

        public Persona(string nombre, int edad, char genero, string telefono)
        {
            Nombre = nombre;
            Edad = edad;
            Genero = genero;
            Telefono = telefono;
        }

        public void MenuGestion()
        {
            int opcionAgenda;

            do
            {
                Console.WriteLine("\n=== PROGRAMA AGENDA ===");
                Console.WriteLine("1. Agregar nueva persona");
                Console.WriteLine("2. Editar información de persona");
                Console.WriteLine("3. Imprimir detalles de persona");
                Console.WriteLine("4. Calcular edad en días");
                Console.WriteLine("5. Listar todas las personas");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione una opción: ");

                opcionAgenda = int.Parse(Console.ReadLine());

                switch (opcionAgenda)
                {
                    case 1:
                        AgregarPersona();
                        break;
                    case 2:
                        EditarPersona();
                        break;
                    case 3:
                        ImprimirDetallesPersona();
                        break;
                    case 4:
                        CalcularEdadEnDiasPersona();
                        break;
                    case 5:
                        ListarTodasLasPersonas();
                        break;
                    case 6:
                        Console.WriteLine("Saliendo del programa agenda...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcionAgenda != 6);
        }

        public void AgregarPersona()
        {
            Console.Write("Ingrese el nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese la edad: ");
            int edad = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el género (F/M): ");
            char genero = char.ToUpper(Console.ReadLine()[0]);

            Console.Write("Ingrese el teléfono: ");
            string telefono = Console.ReadLine();

            Persona nuevaPersona = new Persona(nombre, edad, genero, telefono);
            Agenda.Add(nuevaPersona);
            Console.WriteLine("Persona agregada correctamente.");
        }

        public void EditarPersona()
        {
            if (Agenda.Count == 0)
            {
                Console.WriteLine("No hay personas en la agenda.");
                return;
            }

            MostrarListaPersonas();
            Console.Write("Seleccione el número de la persona a editar: ");
            int indiceEditar = int.Parse(Console.ReadLine()) - 1;

            if (indiceEditar >= 0 && indiceEditar < Agenda.Count)
            {
                Console.Write("Nuevo nombre: ");
                string nuevoNombre = Console.ReadLine();

                Console.Write("Nueva edad: ");
                int nuevaEdad = int.Parse(Console.ReadLine());

                Console.Write("Nuevo género (F/M): ");
                char nuevoGenero = char.ToUpper(Console.ReadLine()[0]);

                Console.Write("Nuevo teléfono: ");
                string nuevoTelefono = Console.ReadLine();

                Agenda[indiceEditar].EditarInformacion(nuevoNombre, nuevaEdad, nuevoGenero, nuevoTelefono);
            }
            else
            {
                Console.WriteLine("Índice inválido.");
            }
        }

        public void ImprimirDetallesPersona()
        {
            if (Agenda.Count == 0)
            {
                Console.WriteLine("No hay personas en la agenda.");
                return;
            }

            MostrarListaPersonas();
            Console.Write("Seleccione el número de la persona: ");
            int indiceImprimir = int.Parse(Console.ReadLine()) - 1;

            if (indiceImprimir >= 0 && indiceImprimir < Agenda.Count)
            {
                Agenda[indiceImprimir].ImprimirDetalles();
            }
            else
            {
                Console.WriteLine("Índice inválido.");
            }
        }

        public void CalcularEdadEnDiasPersona()
        {
            if (Agenda.Count == 0)
            {
                Console.WriteLine("No hay personas en la agenda.");
                return;
            }

            MostrarListaPersonas();
            Console.Write("Seleccione el número de la persona: ");
            int indiceEdadDias = int.Parse(Console.ReadLine()) - 1;

            if (indiceEdadDias >= 0 && indiceEdadDias < Agenda.Count)
            {
                Agenda[indiceEdadDias].CalcularEdadEnDias();
            }
            else
            {
                Console.WriteLine("Índice inválido.");
            }
        }

        public void ListarTodasLasPersonas()
        {
            if (Agenda.Count == 0)
            {
                Console.WriteLine("No hay personas en la agenda.");
                return;
            }

            Console.WriteLine("\n=== LISTA COMPLETA DE PERSONAS ===");
            for (int i = 0; i < Agenda.Count; i++)
            {
                Console.WriteLine($"\nPersona {i + 1}:");
                Agenda[i].ImprimirDetalles();
            }
        }

        public void MostrarListaPersonas()
        {
            Console.WriteLine("\nLista de personas:");
            for (int i = 0; i < Agenda.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                Agenda[i].MostrarInfoBasica();
            }
        }

        public void EditarInformacion(string nuevoNombre, int nuevaEdad, char nuevoGenero, string nuevoTelefono)
        {
            Nombre = nuevoNombre;
            Edad = nuevaEdad;
            Genero = nuevoGenero;
            Telefono = nuevoTelefono;
            Console.WriteLine("Información actualizada correctamente.");
        }

        public void ImprimirDetalles()
        {
            Console.WriteLine("\n=== DETALLES DE LA PERSONA ===");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Edad: {Edad} años");
            Console.WriteLine($"Género: {(Genero == 'F' ? "Femenino" : "Masculino")}");
            Console.WriteLine($"Teléfono: {Telefono}");
        }

        public void CalcularEdadEnDias()
        {
            int edadEnDias = Edad * 365;
            Console.WriteLine($"\nLa edad de {Nombre} en días es: {edadEnDias} días");
        }

        public void MostrarInfoBasica()
        {
            Console.WriteLine($"{Nombre} - {Edad} años - {(Genero == 'F' ? "Femenino" : "Masculino")} - Tel: {Telefono}");
        }
    }
}
