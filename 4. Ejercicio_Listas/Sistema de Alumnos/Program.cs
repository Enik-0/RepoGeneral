using BibliotecaAlumnos;

namespace Sistema_de_Alumnos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListaAlumnos lista = new ListaAlumnos();

            int opcion = -1;
            
            while (opcion != 0)
            {
                Console.WriteLine("1 - Agregar alumno");
                Console.WriteLine("2 - Mostrar alumnos");
                Console.WriteLine("3 - Buscar alumno");
                Console.WriteLine("4 - Eliminar alumno");
                Console.WriteLine("5 - Ordenar alumnos");
                Console.WriteLine("6 - Mostrar cantidad de alumnos");
                Console.WriteLine("7 - Eliminar todos los alumnos");
                Console.WriteLine("0 - Salir");

                Console.WriteLine("Ingrese una opción:");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Ingrese el nombre del alumno:");
                        string nombre = Console.ReadLine();

                        lista.AgregarAlumno(nombre);

                        Console.WriteLine("Alumno agregado.");
                        break;

                    case 2:
                        Console.WriteLine("Alumnos:");

                        lista.MostrarAlumnos();

                        break;

                    case 3:
                        Console.WriteLine("Ingrese el nombre del alumno:");
                        string nombreBuscar = Console.ReadLine();

                        if (lista.BuscarAlumno(nombreBuscar))
                        {
                            Console.WriteLine("El alumno existe.");
                        }
                        else
                        {
                            Console.WriteLine("El alumno no existe.");
                        }

                        break;

                    case 4:
                        Console.WriteLine("Ingrese el nombre del alumno:");
                        string nombreEliminar = Console.ReadLine();

                        if (lista.EliminarAlumno(nombreEliminar))
                        {
                            Console.WriteLine("Alumno eliminado.");
                        }
                        else
                        {
                            Console.WriteLine("El alumno no existe.");
                        }

                        break;

                    case 5:
                        lista.OrdenarAlumnos();

                        Console.WriteLine("Alumnos ordenados.");
                        break;

                    case 6:
                        Console.WriteLine($"Cantidad de alumnos: {lista.CantidadAlumnos()}");
                        break;

                    case 7:
                        lista.EliminarTodos();

                        Console.WriteLine("Todos los alumnos fueron eliminados.");
                        break;

                    case 0:
                        Console.WriteLine("Programa finalizado.");
                        break;

                    default:
                        Console.WriteLine("Opción incorrecta.");
                        break;
                }
            }
        }
    }
}
