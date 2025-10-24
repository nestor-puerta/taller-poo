using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using POO;
using static System.Net.Mime.MediaTypeNames;

namespace POO
{
    internal class Libro
    {
        public string Titulo;
        public string Autor;
        public string Editorial;
        public int AnioPublicacion;
        public List<Libro> Libros;

        public Libro()
        {
            Libros = new List<Libro>();
        }

        public Libro(string titulo, string autor, string editorial, int anioPublicacion)
        {
            Titulo = titulo;
            Autor = autor;
            Editorial = editorial;
            AnioPublicacion = anioPublicacion;
        }

        public void MenuBiblioteca()
        {
            int opcionBiblioteca;

            do
            {
                Console.WriteLine("\n=== ADMINISTRACIÓN DE BIBLIOTECA ===");
                Console.WriteLine("1. Agregar libro");
                Console.WriteLine("2. Listar todos los libros");
                Console.WriteLine("3. Buscar libro por título");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");

                opcionBiblioteca = int.Parse(Console.ReadLine());

                switch (opcionBiblioteca)
                {
                    case 1:
                        AgregarLibro();
                        break;
                    case 2:
                        ListarLibros();
                        break;
                    case 3:
                        BuscarLibroPorTitulo();
                        break;
                    case 4:
                        Console.WriteLine("Saliendo del sistema de biblioteca...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcionBiblioteca != 4);
        }

        public void AgregarLibro()
        {
            Console.Write("Ingrese el título del libro: ");
            string titulo = Console.ReadLine();

            Console.Write("Ingrese el autor: ");
            string autor = Console.ReadLine();

            Console.Write("Ingrese la editorial: ");
            string editorial = Console.ReadLine();

            Console.Write("Ingrese el año de publicación: ");
            int anioPublicacion = int.Parse(Console.ReadLine());

            Libro nuevoLibro = new Libro(titulo, autor, editorial, anioPublicacion);
            Libros.Add(nuevoLibro);
            Console.WriteLine("Libro agregado correctamente.");
        }

        public void ListarLibros()
        {
            if (Libros.Count == 0)
            {
                Console.WriteLine("No hay libros en la biblioteca.");
                return;
            }

            Console.WriteLine("\n=== LISTA DE LIBROS ===");
            for (int i = 0; i < Libros.Count; i++)
            {
                Console.WriteLine($"\nLibro {i + 1}:");
                Libros[i].MostrarDetalles();
            }
            Console.WriteLine($"\nTotal de libros: {Libros.Count}");
        }

        public void BuscarLibroPorTitulo()
        {
            if (Libros.Count == 0)
            {
                Console.WriteLine("No hay libros en la biblioteca.");
                return;
            }

            Console.Write("Ingrese el título a buscar: ");
            string tituloBuscado = Console.ReadLine();

            bool encontrado = false;
            Console.WriteLine("\n=== RESULTADOS DE BÚSQUEDA ===");

            for (int i = 0; i < Libros.Count; i++)
            {
                if (Libros[i].Titulo.ToLower().Contains(tituloBuscado.ToLower()))
                {
                    Libros[i].MostrarDetalles();
                    encontrado = true;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("No se encontraron libros con ese título.");
            }
        }

        public void MostrarDetalles()
        {
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Editorial: {Editorial}");
            Console.WriteLine($"Año de publicación: {AnioPublicacion}");
        }

        public void MostrarInfoBasica()
        {
            Console.WriteLine($"{Titulo} - {Autor} - {Editorial} - {AnioPublicacion}");
        }
    }
}