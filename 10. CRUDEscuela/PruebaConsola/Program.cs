namespace PruebaConsola
{
    using Clases;
    using System.Data.Common;

    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {

                DataAlumno dba = new DataAlumno("localhost", "escuela");

                //List<Alumno> lista = data.ObtenerAlumnos();

                //foreach (Alumno miAlumno in lista)
                //{
                //    Console.WriteLine(miAlumno.ToString());
                //}

                //List<Alumno> lista = dba.ObtenerAlumnos();

                int legajo = 1007;
                if (dba.eliminarAlumno(legajo) == 1)
                {
                    Console.WriteLine("Alumno eliminado correctamente.");
                }
                else
                {
                    Console.WriteLine("No se pudo eliminar el alumno.");
                }

                //Alumno alumnoModificar = lista[3];
                //Console.WriteLine(alumnoModificar.ToString());
                //alumnoModificar.Nota = 7;
                //Console.WriteLine(alumnoModificar.ToString());
                //if(dba.ModificarAlumno(alumnoModificar)== 1)
                //{
                //    Console.WriteLine("Alumno modificado correctamente.");
                //}
                //else
                //{
                //    Console.WriteLine("No se pudo modificar el alumno.");
                //}

                //Alumno nuevoAlumno = new Alumno
                //   {
                //     Legajo = 0,
                //     Nombre = "Luis",
                //     Apellido = "Gomez",
                //     Nota = 7
                //   };
                
                //if(dba.InsertarAlumno(nuevoAlumno)==1)
                //{
                //    Console.WriteLine("Alumno insertado correctamente.");
                //}
                //else
                //{
                //    Console.WriteLine("No se pudo insertar el alumno.");
                //}
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}
